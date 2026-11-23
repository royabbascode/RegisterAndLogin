namespace RegisterAndLogin
{
    public class Admin : User
    {
        public Admin(string firstName, string lastName, int age, string userName, string email, string password) :
            base(firstName, lastName, age, userName, email, password)
        {
            
        }

        public override string GetRole()
        {
            return "Admin";
        }
    }
}
