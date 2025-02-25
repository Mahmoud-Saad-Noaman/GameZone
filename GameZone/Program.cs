// https://bootswatch.com/
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(name: "DefaultConnection") 
                                ?? throw new InvalidOperationException(message: "No connection string found");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

// if used ICategoriesServices returned object  from CategoriesServices
builder.Services.AddScoped<ICategoriesServices, CategoriesServices>();

// if used IDevicesServices returned object  from DevicesServices
builder.Services.AddScoped<IDevicesServices, DevicesServices>();

// if used IGamesServices returned object  from GameDevices
builder.Services.AddScoped<IGamesService, GamesService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
