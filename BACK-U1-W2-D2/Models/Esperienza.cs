using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACK_U1_W2_D2.Models
{
    public class Esperienza
    {
         public string Azienda { get; set; }
         public string TitoloImpiego { get; set; }
         public string Dal { get; set; }
         public string Al { get; set; }
         public string Descrizione { get; set; }
         public string Compiti { get; set; }
        public List<Impiego> Impieghi { get; set; }
        public Esperienza()
        {
            Impieghi = new List<Impiego>();
        }
        public static List<Esperienza> InserisciEsperienze()
        {
            var esperienze = new List<Esperienza>();
            
                var esperienzaCorrente = new Esperienza();
                Console.WriteLine("Inserisci azienda");
                esperienzaCorrente.Azienda = Console.ReadLine();
                Console.WriteLine("Inserisci il titolo dell'impiego");
                esperienzaCorrente.TitoloImpiego = Console.ReadLine();
                Console.WriteLine("Inserisci data d'inizio");
                esperienzaCorrente.Dal = Console.ReadLine();
                Console.WriteLine("Inserisci data di fine");
                esperienzaCorrente.Al= Console.ReadLine();
                Console.WriteLine("Inserisci una piccola descrizione");
                esperienzaCorrente.Descrizione = Console.ReadLine();
                Console.WriteLine("Inserisci brevemente i tuoi compiti");
                esperienzaCorrente.Compiti = Console.ReadLine();
                esperienzaCorrente.Impieghi = Impiego.InserisciImpieghi();
            //break;
            esperienze.Add(esperienzaCorrente);
            return esperienze;

        }


    }
}
