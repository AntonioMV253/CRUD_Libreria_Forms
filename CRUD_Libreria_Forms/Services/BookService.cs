using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Libreria_Forms.Services
{
    public class BooksService : IBooksService
    {
        private readonly JsonFileStorage<Book> _storage;
        private int _nextId;
        public event EventHandler? Changed;

        public BindingList<Book> Books { get; }

        public BooksService(string jsonPath)
        {
            _storage = new JsonFileStorage<Book>(jsonPath);
            var list = _storage.LoadOrEmpty();

            _nextId = (list.Count == 0) ? 1 : list.Max(b => b.ID) + 1;

            Books = new BindingList<Book>(list);
        }

        public Book Add(Book book)
        {
            book.ID = _nextId++;
            Books.Add(book);
            PersistAndNotify();
            return book;
        }

        public void Update(Book book)
        {
            var idx = Books.ToList().FindIndex(b => b.ID == book.ID);
            if (idx >= 0) Books[idx] = book;
            PersistAndNotify();
        }

        public void Delete(int id)
        {
            var found = Books.FirstOrDefault(b => b.ID == id);
            if (found != null) Books.Remove(found);
            PersistAndNotify();
        }

        private void PersistAndNotify()
        {
            _storage.Save(Books);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public IReadOnlyList<(string Nombre, int Valor)> GetTopBorrowed(int take = 5)
            => Books.OrderByDescending(b => b.VecesPrestado)
                    .Take(take)
                    .Select(b => (b.Titulo, b.VecesPrestado))
                    .ToList();

        public IReadOnlyList<(string Nombre, int Valor)> GetMostActiveUsers(int take = 5)
            => new List<(string, int)> {
                ("Juan Perez", 6), ("María Gomez", 4), ("Ana Torres", 2)
            };
    }
}
