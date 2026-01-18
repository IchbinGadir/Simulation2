using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulation2.Areas.Admin.ViewModels.Worker;
using simulation2.DAL;
using simulation2.Models;
using simulation2.Utilities.Enums;
using simulation2.Utilities.Extensions;

namespace simulation2.Areas.Admin.Controllers
{
    [Area("Admin")]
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
            List<Worker> workers = await _context.Workers.Include(w => w.Rank).ToListAsync();
            return View(workers);
        }

        public async Task<IActionResult> Create()
        {
            List<Rank> ranks = await _context.Ranks.ToListAsync();

            CreateWorkerVM createWorkerVM = new CreateWorkerVM
            {
                Ranks = ranks
            };

            return View(createWorkerVM);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                createWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                return View(createWorkerVM);
            }

            if (!createWorkerVM.ImageFile.ValidateType("Image"))
            {
                ModelState.AddModelError("ImageFile", "Please select correct image type");
                createWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                return View(createWorkerVM);
            }
            if (!createWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2)) 
            {
                ModelState.AddModelError("ImageFile", "Please select correct image size");
                createWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                return View(createWorkerVM);
            }

            Worker worker = new Worker
            {
                Name = createWorkerVM.Name,
                RankId = createWorkerVM.RankId,
                Img = await createWorkerVM.ImageFile.CreateFileAsync(_env.WebRootPath, "~/assets", "img")
            };
            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker == null)
            {
                return NotFound();
            }
            List<Rank> ranks = await _context.Ranks.ToListAsync();
            UpdateWorkerVM updateWorkerVM = new UpdateWorkerVM
            {
                Id = worker.Id,
                Name = worker.Name,
                RankId = worker.RankId,
                Ranks = await _context.Ranks.ToListAsync()
            };
            return View(updateWorkerVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateWorkerVM updateWorkerVM)
        {
            if (!ModelState.IsValid)
            {
                updateWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                return View(updateWorkerVM);
            }
            Worker? dbWorker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (dbWorker == null)
            {
                return NotFound();
            }

            if(await _context.Workers.AnyAsync(w=>w.Name == updateWorkerVM.Name && w.Id != id))
            {
                ModelState.AddModelError("Name", "This worker name is already exist");
                updateWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                return View(updateWorkerVM);
            }
            

            dbWorker.Name = updateWorkerVM.Name;
            dbWorker.RankId = updateWorkerVM.RankId;
            if (updateWorkerVM.ImageFile != null)
            {

                if (!updateWorkerVM.ImageFile.ValidateType("Image"))
                {
                    ModelState.AddModelError("ImageFile", "Please select correct image type");
                    updateWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                    return View(updateWorkerVM);
                }
                if (!updateWorkerVM.ImageFile.ValidateSize(FileSize.MB, 2))
                {
                    ModelState.AddModelError("ImageFile", "Please select correct image size");
                    updateWorkerVM.Ranks = await _context.Ranks.ToListAsync();
                    return View(updateWorkerVM);
                }
                string oldPath = Path.Combine(_env.WebRootPath, "~/assets", "img", dbWorker.Img);
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
                dbWorker.Img = await updateWorkerVM.ImageFile.CreateFileAsync(_env.WebRootPath, "~/assets", "img");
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
