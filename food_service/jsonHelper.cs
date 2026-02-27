using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace food_service.Helpers
{
    internal class jsonHelper
    {
        private static string filepath = "musteriler.json";

        public static void Kaydet(List<musteri> musteriler)
        {
            var json = JsonSerializer.Serialize(musteriler, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
        }


        public static List<musteri> Yukle()
        {
            if (!File.Exists(filepath))
                return new List<musteri>();

            var json = File.ReadAllText(filepath);

            return JsonSerializer.Deserialize<List<musteri>>(json)
                ?? new List<musteri>();
        }

        public static List<musteri> MusterileriGetir()
        {
            if (!File.Exists(filepath))
                return new List<musteri>();
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<List<musteri>>(json);
        }

        public static void MusterileriKaydet(List<musteri> musteriler)
        {
            string json = JsonSerializer.Serialize(musteriler,new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filepath, json);
        }

        public static List<kategori> KategorileriGetir()
        {
            if (!File.Exists("kategoriler.json"))
                return new List<kategori>();
            string json = File.ReadAllText("kategoriler.json");
            var data = JsonSerializer.Deserialize<List<kategori>>(json);
            return data ?? new List<kategori>();
        }

        public static void KategorileriKaydet(List<kategori> liste)
        {
            string json = JsonSerializer.Serialize(liste);
            File.WriteAllText("kategoriler.json", json);
        }

        public static List<yemek> YemekleriGetir()
        {
            if (!File.Exists("yemekler.json"))
                return new List<yemek>();

            string json = File.ReadAllText("yemekler.json");
            var data =JsonSerializer.Deserialize<List<yemek>>(json);
            return data ?? new List<yemek>();
        }

        public static void YemekleriKaydet(List<yemek> liste)
        {
            string json = JsonSerializer.Serialize(liste, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("yemekler.json", json);
        }

        public static List<Siparis> SiparisleriGetir()
        {
            if (!File.Exists("siparis.json"))
                return new List<Siparis>();

            var json = File.ReadAllText("siparis.json");
            return JsonSerializer.Deserialize<List<Siparis>>(json);
        }

        public static void SiparisleriKaydet(List<Siparis> siparisler)
        {
            var json = JsonSerializer.Serialize(siparisler, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("siparis.json", json);
        }
    }
}
