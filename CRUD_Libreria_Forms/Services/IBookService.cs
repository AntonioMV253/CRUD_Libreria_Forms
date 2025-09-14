using CRUD_Libreria_Forms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Services
{
    public interface IBooksService
    {
        BindingList<Book> Books { get; }  

        Book Add(Book book);
        void Update(Book book);
        void Delete(int id);
        IReadOnlyList<(string Nombre, int Valor)> GetTopBorrowed(int take = 5);
        IReadOnlyList<(string Nombre, int Valor)> GetMostActiveUsers(int take = 5);

        event EventHandler? Changed;
    }
}
