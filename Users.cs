using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem
{
    internal abstract class Users
    {
        private int userID;
        private string username;
        private string password;
        private string role;

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string Username
        {
            get { return username; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Username cannot be empty!");
                username = value;
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Password cannot be empty!");
                if (value.Length < 6)
                    throw new Exception("Password must be at least 6 characters!");
                password = value;
            }
        }

        public string Role
        {
            get { return role; }
            set
            {
                if (value != "Admin" && value != "Donor")
                    throw new Exception("Role must be 'Admin' or 'Donor'!");
                role = value;
            }
        }
        public abstract void ShowDashboard();
    }
}