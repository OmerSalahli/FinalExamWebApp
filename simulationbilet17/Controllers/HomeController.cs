using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulationbilet17.DAL;
using simulationbilet17.Models;

namespace simulationbilet17.Controllers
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
            List<Worker> workers = await _context.Workers.Include(w=>w.Designation).ToListAsync();
            return View(workers);
        }

      
    }
}
