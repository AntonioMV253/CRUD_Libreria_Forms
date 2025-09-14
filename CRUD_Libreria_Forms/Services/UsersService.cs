using System;
using System.ComponentModel;
using System.Linq;
using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Storage;

namespace CRUD_Libreria_Forms.Services
{
    public class UsersService : IUsersService
    {
        private readonly JsonFileStorage<User> _storage;
        private int _nextId;

        public event EventHandler? Changed;
        public BindingList<User> Users { get; }

        public UsersService(string jsonPath)
        {
            _storage = new JsonFileStorage<User>(jsonPath);
            var list = _storage.LoadOrEmpty();
            _nextId = (list.Count == 0) ? 1 : list.Max(u => u.ID) + 1;
            Users = new BindingList<User>(list);
        }

        public User Add(User user)
        {
            user.ID = _nextId++;
            Users.Add(user);
            PersistAndNotify();
            return user;
        }

        public void Update(User user)
        {
            var existing = Users.FirstOrDefault(u => u.ID == user.ID);
            if (existing != null)
            {
                existing.Nombre = user.Nombre;
                existing.Correo = user.Correo;
                var idx = Users.IndexOf(existing);
                if (idx >= 0) Users.ResetItem(idx);
                PersistAndNotify();
            }
        }

        public void Delete(int id)
        {
            var found = Users.FirstOrDefault(u => u.ID == id);
            if (found != null)
            {
                Users.Remove(found);
                PersistAndNotify();
            }
        }

        private void PersistAndNotify()
        {
            _storage.Save(Users);
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
