using System;

namespace WishGoalApp.Models
{
    public class User
    {
        
        private string _name;
        private string _email;
        private string _password;

        
        public Guid Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                _name = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email не може бути порожнім");
                _email = value;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пароль не може бути порожнім");
                _password = value;
            }
        }

        public DateTime CreatedAt { get; private set; }

        
        public User(string name, string email, string password)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Password = password;
            CreatedAt = DateTime.Now;
        }

       
        public bool CheckPassword(string inputPassword)
        {
            return Password == inputPassword;
        }

        
        public override string ToString()
        {
            return $"[{CreatedAt:dd.MM.yyyy}] {Name} ({Email}) - ID: {Id}";
        }
    }
}