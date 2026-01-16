using Microsoft.AspNetCore.Mvc;
using simulation2.DAL;
using simulation2.Models;
using Microsoft.EntityFrameworkCore;

namespace simulation2.Controllers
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
            List<Workers> workers = await _context.Workers
                .Include(x => x.Rank)
                .ToListAsync();
            return View(workers);
        }
    }
}
