namespace LolCLI_V2
{
    public class Program
    {
        static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Beolvas();
            Console.WriteLine($"2. Feladat: Az állományban {hosok.Count} hős található");
            Feladat2();
            Feladat3();
        }
        public static void Beolvas()
        {
            StreamReader sr = new StreamReader("champions2017_V2.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                hosok.Add(new Hos(sr.ReadLine()));
            }
            sr.Close();
        }
        static void Feladat2()
        {
            double maxHp = double.MinValue;
            string maxNev = string.Empty;
            foreach (var h in hosok)
            {
                double hpAt15 = h.HP + h.HPPerlevel * (15 - 1);
                if (hpAt15 > maxHp)
                {
                    maxHp = hpAt15;
                    maxNev = h.Name;
                }
            }
            Console.WriteLine("15-ös szinten a legtöbb HP-val rendelkező hős: " + maxNev + " HP: " + maxHp);
        }
        static void Feladat3()
        {
            bool keszvan = false;
            while (!keszvan)
            {
                Console.WriteLine("3. Feladat: Kérem adja meg egy hős nevét:");
                string nev = Console.ReadLine();
                foreach (var item in hosok)
                {
                    if (item.Name.ToLower() == nev.ToLower())
                    {
                        Console.WriteLine(item.Name + " adaai: HP: " + item.HP + "; Kategoria:" + item.Category);
                        keszvan = true;
                    }
                }
            }
        }
    }
}