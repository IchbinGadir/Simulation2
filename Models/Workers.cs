using simulation2.Models.Base;

namespace simulation2.Models;

public class Workers : BaseEntity
{
    public string Img { get; set; }
    public string Name { get; set; }
    public int RankId { get; set; }
    public Rank Rank { get; set; }
}
