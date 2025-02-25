
namespace GameZone.Services
{
    public class GamesService : IGamesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;  // to save images on server "Access WWWroot"
        private readonly string _imagesPath;

        public GamesService(ApplicationDbContext context, 
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imagesPath = Path.Combine($"{_webHostEnvironment.WebRootPath}{FileSetting.ImagesPath}");
        }

        public IEnumerable<Game> GetAll()
        {
            return _context.Games
                .Include(g => g.Category)
                .Include(g => g.Devices)
                .ThenInclude(d => d.Device)
                .AsNoTracking()
                .ToList();
        }


        public Game? GetById(int id)
        {
            return _context.Games
               .Include(g => g.Category)
               .Include(g => g.Devices)
               .ThenInclude(d => d.Device)
               .AsNoTracking()
               .SingleOrDefault(g => g.Id == id);
        }


        public async Task Create(CreateGameFormViewModel model)
        {
            var coverName = await SaveCover(model.Cover);

            // Save game in DB
            Game game = new Game()
            {
                Name = model.Name,
                Descripotion = model.Descripotion,
                CategoryId = model.CategoryId,
                Cover = coverName,
                Devices = model.SelectedDevices.Select(d => new GameDevices { DeviceId = d}).ToList()
            };
            _context.Add(game);
            _context.SaveChanges();
        }

        public async Task<Game>? Update(EditGameFormViewModel model)
        {
            var game = _context.Games
                .Include(g => g.Devices)
                .SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var hasNewCover = model.Cover is not null;
            var oldCover = game.Cover;

            game.Name = model.Name;
            game.Descripotion = model.Descripotion;
            game.CategoryId = model.CategoryId;
            game.Devices =  model.SelectedDevices.Select(d => new GameDevices { DeviceId= d }).ToList();

            if(hasNewCover)
            {
                game.Cover = await SaveCover(model.Cover!);
            }

            var effectedRow = _context.SaveChanges();

            if(effectedRow > 0)
            {
                if(hasNewCover)
                {
                    var cover = Path.Combine(_imagesPath, oldCover);
                    File.Delete(cover);
                }
                
                return game;
            }
            else
            {
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);

                return null;

            }
        }


        public bool Delete(int id)
        {
            var isDeleted = false;

            var game = _context.Games.Find(id);
            if (game is null)
                return isDeleted;

            _context.Remove(game);

            var effectedRows = _context.SaveChanges();
            if (effectedRows > 0)
            {
                isDeleted = true;
                var cover = Path.Combine(_imagesPath, game.Cover);
                File.Delete(cover);
            }

            return isDeleted;
        }


        private async Task<string> SaveCover (IFormFile cover)
        {

            // Generate unique value"Guid", Extension
            var coverName = $"{Guid.NewGuid()} {Path.GetExtension(cover.FileName)}";
            var path = Path.Combine(_imagesPath, coverName);

            //Copy file in path
            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);

            return coverName;
        }

       
    }
}
