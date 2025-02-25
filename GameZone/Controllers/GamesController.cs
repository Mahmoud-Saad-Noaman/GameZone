



namespace GameZone.Controllers
{
    public class GamesController : Controller
    {
        private readonly ICategoriesServices _categoriesServices;
        private readonly IDevicesServices _devicesServices;
        private readonly IGamesService _gamesService;

        public GamesController( ICategoriesServices categoriesServices,
            IDevicesServices devicesServices, IGamesService gamesServices)
        {
            _categoriesServices = categoriesServices;
            _devicesServices = devicesServices;
            _gamesService = gamesServices;
        }

        public IActionResult Index()
        {
            var games = _gamesService.GetAll();
            return View(games);
        }
        
        
        public IActionResult Details(int id)
        {
            var game = _gamesService.GetById(id);
            if(game is null)
                return NotFound();
            return View(game);
        }

        [HttpGet]
        public IActionResult Create() 
        {

            CreateGameFormViewModel viewModel = new()
            {
                Categories = _categoriesServices.GetSelectList(),
                Devices = _devicesServices.GetSelectList()
            };
            return View(viewModel); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesServices.GetSelectList();
                model.Devices = _devicesServices.GetSelectList();
                return View(model);
            }

            await _gamesService.Create(model);

            return RedirectToAction(nameof(Index));
        }


        public IActionResult Edit(int id)
        {
            var game = _gamesService.GetById(id);
            if (game is null)
                return NotFound();

            EditGameFormViewModel viewModel = new()
            {
                Id = id,
                Name = game.Name,
                Descripotion = game.Descripotion,
                CategoryId = game.CategoryId,
                SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
                Categories = _categoriesServices.GetSelectList(),
                Devices = _devicesServices.GetSelectList(),
                CurrentCover = game.Cover
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditGameFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesServices.GetSelectList();
                model.Devices = _devicesServices.GetSelectList();
                return View(model);
            }

            var game = await _gamesService.Update(model);

            if(game is null)
                return BadRequest();
            return RedirectToAction(nameof(Index));
        }


        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _gamesService.Delete(id);
            return isDeleted ?  Ok() : BadRequest();
        }

    }
}
