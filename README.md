# GameZone

A small ASP.NET Core MVC app for keeping a catalog of video games. Each game has a name, description, category, cover image and the devices it runs on, and you can browse, add, edit and delete games from the browser.

Built as a learning project while studying ASP.NET Core MVC. It does real work against a real SQL Server database through Entity Framework Core, but it has no authentication, no tests, and no deployment.

## What it is

The domain is a game catalog: a list of games, each belonging to one category (Sports, Action, Adventure, Racing, Fighting, Film) and supported on one or more devices (PlayStation, Xbox, Nintendo, PC).

Two kinds of pages:
- Browsing pages: a home page grid of games and a detail page per game.
- Management pages: a table of games, an add form, an edit form, and delete with a confirmation dialog.

There are no user accounts, so a visitor and an admin see the same pages. The app assumes one trusted operator.

<!-- TODO: add a screenshot of the home page game grid here -->

## Features

Catalog browsing
- Home page (`/`) renders every game as a responsive card: cover image as the card background, category badge, and one Bootstrap Icons glyph per supported device.
- Game details (`/Games/Details/{id}`) shows the cover, name, category, full description and device icons. Returns 404 when the id does not exist.

Game management
- Games list (`/Games`) is a table with thumbnail, name, category, and edit and delete buttons, plus an empty-state message when there are no games.
- Add game (`/Games/Create`) takes name, category (single select), supported devices (multi select), description, and a cover upload. Invalid posts re-render the form with the select lists reloaded; a valid post saves and redirects to the list.
- Edit game (`/Games/Edit/{id}`) loads the existing values and shows the current cover. Uploading a new cover saves the new file and deletes the old one. Returns 404 for an unknown id and 400 when the update fails.
- Delete (`DELETE /Games/Delete/{id}`) is called by AJAX after a SweetAlert2 confirmation; on success the row fades out of the table. Returns 200 or 400.

Cover images
- Uploads are written to `wwwroot/assets/gameImages/images` under a GUID filename, so two uploads can never overwrite each other.
- Extension and size are limited to `.jpg`, `.jpeg`, `.png` and 1 MB, enforced by two custom validation attributes on the view models.
- The form previews a newly chosen cover in the browser before it is submitted.
- Replacing a cover, or deleting a game, also deletes the old image file from disk.

Data
- EF Core code-first with a single migration; categories and devices are seeded.

<!-- TODO: add a screenshot of the Add Game form with the cover preview here -->

## Architecture and project structure

Plain MVC with a service layer between the controllers and EF Core. Controllers never touch `DbContext` directly; they depend on interfaces registered in dependency injection.

```
GameZone.sln
GameZone/
  Program.cs                       DI registration (DbContext + three scoped services), routing, pipeline
  GlobalUsing.cs                   shared global usings
  Controllers/
    HomeController.cs              home grid, error page
    GamesController.cs             Index, Details, Create (GET/POST), Edit (GET/POST), Delete
  Models/
    BaseEntity.cs                  Id + Name, base for Category and Device
    Game.cs                        game, FK to Category, Devices collection
    Category.cs                    lookup entity
    Device.cs                      lookup entity, holds the Bootstrap Icons class in Icone
    GameDevices.cs                 join entity for the many-to-many
    ErrorViewModel.cs
  ViewModels/
    GameFormViewModel.cs           fields shared by create and edit
    CreateGameFormViewModel.cs     adds a required IFormFile Cover
    EditGameFormViewModel.cs       adds Id, CurrentCover and an optional Cover
  Services/
    IGamesService / GamesService           CRUD, eager loading, saving and deleting cover files
    ICategoriesServices / CategoriesServices   categories as SelectListItem
    IDevicesServices / DevicesServices         devices as SelectListItem
  Attributes/
    AllowedExtensionsAttribute.cs  validates the uploaded file extension
    MaxFileSizeAttribute.cs        validates the uploaded file size
  Settings/
    FileSetting.cs                 images path, allowed extensions, max size in MB and bytes
  Data/
    ApplicationDbContext.cs        DbSets, seed data, composite key for GameDevices
  Migrations/
    20241204050103_InitialCreate   schema + seed rows, plus the model snapshot
  Views/
    Games/Index.cshtml             games table
    Games/Details.cshtml           single game
    Games/Create.cshtml            add form
    Games/Edit.cshtml              edit form
    Home/Index.cshtml              card grid
    Shared/_Layout.cshtml          navbar, footer, script and stylesheet includes
  wwwroot/
    css/bootstrap.min.css          Bootswatch Vapor theme
    css/site.css                   Chakra Petch font, Select2 overrides
    js/game-form.js                cover preview
    js/games-delete.js             SweetAlert2 confirmation + AJAX delete
    js/fileSize-validator.js       jQuery validation rule for file size
    assets/gameImages/images/      uploaded covers (three sample covers are committed)
    lib/                           bootstrap, jquery, select2, sweetalert2, bootstrap-icons
```

Data model: `Category` has many `Game`; `Game` and `Device` are many-to-many through `GameDevices`, which uses a composite primary key of `GameId` and `DeviceId`. Deleting a game cascades to its `GameDevices` rows and its cover file.

<!-- TODO: add a screenshot of a game details page here -->

## Tech stack

- .NET 8 (`net8.0`), ASP.NET Core MVC with Razor views; nullable reference types and implicit usings enabled
- Entity Framework Core 8.0.0
- Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- Microsoft.EntityFrameworkCore.Tools 8.0.0 (design time only)
- SQL Server, with a LocalDB connection string by default
- Bootstrap 5.3.3 using the Bootswatch "Vapor" theme, Bootstrap Icons 1.11.3, Select2 4.0.13, SweetAlert2 11.14.5
- jQuery and jQuery Validation (unobtrusive) from the MVC template, plus one custom validation rule
- Chakra Petch from Google Fonts
- Client libraries fetched with LibMan (`libman.json`)

## Getting started

Prerequisites
- .NET 8 SDK
- SQL Server or SQL Server Express LocalDB (the default connection string is LocalDB, which is Windows only)
- The EF Core CLI tool: `dotnet tool install --global dotnet-ef`

Steps
1. Clone and enter the repo:
   ```
   git clone https://github.com/Mahmoud-Saad-Noaman/GameZone.git
   cd GameZone
   ```
2. Set the connection string in `GameZone/appsettings.json` under `ConnectionStrings:DefaultConnection`. The committed value is:
   ```
   Server=(localdb)\ProjectModels;Database=GameZone;Trusted_Connection=True;
   ```
3. Create the database from the migration, from the repo root:
   ```
   dotnet ef database update --project GameZone
   ```
   The app does not call `Migrate()` or `EnsureCreated()` on startup, so this step is required.
4. Run it:
   ```
   dotnet run --project GameZone
   ```
   Then open the URL from `GameZone/Properties/launchSettings.json`, which is `https://localhost:7297` or `http://localhost:5255`.
5. Signing in: there is nothing to sign in with. The app has no authentication and seeds no user account, so every page is public. The only seeded rows are the six categories and four devices.

## Notes and known gaps

- No authentication or authorization. No Identity package, no `[Authorize]`, no login page: anyone who can reach the app can create, edit and delete games. `app.UseAuthorization()` is in the pipeline, but no authentication scheme is registered.
- No tests. The solution contains one project and no test project.
- The delete endpoint is an AJAX HTTP DELETE with no antiforgery token, while the create and edit POSTs do use `[ValidateAntiForgeryToken]`.
- There is no `.gitignore`, so `bin/` and `obj/` are committed.
- The game description property is spelled `Descripotion`, and the seeded PlayStation device is spelled `PlaySration`. Both are baked into the model and the database column, so fixing them needs a migration.
- Cover validation is enforced on the server by the two attributes in `Attributes/`. The browser-side size rule in `wwwroot/js/fileSize-validator.js` reads `element.file` instead of `element.files`, so it does not work as written.
