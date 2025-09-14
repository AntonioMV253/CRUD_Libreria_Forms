using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Models
{
    public class LoanView
    {
        public int ID { get; set; }
        public string Libro { get; set; } = "";
        public DateTime FechaPrestamo { get; set; }
    }
}
