using System;
using System.ComponentModel;

namespace mert_can_stok_takip_sistemi
{
    public sealed class UserAccount
    {
        public string Username { get; }
        public string Password { get; } // Not: Sadece oturum süresince bellekte tutulur; veritabanında özet saklanır.

        public UserAccount(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }

    public sealed class Warehouse
    {
        public int DbId { get; }
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public BindingList<StockItem> Items { get; } = new BindingList<StockItem>();

        public Warehouse(string name)
        {
            Name = name;
        }

        public Warehouse(int dbId, string name)
        {
            DbId = dbId;
            Name = name;
        }

        public Warehouse(int dbId, string name, DateTime createdAt)
        {
            DbId = dbId;
            Name = name;
            CreatedAt = createdAt;
        }

        public override string ToString() => Name;
    }

    public sealed class StockItem
    {
        public int DbId { get; }
        public Guid Id { get; } = Guid.NewGuid();
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public decimal TotalValue => Quantity * UnitPrice;

        public StockItem(string productName, int quantity, decimal unitPrice)
        {
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public StockItem(int dbId, string productName, int quantity, decimal unitPrice)
        {
            DbId = dbId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}

