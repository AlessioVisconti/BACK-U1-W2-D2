using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACK_U1_W2_D2.Models
{
    public class CV
    {
        //private InformazioniPersonali= _informazioniPersonali;
        //private Studi= _studi;
        //private Impiego= _impiego;
        //private Esperienza= _esperienza;
        //public CV(string informazioniPersonali,string studi, string impiego, string esperienza)
        //{
        //    _informazioniPersonali = informazioniPersonali;

        //}
        private InformazioniPersonali Info { get; set; }
        private List<Esperienza> Esperienze { get; set; }

        private List<Studi> Studio { get; set; }
        public CV()
        {
            Studio = new List<Studi>();
            Esperienze = new List<Esperienza>();
        }

        public static CV CreaCV()
        {
            var cv = new CV {
            Info=InformazioniPersonali.InserisciInfoPersonali(),
            Studio=Studi.InserisciStudi(),
            Esperienze= Esperienza.InserisciEsperienze()
                };
            Console.WriteLine("Curriculum Vitae creato con successo");
            return cv;

        }
        public static void StampaCV(CV cv)
        {
            Console.WriteLine($"""
                --Informazioni Personali--
                {cv.Info.Nome} {cv.Info.Cognome}
                {cv.Info.Telefono}
                {cv.Info.Email}
               
                --Studi--
                """);
            foreach(var s in cv.Studio) {
                Console.WriteLine($"""
                {s.Qualifica}  {s.Istituto} {s.Tipo}
                {s.Dal} {s.Al}
                 
                """);
                Console.WriteLine("--Esperienze Lavorative--");
                foreach(var imp in cv.Esperienze)
                {
                Console.WriteLine($"""
                {imp.Azienda}  
                {imp.TitoloImpiego}
                {imp.Compiti}
                {imp.Descrizione}
                {imp.Dal} {imp.Al}
                """);
                    foreach(var item in imp.Impieghi)
                    {
                        Console.WriteLine($"{item.EsperienzaLavorativa}");
                    }
                }
            }
        }
    }
}
