using System;

public class OduncIslemi
{
    public long Id { get; set; }
    public long UyeId { get; set; }
    public long KitapId { get; set; }
    public DateTime IslemTarihi { get; set; }
    public virtual Uye Uye { get; set; }
    public virtual Kitap Kitap { get; set; }
}