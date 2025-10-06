using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace SZL_gokart
{
    internal class Program
    {

        #region 0.feladat
        // 0. feladat – Alaposztályok, adattagok és alapfunkciók

        class Gokart
        {
            // Gokart pálya adatai
            public string gokardnev { get; set; }
            public string cim { get; set; }
            public string telefon_sz { get; set; }
            public string web { get; set; }
            public DateTime ido { get; set; }

            // Foglalások listája
            private List<Foglalas> foglalasok;

            // Konstruktor (példányosításkor meghívódik)
            public Gokart(string gokardnev, string cim, string web, string telefon_sz)
            {
                this.gokardnev = gokardnev;
                this.cim = cim;
                this.telefon_sz = telefon_sz;
                this.web = web;
                this.foglalasok = new List<Foglalas>();
            }

            // 4. feladat – Táblázat kiíratása, szabad/foglalt időpontok jelölése
            public void printTablazat()
            {
                DateTime legkesobbiFoglalas = DateTime.Now;

                // Meghatározza a legutolsó foglalás időpontját
                foreach (var fog in foglalasok)
                {
                    if (legkesobbiFoglalas < fog.mikortol)
                    {
                        legkesobbiFoglalas = fog.mikortol;
                    }
                }

                // A mai naptól számított napok
                DateTime mainap = DateTime.Now;
                int napokszama = legkesobbiFoglalas.Subtract(mainap).Days + 1;
                int nyitasiIdo = 8;
                int zarasiIdo = 19;
                int oszlopokSzama = (zarasiIdo - 1) - nyitasiIdo;

                // Fejléc (órák)
                for (int i = 0; i < oszlopokSzama + 1; i++)
                {
                    if (i == 0)
                    {
                        Console.Write("------\t\t");
                    }
                    else
                    {
                        Console.Write($"{nyitasiIdo + i}-{nyitasiIdo + i + 1}\t");
                    }
                }
                Console.WriteLine("");

                // Táblázat kitöltése
                for (int i = 0; i < napokszama; i++)
                {
                    DateTime aktualisDatum = mainap.AddDays(i);
                    Console.Write($"{aktualisDatum:yyyy.MM.dd}\t\t");

                    for (int j = 0; j < oszlopokSzama; j++)
                    {
                        DateTime oraKezdete = aktualisDatum.Date.AddHours(nyitasiIdo + j);
                        bool foglalt = false;

                        // Ellenőrzi, hogy van-e foglalás az adott időpontban
                        foreach (var f in foglalasok)
                        {
                            DateTime fVege = f.mikortol.AddHours(f.idotartam);
                            if (oraKezdete >= f.mikortol && oraKezdete < fVege)
                            {
                                foglalt = true;
                                break;
                            }
                        }

                        // Színes kijelzés – foglalt/piros, szabad/zöld
                        if (foglalt)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("FOGLALT\t");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("SZABAD\t");
                            Console.ResetColor();
                        }
                    }
                    Console.WriteLine("");
                }
            }

            // 3. feladat – Új foglalás hozzáadása és ellenőrzése
            public void ujFoglalas(Foglalas uj)
            {
                DateTime nyit = uj.mikortol.Date.AddHours(8);
                DateTime zar = uj.mikortol.Date.AddHours(19);

                // Nyitvatartáson kívül van?
                if (uj.mikortol < nyit || uj.mikortol.AddHours(uj.idotartam) > zar)
                {
                    Console.WriteLine("A foglalás kívül esik a nyitvatartási időn.");
                    return;
                }

                // Időtartam ellenőrzése
                if (uj.idotartam < Foglalas.MIN_IDOTARTAM || uj.idotartam > Foglalas.MAX_IDOTARTAM)
                {
                    Console.WriteLine("Csak 1 vagy 2 órás foglalás engedélyezett.");
                    return;
                }

                // Létszám ellenőrzése
                if (uj.versenyzokSzama < Foglalas.MIN_VERSENYZO_SZAM || uj.versenyzokSzama > Foglalas.MAX_VERSENYZO_SZAM)
                {
                    Console.WriteLine("A versenyzők száma csak 8 és 20 között lehet.");
                    return;
                }

                // Ütközés-ellenőrzés más foglalásokkal
                foreach (var f in foglalasok)
                {
                    DateTime fVege = f.mikortol.AddHours(f.idotartam);
                    DateTime ujVege = uj.mikortol.AddHours(uj.idotartam);

                    if (!(ujVege <= f.mikortol || uj.mikortol >= fVege))
                    {
                        Console.WriteLine($"Ütközés a {f.mikortol:t} kezdésű foglalással!");
                        return;
                    }
                }

                // Ha minden rendben, foglalás hozzáadása
                foglalasok.Add(uj);
                Console.WriteLine($"Foglalás rögzítve: {uj.mikortol:t}-{uj.mikortol.AddHours(uj.idotartam):t} között, {uj.versenyzokSzama} fő részére.");
            }
        }

        // Foglalás osztály
        class Foglalas
        {
            public static readonly byte MIN_IDOTARTAM = 1;
            public static readonly byte MAX_IDOTARTAM = 2;
            public static readonly byte MIN_VERSENYZO_SZAM = 8;
            public static readonly byte MAX_VERSENYZO_SZAM = 20;

            public DateTime mikortol;
            public double idotartam;
            public byte versenyzokSzama;

            public Foglalas(DateTime mikortol, double idotartam, byte versenyzokSzama)
            {
                this.mikortol = mikortol;
                this.idotartam = idotartam;
                this.versenyzokSzama = versenyzokSzama;
            }
        }

        // Versenyző adatait tároló osztály
        class Versenyzo
        {
            public string ver_keresztN { get; set; }
            public string ver_vezetN { get; set; }
            public DateTime vez_szuletes_datum { get; set; }
            public string ver_ID { get; set; }
            public string vez_eamil { get; set; }

            public Versenyzo(string ver_keresztN, string ver_vezetN, DateTime vez_szuletes_datum)
            {
                this.ver_keresztN = ver_keresztN;
                this.ver_vezetN = ver_vezetN;
                this.vez_szuletes_datum = vez_szuletes_datum;

                // Automatikusan generált ID és email
                this.ver_ID = $"GO-{this.asciiConvert(this.ver_vezetN)}{this.asciiConvert(this.ver_keresztN)}-{this.vez_szuletes_datum:yyyyMMdd}";
                this.vez_eamil = $"{this.asciiConvert(this.ver_vezetN.ToLower())}.{this.asciiConvert(this.ver_keresztN.ToLower())}@gamil.com";
            }

            private string asciiConvert(string szoveg)
            {
                char[,] convertMap = {
                    { 'ö', 'o'}, { 'ő', 'o'}, { 'ó', 'o'},
                    { 'ü', 'u'}, { 'ű', 'u'}, { 'ú', 'u'},
                    { 'á', 'a'}, { 'é', 'e'}, { 'í', 'i'},
                };

                char[] kiminet = szoveg.ToCharArray();
                for (int i = 0; i < kiminet.Length; i++)
                {
                    for (int j = 0; j < convertMap.GetLength(0); j++)
                    {
                        if (kiminet[i] == convertMap[j, 0])
                        {
                            kiminet[i] = convertMap[j, 1];
                        }
                    }
                }

                return String.Join("", kiminet);
            }
        }
        #endregion

        static void Main(string[] args)
        {
            #region 1.feladat
            // Alap gokartpálya adatok kiírása
            Console.WriteLine("SZL, 2025.09.15, Gokart időpontfoglaló - Egyéni kisprojekt");
            Console.WriteLine("1.feladat:");
            string gokardnev = "Gocard Land";
            string gokardcim = "9111 Mucsaj Röcsöge, Hátmittudomén út 45";
            string gokardcallNum = "+36-30-426-911-1265";
            string gokardDomainC = "Gocard Land";
            #endregion

            #region 2.feladat
            
            Console.WriteLine("2.feladat:");
            string[] keresztnevek = File.ReadAllLines("keresztnevek.txt", Encoding.UTF8)[0].Split(',');
            string[] vezeteknevek = File.ReadAllLines("vezeteknevek.txt", Encoding.UTF8)[0].Split(',');
            Random rnd = new Random();
            int versenzokSzama = rnd.Next(1, 151);
            Versenyzo[] versenyzok = new Versenyzo[versenzokSzama];

            for (int i = 0; i < versenzokSzama; i++)
            {
                int randomKereszNevIndex = rnd.Next(0, keresztnevek.Length);
                int randomVezetekNevIndex = rnd.Next(0, vezeteknevek.Length);
                DateTime randomSzulDatum = randomDate();

                string randomKeresztNev = keresztnevek[randomKereszNevIndex].Trim('"');
                string randomVezetekNev = vezeteknevek[randomVezetekNevIndex].Trim('"');

                versenyzok[i] = new Versenyzo(randomKeresztNev, randomVezetekNev, randomSzulDatum);
            }
            #endregion
            #region 3.feladat:
            Console.WriteLine("3.feladat:");
            Gokart palya = new Gokart(gokardnev, gokardcim, gokardDomainC, gokardcallNum);

            Console.Write("Foglalás kezdete (pl. 2025.10.06 10:00): ");
            DateTime kezdes = DateTime.Parse(Console.ReadLine());

            Console.Write("Időtartam (1 vagy 2 óra): ");
            double idotart = double.Parse(Console.ReadLine());

            Console.Write("Versenyzők száma (8-20): ");
            byte letszam = byte.Parse(Console.ReadLine());

            Foglalas f1 = new Foglalas(kezdes, idotart, letszam);
            palya.ujFoglalas(f1);

            
            Console.WriteLine("4.feladat:");
            palya.printTablazat();
            #endregion

            Console.ReadKey();
        }

        // véletlen szerű születési dátumok létrehozása
        private static DateTime randomDate()
        {
            Random rnd = new Random();
            int ev = rnd.Next(1980, 2015);
            int honap = rnd.Next(1, 13);
            int nap = rnd.Next(1, DateTime.DaysInMonth(ev, honap));
            return new DateTime(ev, honap, nap);
        }
    }
}
