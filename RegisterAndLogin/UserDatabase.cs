namespace RegisterAndLogin
{
    internal class UserDatabase
    {
        private User[] _users = new User[0];

        public void AddUser(User user)
        {
            Array.Resize(ref _users, _users.Length + 1);
            _users[_users.Length - 1] = user;
        }

        public bool UserNameExists(string username)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i].UserName.ToLower() == username.ToLower())
                    return true;
            }

            return false;
        }

        public bool UserEmailExists(string email)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i].Email.ToLower() == email.ToLower())
                    return true;
            }

            return false;
        }

        public User FindUser(string login)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i].UserName.ToLower() == login.ToLower() || _users[i].Email.ToLower() == login.ToLower())
                    return _users[i];
            }

            return null;
        }

        public int Count => _users.Length; 

        public User GetUser(int index) => _users[index];
    }
}
