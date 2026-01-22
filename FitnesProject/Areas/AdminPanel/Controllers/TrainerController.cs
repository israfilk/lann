using System.Threading.Tasks;
using FitnesProject.Areas.AdminPanel.ViewModels;
using FitnesProject.Areas.AdminPanel.ViewModels.Trainer;
using FitnesProject.Data;
using FitnesProject.Migrations;
using FitnesProject.Models;
using FitnesProject.Utilits.Extentions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnesProject.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class TrainerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public TrainerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
           _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<GetTrainerVM> getTrainerVMs = await _context.Trainers
                .Where(t=>!t.IsDeleted)
                .Include(t=>t.Role)
                .Select(t => new GetTrainerVM
                {
                    Id = t.Id,
                    Name = t.Name,
                    Image = t.Image,
                    RoleName = t.Role.Name
                }).ToListAsync();

            return View(getTrainerVMs);
        }

        public async Task<IActionResult> Create()
        {
            CreateTrainerVM createTrainerVM = new()
            {
                Roles =  await _context.Roles.ToListAsync(),

            };

            return View(createTrainerVM);
        }

        [HttpPost] 
        public  async Task<IActionResult> Create(CreateTrainerVM createTrainerVM)
        {
            createTrainerVM.Roles= await _context.Roles.ToListAsync();
            {
                if (!ModelState.IsValid)
                {
                    return View(createTrainerVM);
                }

                if (!createTrainerVM.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError(nameof(createTrainerVM.Photo), "File type is incorrect");
                    return View(createTrainerVM);
                }

                bool existRole = createTrainerVM.Roles.Any(r => r.Id == createTrainerVM.RoleId);

                if (!existRole)
                {
                    ModelState.AddModelError(nameof(createTrainerVM.RoleId), "Role does not exist!");
                    return View(createTrainerVM);
                }

                Trainer trainer = new()
                {
                    Name = createTrainerVM.Name,
                    Desctipton = createTrainerVM.Description,
                    RoleId = createTrainerVM.RoleId.Value,
                    Image = await createTrainerVM.Photo.CreateFileAsync(_env.WebRootPath, "assets/images"),
                };
                await _context.Trainers.AddAsync(trainer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
