namespace RegisterAndLogin
{
    public class Validation
    {
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) 
                return false;
            if (name.Length < 2 || name.Length > 30)
                return false;
            for (int i = 0; i < name.Length; i++)
            {
                if (!char.IsLetter(name[i]))
                    return false;
            }

            return true;
        }

        public static bool IsValidAge(int age)
        {
            if (age < 16 || age > 100)
                return false;
            return true;
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpper = false;
            bool hasLower = false;
            bool hasSymbol = false;

            for (int i = 0; i < password.Length; i++)
            {
                if (char.IsUpper(password[i]))
                    hasUpper = true;
                if (char.IsLower(password[i]))
                    hasLower = true;
                if (!char.IsLetterOrDigit(password[i]) && password[i] != ' ')
                    hasSymbol = true;
            }

            if (hasUpper && hasLower && hasSymbol)
                return true;

            return false;
        }

        public static bool IsValidUserName(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName) || userName.Length < 4 || userName.Length > 20)
                return false;
            if (!IsEnglishLetter(userName[0]))
                return false;
            for (int i = 0; i < userName.Length; i++)
            {
                if (!IsEnglishLetter(userName[i]) && !char.IsDigit(userName[i]) && userName[i] != '_')
                    return false;
            }

            return true;

        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Contains(' ')) 
                return false;

            int at = email.IndexOf('@');

            if (at <= 0 || at != email.LastIndexOf('@'))
                return false;

            string domain = email.Substring(at + 1);

            if (string.IsNullOrWhiteSpace(domain))
                return false;

            int dot = domain.LastIndexOf('.');

            if (dot <= 0 || dot == domain.Length - 1)
                return false;

            return true;
        }

        private static bool IsEnglishLetter(char c)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' &&  c <= 'Z'))
                return true;

            return false;
        }
    }
}
