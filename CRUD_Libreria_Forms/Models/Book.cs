using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Models
{
        public class Book
        {
            public int ID { get; set; }
            public string Titulo { get; set; } = "";
            public string Autor { get; set; } = "";
            public int Anio { get; set; }
            public int VecesPrestado { get; set; }
    }
}