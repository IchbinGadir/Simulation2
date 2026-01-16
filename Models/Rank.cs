using simulation2.Models.Base;

namespace simulation2.Models;

public class Rank : BaseEntity
{
    public string Name { get; set; }
    public List<Workers> Workers { get; set; }
}
