using System.Collections.Generic;

public class Uye
{
    public long Id { get; set; }
    public string AdSoyad { get; set; } 
    public string Telefon { get; set; }  
    public virtual ICollection<OduncIslemi> OduncIslemleri { get; set; } = new List<OduncIslemi>();
}