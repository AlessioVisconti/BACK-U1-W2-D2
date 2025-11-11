using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACK_U1_W2_D2.Models
{
    public class Studi
    {
            public string Qualifica { get; set; }
            public string Istituto { get; set; }
            public string Tipo { get; set; }
            public string Dal { get; set; }
            public string Al { get; set; }
        //public Studi(string qualifica, string istituto, string tipo, int dal, int al)
        //{
        //    Qualifica = qualifica;
        //    Istituto = istituto;
        //    Tipo = tipo;
        //    Dal = dal;
        //    Al = al;
        //}
        public static List<Studi> InserisciStudi()
        {
            var studi = new List<Studi>();
            //pensare a ciclo while per dare possibilità di creare più studi
            while (true)
            {
                var studio = new Studi();
                Console.WriteLine("Inserisici Qualifica");
                studio.Qualifica = Console.ReadLine();
                Console.WriteLine("Inserisci Istituo");
                studio.Istituto = Console.ReadLine();
                Console.WriteLine("Inserisci Tipo");
                studio.Tipo = Console.ReadLine();
                Console.WriteLine("Inserisci data d'inizio");
                studio.Dal = Console.ReadLine();
                Console.WriteLine("Inserisci data di fine");
                studio.Al = Console.ReadLine();
                studi.Add(studio);
                Console.WriteLine("Inserisci 1 per inserire un nuovo titolo di studio, premi qualsiasi altro tasto per continuare");
                string scelta = Console.ReadLine();
                if(scelta == "1")
                {
                    InserisciStudi();
                }
                break;
            }
            return studi;
            
        }
    }
}
