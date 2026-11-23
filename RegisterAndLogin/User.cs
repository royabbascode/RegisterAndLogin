namespace RegisterAndLogin
{
    public class User : Person
    {
        private string _userName;
        private string _email;
        private string _password;

        public string UserName
        {
            get => _userName;
            set
            {
                if (Validation.IsValidUserName(value))
                    _userName = value;
                else
                    Console.WriteLine("Username duzgun daxil edin.");
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (Validation.IsValidEmail(value))
                    _email = value;
                else
                    Console.WriteLine("Email duzgun daxil edin.");
            }
        }

        public string Password
        {
            set
            {
                if (Validation.IsValidPassword(value))
                    _password = value;
                else
                    Console.WriteLine("Password duzgun daxil edin.");
            }
        }

        public User(string firstName, string lastName, int age, string userName, string email, string password) : 
            base(firstName, lastName, age) 
        {
            UserName = userName;
            Email = email;
            Password = password;
        }

        private int _wrongAttempts;

        public bool IsBlocked => _wrongAttempts >= 3;

        public int RemainingAttempts => 3 - _wrongAttempts;

        public bool CheckPassword(string password)
        {
            if (IsBlocked)
                return false;

            if (password == _password)
            {
                _wrongAttempts = 0;
                return true;
            }

            _wrongAttempts++;
            return false;
        }

        public void Unblock()
        {
            _wrongAttempts = 0;
        }

        public override string GetInfo()
        {
            return $"Ad: {FirstName}\nSoyad: {LastName}\nYas: {Age}\nUserName: {UserName}\nEmail: {Email}\nRol: {GetRole()}";
        }

        public override string GetRole()
        {
            return "Istifadeci";
        }
    }
}
