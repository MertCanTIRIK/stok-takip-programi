using System;
using System.ComponentModel;

namespace mert_can_stok_takip_sistemi
{
    internal sealed class AppState
    {
        public static AppState Instance { get; } = new AppState();

        public AuthService Auth { get; }
        public BindingList<Warehouse> Warehouses { get; }

        private AppState()
        {
            Auth = new AuthService();
            Warehouses = new BindingList<Warehouse>();
            ReloadWarehouses();
        }

        public void ReloadWarehouses()
        {
            Warehouses.Clear();
            Database.EnsureConnection();
            var loaded = Database.LoadWarehouses();
            foreach (var w in loaded)
            {
                foreach (var item in Database.LoadStockItems(w.DbId))
                {
                    w.Items.Add(item);
                }
                Warehouses.Add(w);
            }
        }
    }

    internal sealed class AuthService
    {
        public UserAccount CurrentUser { get; private set; }

        public bool TryRegister(string username, string password, out string error)
        {
            error = null;
            username = (username ?? "").Trim();
            password = password ?? "";

            if (username.Length < 3)
            {
                error = "Kullanıcı adı en az 3 karakter olmalı.";
                return false;
            }
            if (password.Length < 4)
            {
                error = "Şifre en az 4 karakter olmalı.";
                return false;
            }
            if (Database.UsernameExists(username))
            {
                error = "Bu kullanıcı adı zaten kayıtlı.";
                return false;
            }

            Database.CreateUser(username, password);
            return true;
        }

        public bool TryLogin(string username, string password, out string error)
        {
            error = null;
            username = (username ?? "").Trim();
            password = password ?? "";

            if (!Database.ValidateUser(username, password))
            {
                error = "Kullanıcı adı veya şifre hatalı.";
                return false;
            }

            CurrentUser = new UserAccount(username, password);
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}

