using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CambridgeCode.Models
{
    internal class Polaznik
    {
        private string ime;
        private string prezime;
        private string razred;

        public Polaznik(string ime, string prezime, string razred)
        {
            this.Ime = ime;
            this.Prezime = prezime;
            this.Razred = razred;
        }

        public Polaznik() : this("", "", "")
        {
        }

        public string Ime
        {
            get => ime;
            set => ime = value;
        }

        public string Prezime
        {
            get => prezime;
            set => prezime = value;
        }

        public string Razred
        {
            get => razred;
            set => razred = value;
        }
    }
}
