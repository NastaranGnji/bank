using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IUserService
    {
        public List<User> GetAll();
        public User CreateUser(User model);
        public  bool IsExistUserName(string userName ,long Id);
        public void UpdateUser(User user);
        bool RemoveUser(long id);
        public User GetById(long id);
        public User GetUserByUserNameAndPassword(string userName, string pass);
    }
    public class UserService : IUserService
    {
        private IRepository<User> _repository;
        public UserService(IRepository<User> repository)
        {
            _repository = repository;
        }
        //private SimpleBankContext _context;

        //public UserService(SimpleBankContext context)
        //{
        //    _context = context;
        //}
        public User CreateUser(User model)
        {
            if (!IsExistUserName(model.UserName,0))
            {
                model.Password = HashPassword(model.Password);
                _repository.Add(model);
                _repository.SaveChanges();
                return model;
            }
            return null;
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        public List<User> GetAll()
        {

            return _repository.Entities.ToList();
        }

        public virtual bool IsExistUserName(string userName, long id)
        {
            if (id == 0)
                return _repository.Entities.Where(a => a.UserName == userName).Any();

            var user = _repository.Entities.Where(a => a.UserName == userName).FirstOrDefault();
            if (user == null || (user != null && id == user.Id))
                return false;

            return true;
        }

        public User GetUserByUserNameAndPassword(string userName , string pass)

        {
            string hashPassword = HashPassword(pass);
            return _repository.Entities.Where(a => a.UserName == userName && a.Password== hashPassword).FirstOrDefault();
        }
        public User GetById(long id)
        {
            return _repository.Entities.Where(a => a.Id == id ).FirstOrDefault();
        }
        public virtual void UpdateUser(User user)
        {
            if(!IsExistUserName(user.UserName,user.Id)) {
                var tracked = _repository.Entities
    .FirstOrDefault(e => e.Id == user.Id);
                if (tracked != null) { 
                tracked.UserName = user.UserName;
                tracked.ModifiedDate =DateTime.Now;
                tracked.IsDelete = user.IsDelete;
                _repository.Entities.Update(user);
                _repository.SaveChanges();
                }
            }
        }
        public bool RemoveUser(long id)
        {
            var user = GetById( id);
            if (user == null)
            { return false; }
                user.IsDelete = true;
                UpdateUser(user);
                return true;
            
        }
    }
}
