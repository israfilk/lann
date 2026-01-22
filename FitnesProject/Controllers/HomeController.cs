using System.Diagnostics;
using System.Threading.Tasks;
using FitnesProject.Data;
using FitnesProject.Models;
using FitnesProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnesProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Trainer> trainers = await _context.Trainers.Where(t => !t.IsDeleted).Include(t => t.Role).ToListAsync(); 
            HomeVM homeVM = new() 
            { 
                Trainers = trainers
            }; 
            return View(homeVM);

            /* List<Trainer> trainers = await _context.Trainers.Where(t=>!t.IsDeleted).Include(t =>t.Role).ToListAsync();
            HomeVM homeVM = new();
            {
                Trainers = trainers;
            };
            return View( homeVM);*/
        }

    
    }
}
