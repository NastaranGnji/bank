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
       
    
        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

    }
}
