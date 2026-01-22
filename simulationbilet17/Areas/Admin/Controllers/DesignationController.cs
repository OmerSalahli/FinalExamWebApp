using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulationbilet17.DAL;
using simulationbilet17.Models;

namespace simulationbilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Moderator")]
    public class DesignationController : Controller
    {
        private readonly AppDbContext _context;

        public DesignationController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Designation> designations = await _context.Designations.ToListAsync();
            return View(designations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(Designation designation )
        {
            if (!ModelState.IsValid)
            {
                return View(designation);
            }

            if(await _context.Designations.AnyAsync(d => d.Name == designation.Name))
            {
                ModelState.AddModelError("Name", "Bu ad sistemde var");
                return View(designation);
            }

            await _context.Designations.AddAsync(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }
            Designation? designation = await _context.Designations.FirstOrDefaultAsync(d => d.Id == id);
            return View(designation);
        }

        [HttpPost]
        public async  Task<IActionResult> Update(int? id,Designation designation)
        {

            if (!ModelState.IsValid)
            {
                return View(designation);
            }

            Designation? designations = await _context.Designations.FirstOrDefaultAsync(d => d.Id == id);
            if (designation == null)
            {
                return NotFound();
            }

            if (await _context.Designations.AnyAsync(d => d.Name == designation.Name ))
            {
                ModelState.AddModelError("Name", "Bu ad sistemde var");
                return View(designation);
            }

            await _context.Designations.AddAsync(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }

            Designation? designation = await _context.Designations.FirstOrDefaultAsync(d => d.Id == id);


            _context.Designations.Remove(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
