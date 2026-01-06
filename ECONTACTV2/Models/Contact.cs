using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECONTACTV2.Models
{
    public  class Contact
    {

        public  int  id { get; set; }

        public  string  Nomcomplet { get; set; }

        public DateTime DateNaiss { get; set; }

        public String Email { get; set; }

        public String Telephone { get; set; }


        public String Genre { get; set; }

        public String urlphoto { get; set; }

        public Contact(string nomcomplet, DateTime dateNaiss, string email, string telephone, string genre, string urlphoto)
        {
            this.Nomcomplet = nomcomplet;
            this.DateNaiss = dateNaiss;
            this.Email = email;
            this.Telephone = telephone;
            this.Genre = genre;
            this.urlphoto = urlphoto;
        }

        public Contact()
        { 

        }
    }
}
