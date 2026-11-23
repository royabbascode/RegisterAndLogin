namespace RegisterAndLogin
{
    public abstract class Person
    {
        private string _firstName;
        private string _lastName;
        private int _age;
        public string FirstName
        {
            get => _firstName; 
            set
            {
                if (Validation.IsValidName(value))
                    _firstName = value;
                else
                    Console.WriteLine("Adi duzgun daxil edin.");
            }
        }
        public string LastName
        {
            get => _lastName;
            set
            {
                if (Validation.IsValidName(value))
                    _lastName = value;
                else
                    Console.WriteLine("Soyadi duzgun daxil edin.");
            }
        }
        public int Age
        {
            get => _age;
            set
            {
                if (Validation.IsValidAge(value))
                    _age = value;
                else
                    Console.WriteLine("Yasi duzgun daxil edin.");
            }
        }

        protected Person(string firstName, string lastName, int age)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        public abstract string GetInfo();

        public virtual string GetRole()
        {
            return "Sexs";
        }
    }
}
