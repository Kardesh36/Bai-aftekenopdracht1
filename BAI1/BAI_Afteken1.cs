using System;
using System.Collections.Generic;

namespace BAI
{
    public class BAI_Afteken1
    {
        private const string BASE27CIJFERS = "-ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        // ***************
        // * OPGAVE 1a/b *
        // ***************
        public static UInt64 Opg1aDecodeBase27(string base27getal)
        {
            UInt64 resultaat = 0;
            foreach (char c in base27getal)
            {
                int waarde = BASE27CIJFERS.IndexOf(c);
                resultaat = resultaat * 27 + (UInt64)waarde;
            }
            return resultaat;
        }

        public static string Opg1bEncodeBase27(UInt64 base10getal)
        {
            if (base10getal == 0) return "-";

            Stack<char> stack = new Stack<char>();
            while (base10getal > 0)
            {
                UInt64 rest = base10getal % 27;
                stack.Push(BASE27CIJFERS[(int)rest]);
                base10getal /= 27;
            }
            return new string(stack.ToArray());
        }

        // ***************
        // * OPGAVE 2a/b *
        // ***************
        public static Stack<UInt64> Opdr2aWoordStack(List<string> woorden)
        {
            Stack<UInt64> stack = new Stack<UInt64>();
            foreach (string woord in woorden)
            {
                stack.Push(Opg1aDecodeBase27(woord));
            }
            return stack;
        }

        public static Queue<string> Opdr2bKorteWoordenQueue(Stack<UInt64> woordstack)
        {
            Queue<string> queue = new Queue<string>();
            while (woordstack.Count > 0)
            {
                UInt64 getal = woordstack.Pop();
                if (getal < 27 * 27 * 27) // maximaal 3 base-27 tekens
                {
                    queue.Enqueue(Opg1bEncodeBase27(getal));
                }
            }
            return queue;
        }
        // ***************
        // * OPGAVE 3a/b *
        // ***************
    public static Dictionary<UInt64, string> Opdr3aMaakDictionary(List<string> woorden)
    {
        Dictionary<UInt64, string> dict = new Dictionary<UInt64, string>();
        foreach (string woord in woorden)
        {
            UInt64 waarde = Opg1aDecodeBase27(woord);
            if (!dict.ContainsKey(waarde))
            {
                dict.Add(waarde, woord);
            }
        }
        return dict;
    }

    public static string Opdr3bZoekWoord(Dictionary<UInt64, string> dict, UInt64 getal)
    {
        if (dict.TryGetValue(getal, out string woord))
        {
            return woord;
        }
        return null; // niks gevonden
    }


            static void Main(string[] args)
{
    Console.WriteLine();
    Console.WriteLine("=== Opdracht 1a : Decode base-27 ===");
    Console.WriteLine($"BAI     => {Opg1aDecodeBase27("BAI")}");        // 1494
    Console.WriteLine($"HBO-ICT => {Opg1aDecodeBase27("HBO-ICT")}");    // 3136040003
    Console.WriteLine($"BINGO   => {Opg1aDecodeBase27("BINGO")}");      // 1250439
    Console.WriteLine();

    Console.WriteLine("=== Opdracht 1b : Encode base-27 ===");
    Console.WriteLine($"1494       => {Opg1bEncodeBase27(1494)}");          // BAI
    Console.WriteLine($"3136040003 => {Opg1bEncodeBase27(3136040003)}");    // HBO-ICT
    Console.WriteLine($"1250439    => {Opg1bEncodeBase27(1250439)}");       // BINGO
    Console.WriteLine();

    Console.WriteLine("=== Opdracht 2 : Stack / Queue - korte woorden ===");
    string[] woordarray = {"CONCEPT", "OK", "BLAUW", "TOEN", "IS",
        "HBOICT", "GEEL", "DIT", "GOED", "NIEUW"};
    List<string> woorden = new List<string>(woordarray);

    Stack<UInt64> stack = Opdr2aWoordStack(woorden);
    Queue<string> queue = Opdr2bKorteWoordenQueue(stack);

    foreach (string kortwoord in queue)
    {
        Console.Write(kortwoord + " ");  // Zou "DIT IS OK" moeten opleveren
    }
    Console.WriteLine();
    Console.WriteLine();

    Console.WriteLine("=== Opdracht 3 : Dictionary ===");
    Dictionary<UInt64, string> dict = Opdr3aMaakDictionary(woorden);

    UInt64 zoekGetal1 = Opg1aDecodeBase27("GEEL");
    UInt64 zoekGetal2 = Opg1aDecodeBase27("TOEN");

    Console.WriteLine($"Zoek {zoekGetal1} => {Opdr3bZoekWoord(dict, zoekGetal1)}"); // GEEL
    Console.WriteLine($"Zoek {zoekGetal2} => {Opdr3bZoekWoord(dict, zoekGetal2)}"); // TOEN
}

        }
    }
