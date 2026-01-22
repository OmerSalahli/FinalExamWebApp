using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulationbilet17.Areas.Admin.ViewModels.Workers;
using simulationbilet17.DAL;
using simulationbilet17.Models;
using simulationbilet17.Utilities.Enums;
using simulationbilet17.Utilities.Extensions;

namespace simulationbilet17.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.Include(w=>w.Designation).ToListAsync();
            return View(workers);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            CreateWorkerVM vm = new CreateWorkerVM()
            {
                Designations=await _context.Designations.ToListAsync(),
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                createWorkerVM.Designations = await _context.Designations.ToListAsync();
                return View(createWorkerVM);
            }

       
            if (!createWorkerVM.ImageFile.ValidateType("image"))
            {
                ModelState.AddModelError("ImageFile", "Please select a valid image file.");
                createWorkerVM.Designations = await _context.Designations.ToListAsync();
                return View(createWorkerVM);
            }

            if (!createWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2))
            {
                ModelState.AddModelError("ImageFile", "Image size must be less than 2 MB.");
                createWorkerVM.Designations = await _context.Designations.ToListAsync();
                return View(createWorkerVM);
            }

      
            Worker worker = new()
            {
               Name = createWorkerVM.Name,
               Description = createWorkerVM.Description,
                DesignationId = createWorkerVM.DesignationId,
                Image = await createWorkerVM.ImageFile.CreateFileAsync(_env.WebRootPath, "assets", "images")
            };

            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }
            UpdateWorkerVM updateWorkerVm = new()
            {
               
                Name = worker.Name,
                DesignationId = worker.DesignationId,
                Designations = await _context.Designations.ToListAsync(),
            };
            return View(updateWorkerVm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, UpdateWorkerVM updateWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                updateWorkerVM.Designations = await _context.Designations.ToListAsync();
                return View(updateWorkerVM);
            }

            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null) return NotFound();

        
            if (await _context.Workers.AnyAsync(w => w.Name == updateWorkerVM.Name && w.Id != id))
            {
                ModelState.AddModelError("Name", "This worker fullname is already taken.");
                updateWorkerVM.Designations = await _context.Designations.ToListAsync();
                return View(updateWorkerVM);
            }

           
            worker.Name = updateWorkerVM.Name;
            worker.Description = updateWorkerVM.Description;
            worker.DesignationId = updateWorkerVM.DesignationId;

           
            if (updateWorkerVM.ImageFile != null)
            {
                if (!updateWorkerVM.ImageFile.ValidateType("image"))
                {
                    ModelState.AddModelError("ImageFile", "Please select a valid image file.");
                    updateWorkerVM.Designations = await _context.Designations.ToListAsync();
                    return View(updateWorkerVM);
                }

                if (!updateWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("ImageFile", "Image size must be less than 2 MB.");
                    updateWorkerVM.Designations = await _context.Designations.ToListAsync();
                    return View(updateWorkerVM);
                }

               
                worker.Image = await updateWorkerVM.ImageFile.CreateFileAsync(_env.WebRootPath, "assets", "img");
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }

         

            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

