using System;
using System.Collections.Generic;
using System.ComponentModel;
using CRUD_Libreria_Forms.Models;

namespace CRUD_Libreria_Forms.Services
{
    public interface ILoansService
    {
        BindingList<Loan> Loans { get; }

        Loan Add(Loan loan);
        void Delete(int id);
        Loan? GetById(int id);
        IReadOnlyList<Loan> GetLoansByUser(int userId);

        event EventHandler? Changed;
    }
}
