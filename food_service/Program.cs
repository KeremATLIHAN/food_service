using food_service;
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n______ RESTORANTIMIZA HOSGELDINIZ ______");
            Console.WriteLine("1- Giris Yapiniz");
            Console.WriteLine("2- Cikis");

            Console.Write("Seciminiz:");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    var kullanici = Login.login();

                    if(kullanici != null)
                    {
                        if (kullanici.telefon == "admin" && kullanici.sifre == "admin")
                        {
                            Console.WriteLine("Admin girisi basarili ...");
                            AdminPanel.AdminPanelGoruntule();
                        }
                        else
                        {
                            MusteriPanel.PaneliGoster(kullanici);
                        }
                    }
                    break;

                case "2":

                    Console.WriteLine("Uygulamadan cikiliyor ...");
                    return;
                default:
                    Console.WriteLine("Hatali bir giris yaptiniz !!!");
                    break;
            }
        }

    }
}
