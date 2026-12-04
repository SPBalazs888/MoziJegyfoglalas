using System;
using System.Text;

namespace MoziJegyfoglalas
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    if (i <= 4) 
                    {
                        Console.WriteLine($"{i + 1}. hely:    X     {HelyAra(i)}Ft");
                    }

                    else if (i <= 14)
                    {
                        Console.WriteLine($"{i + 1}. hely:    X     {HelyAra(i)}Ft");
                    }

                    else
                    {
                        Console.WriteLine($"{i + 1}. hely:    X     {HelyAra(i)}Ft");
                    }
                    
                }
                else
                {
                    if (i <= 4)
                    {
                        Console.WriteLine($"{i + 1}. hely:    O      {HelyAra(i)}Ft");
                    }

                    else if (i <= 14)
                    {
                        Console.WriteLine($"{i + 1}. hely:    O      {HelyAra(i)}Ft");
                    }

                    else
                    {
                        Console.WriteLine($"{i + 1}. hely:    O      {HelyAra(i)}Ft");
                    }

                }

            }

            Console.ReadLine();
        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        { 
            int akarthely = SzamBekeres("Add meg melyik helyet szeretnéd lefoglalni: ");
            if (Foglalt[akarthely-1])
            {
                Console.WriteLine("Ez a hely már le lett foglalva");
            }
            else
            {
                Console.WriteLine("A hely le lett foglalva");
                Foglalt[akarthely - 1] = true;
                Console.WriteLine($"A jegy ára {HelyAra(akarthely)}Ft");
            }
        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            int lemondhely = SzamBekeres("Add meg melyik helyet szeretnéd lemondani: ");
            if (Foglalt[lemondhely - 1])
            {
                Console.WriteLine("Ez a hely lemondásra került");
                Foglalt[lemondhely - 1] = false;
            }
            else
            {
                Console.WriteLine("A hely még nem lett lefoglalva");
            }
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");
            int szabad = 0;
            double foglalt = 0;
            int bevetel = 0;

            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i])
                {
                    if (i <= 4)
                    {
                        
                        bevetel += HelyAra(i);
                        foglalt++;
                    }

                    else if (i <= 14)
                    {
                        
                        foglalt++;
                        bevetel += HelyAra(i);
                    }

                    else
                    {
                        
                        foglalt++;
                        bevetel += HelyAra(i);
                    }

                }
                else
                {
                    if (i <= 4)
                    {
                        
                        szabad++;
                    }

                    else if (i <= 14)
                    {
                        
                        szabad++;
                    }

                    else
                    {
                        
                        szabad++;
                    }

                }

            }
            Console.WriteLine($"Foglalt helyek: {foglalt}");
            Console.WriteLine($"Szabad helyek: {szabad}");
            Console.WriteLine($"Várható bevétel: {bevetel}");
            Console.WriteLine($"Foglalt helyek százalékos értéke: {foglalt / 20 * 100}%");
        }
         
        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            bool talalat = false;
            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (!Foglalt[i])
                {
                    Console.WriteLine($"Az első szabad hely: {i + 1}");
                    talalat = true;
                    return;
                }
                
            }
            if (talalat)
            {
                Console.WriteLine("Nincs szabad hely");
            }
            Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");
        }
    }
}
