using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iskolaa
{
    public class Tanulok
    {
        public string ev { get; private set; }
        public string osztaly { get; private set; }
        public string nev { get; private set; }

        public Tanulok(string sor)
        {
            this.ev = sor.Split(';')[0];
            this.osztaly = sor.Split(';')[1];
            this.nev = sor.Split(';')[2];
        }

        //Bodnar Szilvia →6cbodszi

        public string azonosito()
        {
            char ev_azon = this.ev[ev.Length-1];
            string osztaly_azon = this.osztaly;
            string[] nevek = this.nev.Split(' ');
            string vezetekNev = nevek[0].Substring(0,3);
            string keresztNev = nevek[1].Substring(0,3);

            return (ev_azon + osztaly_azon + vezetekNev + keresztNev).ToLower();
        }

        public override string ToString()
        {
            return $"{this.ev};{this.osztaly};{this.nev}";
        }
    }

}
