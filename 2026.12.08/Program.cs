using System;

class Program
{
    // =====================================================================
    // FŐPROGRAM
    // A Main csak meghívja egymás után a három feladat függvényét.
    // =====================================================================
    static void Main()
    {
        Console.WriteLine("===== 1. feladat =====");
        Feladat1();

        Console.WriteLine();
        Console.WriteLine("===== 2. feladat =====");
        Feladat2();

        Console.WriteLine();
        Console.WriteLine("===== 3. feladat =====");
        Feladat3();

        // Megvárjuk egy billentyű lenyomását, hogy ne záródjon be azonnal az ablak
        Console.WriteLine();
        Console.WriteLine("Nyomjon meg egy billentyűt a kilépéshez...");
        Console.ReadKey();
    }

    // =====================================================================
    // SEGÉDFÜGGVÉNY: ellenőrzött egész szám beolvasás
    // Addig kér be számot, amíg a felhasználó egy [min, max] közötti
    // egész számot nem ad meg. Ezt mindhárom feladat használja, ezért
    // nem kell háromszor leírni ugyanazt a kódot.
    //   uzenet: ezt a szöveget írja ki a bekérés előtt
    //   min, max: az elfogadható érték alsó és felső határa
    //   visszatérési érték: a beolvasott, ellenőrzött szám
    // =====================================================================
    static int EllenorzottBeolvasas(string uzenet, int min, int max)
    {
        string s;       // ide kerül a beírt szöveg
        int n;          // ide kerül a számmá alakított érték
        bool success;   // sikerült-e számmá alakítani a szöveget

        // Külső ciklus: addig ismétel, amíg a szám a [min, max] tartományba nem esik
        do
        {
            Console.WriteLine(uzenet);

            // Belső ciklus: addig ismétel, amíg a felhasználó számot nem ír be
            do
            {
                s = Console.ReadLine();                 // szöveg beolvasása
                success = Int32.TryParse(s, out n);     // megpróbáljuk számmá alakítani

                if (!success)                           // ha nem sikerült...
                    Console.WriteLine("Ez nem szám!");  // ...hibaüzenet
            } while (!success);

        } while (n < min || n > max);

        return n;  // a már biztosan helyes számot adjuk vissza
    }

    // =====================================================================
    // SEGÉDFÜGGVÉNY: legnagyobb közös osztó (euklideszi algoritmus)
    // Lényege: az a és b lnko-ja ugyanaz, mint b és (a % b) lnko-ja.
    // Ezt addig ismételjük, amíg b nulla nem lesz; ekkor a az lnko.
    // Példa: Lnko(10, 4) -> Lnko(4, 2) -> Lnko(2, 0) -> 2
    // =====================================================================
    static int Lnko(int a, int b)
    {
        while (b != 0)
        {
            int maradek = a % b;  // a osztva b maradéka
            a = b;                // b lép a helyére
            b = maradek;          // a maradék lesz az új b
        }
        return a;
    }

    // =====================================================================
    // 1. FELADAT
    // 10-től indulva kiírja az első N darab relatív prím számpárt.
    // Két szám relatív prím, ha a legnagyobb közös osztójuk 1.
    // =====================================================================
    static void Feladat1()
    {
        // N beolvasása 1 és 10 között
        int n = EllenorzottBeolvasas("Adjon meg egy számot 1 és 10 között:", 1, 10);
        Console.WriteLine("n = " + n);

        int db = 0;      // eddig megtalált relatív prím párok száma
        int a = 10;      // a pár első tagja: 10-től indulunk
        int b = a + 1;   // a pár második tagja: a következő számtól indul

        // Addig keresünk, amíg meg nem lesz mind az N pár
        while (db < n)
        {
            // Ha a két szám lnko-ja 1, akkor relatív prímek
            if (Lnko(a, b) == 1)
            {
                Console.WriteLine("(" + a + ", " + b + ")");  // pár kiírása
                db++;                                          // eggyel több párt találtunk
            }
            b++;  // a következő számot vizsgáljuk
        }
    }

    // =====================================================================
    // 2. FELADAT
    // Beolvas 1-5 nevet egy string tömbbe, majd:
    //   a) megállapítja, van-e ismétlődő név
    //   b) megszámolja, hány név kezdődik 'A' betűvel
    // =====================================================================
    static void Feladat2()
    {
        // A tömb méretének beolvasása 1 és 5 között
        int meret = EllenorzottBeolvasas("Hány nevet szeretne megadni? (1 és 5 között)", 1, 5);

        // A string tömb létrehozása a beolvasott mérettel
        string[] nevek = new string[meret];

        // A tömb feltöltése nevekkel
        for (int i = 0; i < nevek.Length; i++)
        {
            Console.Write((i + 1) + ". név: ");  // i+1, hogy 1-től számozzunk, ne 0-tól
            nevek[i] = Console.ReadLine();
        }

        // ---------- a) Van-e többször előforduló név? ----------
        bool vanIsmetlodo = false;  // kezdetben feltételezzük, hogy nincs

        // Minden nevet összehasonlítunk az összes utána következővel.
        // j mindig i+1-től indul, így minden párt csak egyszer vizsgálunk,
        // és egy nevet sem hasonlítunk önmagával.
        // A "&& !vanIsmetlodo" miatt a ciklus leáll, amint találtunk egyezést.
        for (int i = 0; i < nevek.Length - 1 && !vanIsmetlodo; i++)
        {
            for (int j = i + 1; j < nevek.Length && !vanIsmetlodo; j++)
            {
                // Equals: kis- és nagybetű érzékeny összehasonlítás
                if (nevek[i].Equals(nevek[j]))
                    vanIsmetlodo = true;
            }
        }

        // Eredmény kiírása
        if (vanIsmetlodo)
            Console.WriteLine("a) Van olyan név, ami többször előfordul.");
        else
            Console.WriteLine("a) Nincs ismétlődő név.");

        // ---------- b) Hány név kezdődik 'A' betűvel? ----------
        int aDb = 0;  // számláló

        for (int i = 0; i < nevek.Length; i++)
        {
            // nevek[i][0] a név első karaktere.
            // Előtte ellenőrizzük, hogy a név nem üres, mert üres szövegnek
            // nincs 0. karaktere, és a program hibával leállna.
            if (nevek[i].Length > 0 && nevek[i][0] == 'A')
                aDb++;
        }

        Console.WriteLine("b) 'A' betűvel kezdődő nevek száma: " + aDb);
    }

    // =====================================================================
    // 3. FELADAT
    // Jagged array (fűrészfogas tömb): 5 sor, de a sorok hossza különböző.
    // Minden sor egy embert jelent:
    //   adatok[i][0]      -> az ember neve
    //   adatok[i][1..]    -> az email címei (0-3 darab)
    // Végül megszámolja, hány embernek van egynél több email címe.
    // =====================================================================
    static void Feladat3()
    {
        // 5 soros tömb, a sorok hosszát még NEM adjuk meg (üres [] a végén)
        string[][] adatok = new string[5][];

        for (int i = 0; i < adatok.Length; i++)
        {
            // Név beolvasása
            Console.Write((i + 1) + ". ember neve: ");
            string nev = Console.ReadLine();

            // Email címek számának beolvasása 0 és 3 között
            int emailDb = EllenorzottBeolvasas("Hány email címe van? (0 és 3 között)", 0, 3);

            // Most hozzuk létre az i. sort, pont akkorára, amekkora kell:
            // 1 hely a névnek + emailDb hely az email címeknek
            adatok[i] = new string[emailDb + 1];
            adatok[i][0] = nev;  // a 0. helyre a név kerül

            // Email címek beolvasása az 1. indextől kezdve
            for (int j = 1; j < adatok[i].Length; j++)
            {
                Console.Write("   " + j + ". email cím: ");
                adatok[i][j] = Console.ReadLine();
            }
        }

        // Megszámoljuk, hány embernek van egynél több email címe
        int tobbEmailDb = 0;

        for (int i = 0; i < adatok.Length; i++)
        {
            // A sor hossza - 1 = email címek száma (mert a 0. elem a név)
            int emailekSzama = adatok[i].Length - 1;

            if (emailekSzama > 1)
                tobbEmailDb++;
        }

        Console.WriteLine("Egynél több email címe " + tobbEmailDb + " embernek van.");
    }
}