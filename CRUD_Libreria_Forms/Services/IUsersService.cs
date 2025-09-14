using System;
using System.ComponentModel;
using CRUD_Libreria_Forms.Models;

namespace CRUD_Libreria_Forms.Services
{
    public interface IUsersService
    {
        BindingList<User> Users { get; }

        User Add(User user);
        void Update(User user);
        void Delete(int id);

        event EventHandler? Changed;
    }
}
