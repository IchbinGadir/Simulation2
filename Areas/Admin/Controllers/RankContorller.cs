using Microsoft.AspNetCore.Mvc;

namespace simulation2.Areas.Admin.Controllers;

[Area("Admin")]

public class RankContorller: Controller
{
    public IActionResult Index() 
    {
        return View();
    }
}
