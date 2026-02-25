using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Kontrolltöö_25._02._2026
{
    public static class Alamfunktsioonid
    {
        public static void KytuseKalkulaator()
        {
            //1.Läbitud teepikkus(km).
            //2.Kütusekulu 100km kohta(liitrit).
            //3.Kütuse liitri hind(€).
            //Tegevus:
            //Arvuta, kui palju kütust kulus reisi peale kokku.
            //Arvuta reisi maksumus.
            //Väljasta tulemused kasutajale viisakalt vormindatult(nt 2 komakohta).

            Console.WriteLine("Sisesta läbitud teepikkus (km): ");
            int teepikkus = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta kütusekulu 100km kohta (liitrit): ");
            int kutusekulu = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta kütuse liitri hind (€): ");
            float liitriHind = float.Parse(Console.ReadLine());
            float hind100kmeest = kutusekulu * liitriHind;
            float kokkuReisiMaks = hind100kmeest * teepikkus;
            float kokkukutust = kutusekulu * teepikkus;
            Console.WriteLine($"Teie kütust kulus reisi peale {kokkukutust}");
            Console.WriteLine($"Teie reisi maksumus on {kokkuReisiMaks}€");
        }

        public static void HindaIsikukood()
        {
            //Kontrolli, kas pikkus on täpselt 11 märki.Kui ei ole, teata viga.
            //Esimese numbri põhjal otsusta sugu ja sünniajandi algus:
            //1, 3, 5->Mees
            //2, 4, 6->Naine
            //Muul juhul-> "Tundmatu"

            Console.WriteLine("Sisesta oma isikukood: ");
            string isikukood = Console.ReadLine();
            if (isikukood.Length == 11)
            {
                string esimeneNum = isikukood.Substring(0,1);
                if (esimeneNum == "1" || esimeneNum == "3" || esimeneNum == "5")
                {
                    Console.WriteLine("Te olete mees");
                }
                else if (esimeneNum == "2" || esimeneNum == "4" || esimeneNum == "6")
                {
                    Console.WriteLine("Te olete näine");
                }
                else
                {
                    Console.WriteLine("Tundmatu");
                }
            }
            else
            {
                return;
            }
        }

        public static void TaringuMang()
        {

        }

        public static void ArvutaPalk()
        {
            
        }
    }
}
