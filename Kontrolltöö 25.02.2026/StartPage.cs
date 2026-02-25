

using Kontrolltöö_25._02._2026;

namespace Kontrolltöö
{
    public class StartPage
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Vali tegevus: \n0 - Välju\n1 - Kütuse kalkulaator\n2 - Isikukoodi analüüs\n3 - Täringumäng\n4 - Palgaarvestus\n");
            int valik = int.Parse(Console.ReadLine());
            switch (valik)
            {
                default:
                    break;
                case 0:
                    return;
                case 1:
                    Alamfunktsioonid.KytuseKalkulaator();
                    break;
                case 2:
                    Alamfunktsioonid.HindaIsikukood();
                    break;
                case 3:
                    Alamfunktsioonid.TaringuMang();
                    break;
                case 4:
                    Alamfunktsioonid.ArvutaPalk();
                    break;

            }
        } 
    }
}
