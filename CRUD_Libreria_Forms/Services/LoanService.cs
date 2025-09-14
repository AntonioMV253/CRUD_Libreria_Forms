using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Storage;

namespace CRUD_Libreria_Forms.Services
{
    public class LoansService : ILoansService
    {
        private readonly JsonFileStorage<Loan> _storage;
        private int _nextId;

        public event EventHandler? Changed;
        public BindingList<Loan> Loans { get; }

        public LoansService(string jsonPath)
        {
            _storage = new JsonFileStorage<Loan>(jsonPath);
            var list = _storage.LoadOrEmpty();
            _nextId = (list.Count == 0) ? 1 : list.Max(l => l.ID) + 1;
            Loans = new BindingList<Loan>(list);
        }

        public Loan Add(Loan loan)
        {
            loan.ID = _nextId++;
            Loans.Add(loan);
            PersistAndNotify();
            return loan;
        }

        public void Delete(int id)
        {
            var found = Loans.FirstOrDefault(l => l.ID == id);
            if (found != null)
            {
                Loans.Remove(found);
                PersistAndNotify();
            }
        }

        public Loan? GetById(int id) => Loans.FirstOrDefault(l => l.ID == id);

        public IReadOnlyList<Loan> GetLoansByUser(int userId)
            => Loans.Where(l => l.UserID == userId)
                    .OrderByDescending(l => l.FechaPrestamo)
                    .ToList();

        private void PersistAndNotify()
        {
            _storage.Save(Loans);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
