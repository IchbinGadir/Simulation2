using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simulation2.DAL;
using simulation2.Models;

namespace simulation2.Areas.Admin.Controllers;

[Area("Admin")]

public class RankController: Controller
{
    private readonly AppDbContext _condext;
    public RankController(AppDbContext context)
    {
        _condext = context;
    }
    public async Task<IActionResult> Index() 
    {
        List<Rank> ranks = await _condext.Ranks.ToListAsync();
        return View(ranks);
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(Rank rank)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }
        await _condext.Ranks.AddAsync(rank);
        await _condext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        Rank? rank = await _condext.Ranks.FirstOrDefaultAsync(r => r.Id == id);
        if (rank == null) 
        { 
            return NotFound(); 
        }
            
            
        return View(rank);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Rank rank)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }
        Rank? dbrank = await _condext.Ranks.FirstOrDefaultAsync(r => r.Id == id);
        if (dbrank == null)
        {
            return NotFound();
        }

        if (await _condext.Ranks.AnyAsync(r => r.Name == rank.Name && r.Id != dbrank.Id)) 
        {
            ModelState.AddModelError("Name", "This rank name is already exists");
            return View(rank);
        }


            dbrank.Name = rank.Name;
        await _condext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        Rank? rank = await _condext.Ranks.FirstOrDefaultAsync(r => r.Id == id);
        if (rank == null)
        {
            return NotFound();
        }
        _condext.Ranks.Remove(rank);
        await _condext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

}
