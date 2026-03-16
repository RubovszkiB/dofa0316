using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V2
{
    public class Hos
    {
        public string Name { get; private set; }
        public string Title { get; private set; }
        public string Category { get; private set; }
        public string Blurb { get; private set; }
        public double HP { get; private set; }
        public double HPPerlevel { get; private set; }

        public Hos(string sor)
        {
            string[] str = sor.Split(';');
            Name = str[0];
            Title = str[1];
            Category = str[2];
            Blurb = str[3];
            HP = double.Parse(str[4]);
            HPPerlevel = double.Parse(str[5]);
          
        }
       public double HPertek(int level)
        {
            if (18 >= level && level >= 1)
            {
                return HP += HPPerlevel * (level - 1);
            }
            else return -1;
        }
    }
    
}
