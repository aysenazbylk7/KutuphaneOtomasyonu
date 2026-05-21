using System.Collections.Generic;

public class Kitap
{
    public long Id { get; set; }
    public string KitapAdi { get; set; } 
    public string YazarAdi { get; set; } 
    public virtual ICollection<OduncIslemi> OduncIslemleri { get; set; } = new List<OduncIslemi>();
}