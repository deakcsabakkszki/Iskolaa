using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iskolaa
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var nevek = File.ReadAllLines("nevek.txt");

            List<Tanulok> lista = new List<Tanulok>();

            foreach(var item in nevek)
            {
                lista.Add(new Tanulok(item));
            }
            foreach (var tanulo in lista)
            {
                Console.WriteLine($"Kezdés éve: {tanulo.ev} Osztály: {tanulo.osztaly} Név: {tanulo.nev}");
            }
            Console.WriteLine($"Az iskolába {lista.Count} tanuló jár");

            Console.WriteLine(lista[0].azonosito());
            Console.WriteLine(lista[lista.Count-1].azonosito());

            string nevEsAzonosito = "";
            foreach (Tanulok item in lista)
            {
                nevEsAzonosito += $"{item.nev}: {item.azonosito()}\n";

            }
            File.WriteAllText("azonositok.txt", nevEsAzonosito);
        }
    }
}
