using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using SimpleBank.DataLayer.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace SimpleBank.Service.Services.Interface
{
    public interface IUserService
    {
        #region Daya Service

        public bool RegisterUser(User model);
        public string HashPassword(string password);
        public string GenerateCardNumber();
        #endregion


        #region My Service
        public List<User> GetAll();
        public User CreateUser(User model);
        public  bool IsExistUserName(string userName ,long Id);
        public void UpdateUser(User user);
        bool RemoveUser(long id);
        public User GetById(long id);
        public User GetUserByUserNameAndPassword(string userName, string pass);
        #endregion
    }
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Account> _accountRepository;

        public UserService(IRepository<User> userRepository,
                           IRepository<Account> accountRepository)
        {
            _userRepository = userRepository;
            _accountRepository = accountRepository;
        }
        //private SimpleBankContext _context;

        //public UserService(SimpleBankContext context)
        //{
        //    _context = context;
        //}


        #region Daya Service



        public bool RegisterUser(User model)
        {
            try { 
            var exists = _userRepository.Any(u => u.UserName.ToLower() == model.UserName.ToLower() && !u.IsDelete);

            if (exists)
                return false;

            var user = new User
            {
                UserName = model.UserName,
                Password = HashPassword(model.Password),
                CreatedAt = DateTime.Now,
                ModifiedDate = DateTime.Now,
                IsDelete = false
            };

            var account = new Account
            {
                Owner = user,
                CardNumber = GenerateCardNumber(),
                Balance = 0,
                Currency = "IRR",
                CreatedAt = DateTime.Now,
                ModifiedDate = DateTime.Now,
                IsDelete = false
            };

            _userRepository.Add(user);
            _accountRepository.Add(account);

            _userRepository.SaveChanges();

            return true;
        }
            catch(Exception ex)
            {
                return false;
            }
            }





        public string GenerateCardNumber()
        {
            string cardNumber;

            do
            {
                var guidBytes = Guid.NewGuid().ToByteArray();
                var bigInt = System.Numerics.BigInteger.Abs(
                             new System.Numerics.BigInteger(guidBytes));

                var number = bigInt % 1_000_000_000_000; 
                cardNumber = number.ToString("D12");

            } while (_accountRepository.Entities
                       .Any(a => a.CardNumber == cardNumber));

            return cardNumber;
        }

        //private string GenerateCardNumber()
        //{
        //    return Guid.NewGuid()
        //        .ToString("N")
        //        .Substring(0, 12)
        //        .ToUpper();
        //}

        #endregion
        #region My Service
        public User CreateUser(User model)
        {
            if (!IsExistUserName(model.UserName,0))
            {
                model.Password = HashPassword(model.Password);
                _userRepository.Add(model);
                _userRepository.SaveChanges();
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

            return _userRepository.Entities.ToList();
        }

        public virtual bool IsExistUserName(string userName, long id)
        {
            if (id == 0)
                return _userRepository.Entities.Where(a => a.UserName == userName).Any();

            var user = _userRepository.Entities.Where(a => a.UserName == userName).FirstOrDefault();
            if (user == null || (user != null && id == user.Id))
                return false;

            return true;
        }

        public User GetUserByUserNameAndPassword(string userName , string pass)

        {
            string hashPassword = HashPassword(pass);
            return _userRepository.Entities.Where(a => a.UserName == userName && a.Password== hashPassword).FirstOrDefault();
        }
        public User GetById(long id)
        {
            return _userRepository.Entities.Where(a => a.Id == id ).FirstOrDefault();
        }
        public virtual void UpdateUser(User user)
        {
            if(!IsExistUserName(user.UserName,user.Id)) {
                var tracked = _userRepository.Entities
    .FirstOrDefault(e => e.Id == user.Id);
                if (tracked != null) { 
                tracked.UserName = user.UserName;
                tracked.ModifiedDate =DateTime.Now;
                tracked.IsDelete = user.IsDelete;
                _userRepository.Entities.Update(user);
                _userRepository.SaveChanges();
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
        #endregion
    }
}
