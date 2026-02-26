using System;
using System.Collections.Generic;
using System.IO;

namespace Keno
{
    // 2. feladat
    class NapiKeno
    {
        public int ev;
        public int het;
        public int nap;
        public string huzasDatum;
        public List<int> huzottSzamok;

        // 3. feladat
        public NapiKeno(string sor)
        {
            string[] reszek = sor.Split(';');
            ev = int.Parse(reszek[0]);
            het = int.Parse(reszek[1]);
            nap = int.Parse(reszek[2]);
            huzasDatum = reszek[3];
            huzottSzamok = new List<int>();

            for (int i = 4; i < reszek.Length; i++)
            {
                huzottSzamok.Add(int.Parse(reszek[i]));
            }
        }

        // 4. feladat
        public int TalalatSzam(List<int> tippek)
        {
            int db = 0;
            for (int i = 0; i < tippek.Count; i++)
            {
                for (int j = 0; j < huzottSzamok.Count; j++)
                {
                    if (tippek[i] == huzottSzamok[j])
                    {
                        db++;
                    }
                }
            }
            return db;
        }

        // 5. feladat
        public bool Helyes()
        {
            if (huzottSzamok.Count != 20)
            {
                return false;
            }

            for (int i = 0; i < huzottSzamok.Count; i++)
            {
                for (int j = i + 1; j < huzottSzamok.Count; j++)
                {
                    if (huzottSzamok[i] == huzottSzamok[j])
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }

    internal class Program
    {
        // 8. feladat 
        static int Szorzo(List<int> tippek, NapiKeno napi)
        {
            int tipus = tippek.Count;
            int talalat = napi.TalalatSzam(tippek);

            switch (tipus)
            {
                case 1:
                    if (talalat == 1) return 2;
                    break;
                case 2:
                    if (talalat == 2) return 6;
                    break;
                case 3:
                    if (talalat == 3) return 15;
                    if (talalat == 2) return 1;
                    break;
                case 4:
                    if (talalat == 4) return 100;
                    if (talalat == 3) return 2;
                    break;
                case 5:
                    if (talalat == 5) return 200;
                    if (talalat == 4) return 10;
                    if (talalat == 3) return 2;
                    break;
                case 6:
                    if (talalat == 6) return 500;
                    if (talalat == 5) return 20;
                    if (talalat == 4) return 3;
                    if (talalat == 0) return 1;
                    break;
                case 7:
                    if (talalat == 7) return 5000;
                    if (talalat == 6) return 60;
                    if (talalat == 5) return 6;
                    if (talalat == 4) return 1;
                    if (talalat == 0) return 1;
                    break;
                case 8:
                    if (talalat == 8) return 20000;
                    if (talalat == 7) return 350;
                    if (talalat == 6) return 25;
                    if (talalat == 5) return 5;
                    if (talalat == 4) return 1;
                    if (talalat == 0) return 1;
                    break;
                case 9:
                    if (talalat == 9) return 100000;
                    if (talalat == 8) return 1200;
                    if (talalat == 7) return 100;
                    if (talalat == 6) return 12;
                    if (talalat == 5) return 3;
                    if (talalat == 0) return 1;
                    break;
                case 10:
                    if (talalat == 10) return 1000000;
                    if (talalat == 9) return 8000;
                    if (talalat == 8) return 350;
                    if (talalat == 7) return 30;
                    if (talalat == 6) return 3;
                    if (talalat == 5) return 1;
                    if (talalat == 0) return 2;
                    break;
            }
            return 0;
        }

        static void Main(string[] args)
        {
            // 6. feladat
            List<NapiKeno> huzasok = new List<NapiKeno>();

            string[] sorok = File.ReadAllLines("huzasok.csv");

            for (int i = 1; i < sorok.Length; i++)
            {
                NapiKeno napi = new NapiKeno(sorok[i]);
                huzasok.Add(napi);
            }

            Console.WriteLine("6. feladat: Allomany beolvasasa sikeres!");

            // 7. feladat
            int hibas = 0;
            for (int i = 0; i < huzasok.Count; i++)
            {
                if (!huzasok[i].Helyes())
                {
                    hibas++;
                }
            }
            Console.WriteLine($"7. feladat: Hibas sorok szama: {hibas}");

            List<NapiKeno> joHuzasok = new List<NapiKeno>();
            for (int i = 0; i < huzasok.Count; i++)
            {
                if (huzasok[i].Helyes())
                {
                    joHuzasok.Add(huzasok[i]);
                }
            }

            // 9. feladat
            Console.WriteLine("9. feladat: Nyeremeny szamitasa");

            List<int> tippek = new List<int>();
            bool joTipp = false;

            while (!joTipp)
            {
                Console.Write("Kerem a tippjet! Vesszovel elvalasztva sorolja fel a szamokat:");
                string tippInput = Console.ReadLine();
                string[] tippReszek = tippInput.Split(',');

                tippek = new List<int>();
                for (int i = 0; i < tippReszek.Length; i++)
                {
                    tippek.Add(int.Parse(tippReszek[i]));
                }

                if (tippek.Count < 1 || tippek.Count > 10)
                {
                    Console.WriteLine("A jatektipus 1..10 lehet!");
                }
                else
                {
                    joTipp = true;
                }
            }

            bool joOsszeg = false;
            int tet = 0;

            while (!joOsszeg)
            {
                Console.Write("Kerem a fogadasi osszeget! :");
                tet = int.Parse(Console.ReadLine());

                if (tet == 200 || tet == 400 || tet == 600 || tet == 800 || tet == 1000)
                {
                    joOsszeg = true;
                }
                else
                {
                    Console.WriteLine("Hibas osszeg!");
                }
            }

            NapiKeno utolsoNap = joHuzasok[joHuzasok.Count - 1];
            int szorzo = Szorzo(tippek, utolsoNap);

            if (szorzo == 0)
            {
                Console.WriteLine("Sajnos nem nyert!");
            }
            else
            {
                Console.WriteLine($"Nyereménye: {szorzo * tet}");
            }

            // 10. feladat
            Console.WriteLine("10. feladat:");

            List<int> ismerossTippek = new List<int>();
        }
    }
}
