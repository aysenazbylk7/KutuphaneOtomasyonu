using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class VeritabaniYonetici
{
    public void KitapEkle(Kitap yeniKitap)
    {
        using var context = new KutuphaneContext();
        context.Kitaplar.Add(yeniKitap);
        context.SaveChanges();
    }

    public List<Kitap> TumKitaplariGetir()
    {
        using var context = new KutuphaneContext();
        return context.Kitaplar.ToList();
    }

    public void KitapGuncelle(long kitapId, string yeniKitapAdi, string yeniYazarAdi)
    {
        using var context = new KutuphaneContext();
        var bulunankitap = context.Kitaplar.Find(kitapId);
        if (bulunankitap != null)
        {
            bulunankitap.KitapAdi = yeniKitapAdi;
            bulunankitap.YazarAdi = yeniYazarAdi;
            context.SaveChanges();
        }
    }

    public void KitapSil(long kitapId)
    {
        using var context = new KutuphaneContext();
        var bulunankitap = context.Kitaplar.Find(kitapId);
        if (bulunankitap != null)
        {
            context.Kitaplar.Remove(bulunankitap);
            context.SaveChanges();
        }
    }

    public void UyeEkle(Uye yeniUye)
    {
        using var context = new KutuphaneContext();
        context.Uyeler.Add(yeniUye);
        context.SaveChanges();
    }

    public void UyeGuncelle(long uyeId, string yeniAdSoyad, string yeniTelefon)
    {
        using var context = new KutuphaneContext();
        var bulunanUye = context.Uyeler.Find(uyeId);
        if (bulunanUye != null)
        {
            bulunanUye.AdSoyad = yeniAdSoyad;
            bulunanUye.Telefon = yeniTelefon;
            context.SaveChanges();
        }
    }

    public void UyeSil(long uyeId)
    {
        using var context = new KutuphaneContext();
        var bulunanUye = context.Uyeler.Find(uyeId);
        if (bulunanUye != null)
        {
            context.Uyeler.Remove(bulunanUye);
            context.SaveChanges();
        }
    }

    public void OduncVer(long uyeId, long kitapId)
    {
        using var context = new KutuphaneContext();
        var yeniIslem = new OduncIslemi
        {
            UyeId = uyeId,
            KitapId = kitapId,
            IslemTarihi = DateTime.Now
        };
        context.OduncIslemleri.Add(yeniIslem);
        context.SaveChanges();
    }

    public List<OduncIslemi> TumOduncIslemleriniGetir()
    {
        using var context = new KutuphaneContext();
        return context.OduncIslemleri
                      .Include(o => o.Uye)
                      .Include(o => o.Kitap)
                      .ToList();
    }

    public void KitapIadeAl(long islemId)
    {
        using var context = new KutuphaneContext();
        var bulunanIslem = context.OduncIslemleri.Find(islemId);
        if (bulunanIslem != null)
        {
            context.OduncIslemleri.Remove(bulunanIslem);
            context.SaveChanges();
        }
    }
}