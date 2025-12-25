using System.Collections.Generic;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}

