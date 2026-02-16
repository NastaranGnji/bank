using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer.Context;
using SimpleBank.DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IEntryService
    {
        public List<Entry> GetAll();
        public void Add(Entry entry);
    }
    public class EntryService : IEntryService
    {
        private SimpleBankContext _context;

        public EntryService(SimpleBankContext context)
        {
            _context = context;
        }


        public List<Entry> GetAll() => _context.Entries.Include(e => e.Account).ToList();

        public void Add(Entry entry)
        {
            entry.CreatedAt = DateTime.UtcNow;
            _context.Entries.Add(entry);
            _context.SaveChanges();
        }
    }


    }
