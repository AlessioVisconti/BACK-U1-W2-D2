using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACK_U1_W2_D2.Models
{
    public class InformazioniPersonali
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        //public InformazioniPersonali(string nome, string cognome, string telefono, string email) 
        //{
        //    Nome = nome;
        //    Cognome = cognome;
        //    Telefono = telefono;
        //    Email = email;
        //}
        public static InformazioniPersonali InserisciInfoPersonali()
        {
            var info = new InformazioniPersonali();
            Console.WriteLine("Inserisci nome");
            info.Nome = Console.ReadLine();
            Console.WriteLine("Inserisci cognome");
            info.Cognome = Console.ReadLine();
            Console.WriteLine("Inserisci telefono");
            info.Telefono = Console.ReadLine();
            Console.WriteLine("Inserisci email");
            info.Email = Console.ReadLine();
            return info;
        }

    }
}
