
using simulation2.Models;

namespace simulation2.Areas.Admin.ViewModels.Worker;

public class UpdateWorkerVM
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int RankId { get; set; }
    public IFormFile? ImageFile { get; set; }
    public List<Rank> Ranks { get; set; } = new List<Rank>();
}
