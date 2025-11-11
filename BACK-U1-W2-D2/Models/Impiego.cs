using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACK_U1_W2_D2.Models
{
    public class Impiego
    {
        //public Esperienza EsperienzaLavorativa { get; set; }
        public string EsperienzaLavorativa { get; set; }
        //public Impiego(string esperienzaLavorativa)
        //{
        //    EsperienzaLavorativa = esperienzaLavorativa;
        //}
        public static List<Impiego> InserisciImpieghi()
        {
            var impieghi = new List<Impiego>();
            //while (true)
            //{
                var oggettoCorrente = new Impiego();
                Console.WriteLine("Descrizione dell'esperienza lavorativa svolta");
                oggettoCorrente.EsperienzaLavorativa = Console.ReadLine();
                //Console.WriteLine("Se desideri inserire un nuovo impiego premi 1 altrimenti premere un tasto a caso");
                //string scelta = Console.ReadLine();
                //if(scelta == "1")
                //{
                //    Esperienza.InserisciEsperienze();
                //}
                //break;
            
            return impieghi;
        }
    }
}
