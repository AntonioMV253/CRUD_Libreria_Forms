using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Models
{
    public class User
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = "";
        public string Correo { get; set; } = "";
    }
}
