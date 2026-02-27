using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using food_service.Helpers;
using food_service;
using System.Runtime.CompilerServices;

namespace food_service
{
    public class SepetIcerik
    {
        public yemek yemek { get; set; }
        public int adet { get; set; }
    }

    public class Sepet
    {
        public List<SepetIcerik> urunler { get; set; } = new List<SepetIcerik>();

        public void UrunEkle(yemek secilenYemek, int adet)
        {
            var mevcut = urunler.FirstOrDefault(x => x.yemek.id == secilenYemek.id);
            if(mevcut != null)
            {
                mevcut.adet += adet;
            }
            else
            {
                urunler.Add(new SepetIcerik { yemek = secilenYemek, adet = adet });
            }
            Console.WriteLine($"{adet} adet {secilenYemek.adi} sepete eklendi.");
        }

        public void SepetiGoruntule()
        {
            Console.WriteLine("______ SEPETINIZ ______");
            if(urunler.Count == 0)
            {
                Console.WriteLine("Henuz sepete bir urun eklemediniz !!!");
                return;
            }
            double toplam = 0;  
            foreach(var item in urunler)
            {
                Console.WriteLine($"{item.yemek.id}-{item.yemek.adi} * {item.adet} = {item.adet * item.yemek.fiyat} TL");
                toplam += item.adet*item.yemek.fiyat;
            }
            Console.WriteLine($"Toplam: {toplam} TL");
        }

        public void UrunSil(int yemekId)
        {
            var urun = urunler.FirstOrDefault(x => x.yemek.id ==yemekId);
            if(urun != null)
            {
                urunler.Remove(urun);
                Console.WriteLine("Secilen urun sepetten silindi.");
            }
            else
            {
                Console.WriteLine("Belirtilen urun sepetinizde bulunamadi !!!");
            }
        }

        public void AdetGuncelle(int yemekId, int yeniAdet)
        {
            var urun = urunler.FirstOrDefault(x => x.yemek.id == yemekId);
            if( urun != null)
            {
                urun.adet = yeniAdet;
                Console.WriteLine($"Belirtilen urun icin talep edilen miktak {yeniAdet} olarak guncellendi.");
            }
            else
            {
                Console.WriteLine("Belirtilen urun sepetinizde bulunamadi !!!");
            }
        }

        public decimal ToplamTutarHesapla()
        {
            return (decimal)urunler.Sum(x => x.adet * x.yemek.fiyat);
        }

        public bool SepetOnay()
        {
            if (urunler.Count == 0)
            {
                Console.WriteLine("Henuz sepete bir urun eklenmedi, sepetiniz bos !!!");
                return false;
            }
            SepetiGoruntule();

            Console.Write("Sepeti onaylamak istiyor musunuz? (E/H)");
            string secim = Console.ReadLine();

            if(secim.ToUpper() == "E")
            {
                Console.WriteLine("Sepetiniz onaylandi.");
                return true;
            }
            else
            {
                urunler.Clear();
                Console.WriteLine("Sepetiniz bosaltildi !!!");
                return false;
            }
        }

        public void SepetiOnayla(musteri aktifMusteri)
        {
            if(urunler.Count == 0)
            {
                Console.WriteLine("Sepetiniz bos !!!");
                return;
            }
            if(aktifMusteri.adresler.Count == 0)
            {
                Console.WriteLine("Kayitli bir adres bilgisi bulunmamaktadir !!!");
                return;
            }

            Console.WriteLine("Lutfen adres seciniz:");
            for (int i = 0; i < aktifMusteri.adresler.Count();  i++)
            {
                var a = aktifMusteri.adresler[i];
                Console.WriteLine($"{i + 1}-{a.baslik} | {a.il}/{a.ilce}");
            }

            int adresIndex = int.Parse(Console.ReadLine()) -1;
            var secilenAdres = aktifMusteri.adresler[adresIndex];

            if(aktifMusteri.kartlar.Count() == 0)
            {
                Console.WriteLine("Kayitli bir kredi karti bilginiz bulunmamaktadir !!!");
                return;
            }

            Console.WriteLine("Lutfen kredi karti seciniz:");
            for (int i = 0; i < aktifMusteri.kartlar.Count(); i++)
            {
                Console.WriteLine($"{i+1} - {aktifMusteri.kartlar[i].kartSahibi}");
            }

            int kartIndex = int.Parse(Console.ReadLine()) - 1;
            var secilenKart = aktifMusteri.kartlar[kartIndex];

            var siparisler = jsonHelper.SiparisleriGetir();

            Siparis siparis = new Siparis
            {
                id = siparisler.Count() + 1,
                musteriId = aktifMusteri.id,
                urunler = new List<SepetIcerik>(urunler),
                toplamTutar = ToplamTutarHesapla(),
                tarih = DateTime.Now,
                adres = secilenAdres,
                kart = secilenKart
            };

            siparisler.Add(siparis);
            jsonHelper.SiparisleriKaydet(siparisler);

            Console.WriteLine("Siparis olusturuldu.");

            urunler.Clear();
        }
    }

}
