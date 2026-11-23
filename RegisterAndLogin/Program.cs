using RegisterAndLogin;

UserDatabase database = new UserDatabase();
database.AddUser(new Admin("Admin", "Admin", 30, "admin", "admin@gmail.com", "Admin#123"));
database.AddUser(new User("Aysel", "Mammadova", 22, "aysel_m", "aysel@gmail.com", "Aysel!22"));
database.AddUser(new User("Rashad", "Aliyev", 28, "rashad28", "rashad@mail.ru", "Rashad@28"));
database.AddUser(new User("Leyla", "Huseynova", 19, "leyla_h", "leyla.h@outlook.com", "Leyla#2005"));
database.AddUser(new User("Kamran", "Quliyev", 35, "kamran_q", "kamran@yahoo.com", "Kamran$35"));
database.AddUser(new User("Nigar", "Hasanova", 41, "nigar41", "nigar@code.edu.az", "Nigar%41ab"));

bool isRunning = true;

while(isRunning)
{
    Console.WriteLine("--Menyu--");
    Console.WriteLine("1. Qeydiyyat");
    Console.WriteLine("2. Giris");
    Console.WriteLine("0. Cixis");

    Console.Write("Seciminiz: ");
    string choice = Console.ReadLine();

    switch(choice)
    {
        case "1":
            Register();
            break;
        case "2":
            Login();
            break;
        case "0": 
            isRunning = false;
            break;
        
        default: Console.WriteLine("Yanlis secim!");
            break;
    }
}



void Register()
{
    Console.WriteLine("--Qeydiyyat--");

    string firstName;
    do
    {
        Console.Write("Ad: ");
        firstName = Console.ReadLine();

        if (!Validation.IsValidName(firstName))
            Console.WriteLine("Ad 2-30 herf olmalidir, reqem ve simvol olmaz.");

    } while (!Validation.IsValidName(firstName));

    string lastName;
    do
    {
        Console.Write("Soyad: ");
        lastName = Console.ReadLine();

        if (!Validation.IsValidName(lastName))
            Console.WriteLine("Soyad 2-30 herf olmalidir, reqem ve simvol olmaz.");

    } while (!Validation.IsValidName(lastName));
    
    int age;
    while (true)
    {
        Console.Write("Yas: ");
        string ageText = Console.ReadLine();

        if (!int.TryParse(ageText, out age))
        {
            Console.WriteLine("Yas yalniz reqemle yazilmalidir.");
            continue;
        }
        if (!Validation.IsValidAge(age))
        {
            Console.WriteLine("Yas 16-100 arasinda olmalidir.");
            continue;
        }
        break;
    }

    string userName;
    while (true)
    {
        Console.Write("Username: ");
        userName = Console.ReadLine();

        if (!Validation.IsValidUserName(userName))
        {
            Console.WriteLine("Username 4-20 simvol olmali, ingilis herfi ile baslamalidir. Yalniz herf, reqem ve '_' ola biler.");
            continue;
        }
        if (database.UserNameExists(userName))
        {
            Console.WriteLine("Bu username artiq movcuddur.");
            continue;
        }
        break;
    }

    string email;
    while (true)
    {
        Console.Write("Email: ");
        email = Console.ReadLine();

        if (!Validation.IsValidEmail(email))
        {
            Console.WriteLine("Email formati duzgun deyil. Numune: ad@gmail.com");
            continue;
        }
        if (database.UserEmailExists(email))
        {
            Console.WriteLine("Bu email artiq qeydiyyatdan kecib.");
            continue;
        }
        break;
    }

    string password;
    do
    {
        Console.Write("Sifre: ");
        password = Console.ReadLine();

        if (!Validation.IsValidPassword(password))
            Console.WriteLine("Sifre en azi 8 simvol olmali, 1 boyuk herf, 1 kicik herf ve 1 simvol olmalidir.");

    } while (!Validation.IsValidPassword(password));

    while (true)
    {
        Console.Write("Sifreni tekrar yazin: ");
        string confirmPassword = Console.ReadLine();

        if (confirmPassword == password)
            break;

        Console.WriteLine("Sifreler uygun gelmir, yeniden yazin.");
    }

    User user = new User(firstName, lastName, age, userName, email, password);
    database.AddUser(user);

    Console.WriteLine($"Qeydiyyat ugurla tamamlandi! Xos geldiniz, {user.FirstName} {user.LastName}.");
}

void Login()
{
    Console.WriteLine("--Giris--");

    User user;
    while (true)
    {
        Console.Write("Username ve ya email (menyuya qayitmaq ucun 0): ");
        string login = Console.ReadLine();

        if (login == "0")
            return;

        if (string.IsNullOrWhiteSpace(login))
        {
            Console.WriteLine("Username ve ya email bos ola bilmez.");
            continue;
        }

        user = database.FindUser(login);

        if (user == null)
        {
            Console.WriteLine("Bele istifadeci tapilmadi, yeniden yazin.");
            continue;
        }
        break;
    }

    if (user.IsBlocked)
    {
        Console.WriteLine("Hesabiniz 3 sehv cehde gore bloklanib.");
        return;
    }

    while (true)
    {
        Console.Write("Sifre: ");
        string password = Console.ReadLine();

        if (user.CheckPassword(password))
            break;

        if (user.IsBlocked)
        {
            Console.WriteLine("Sifre yanlisdir. Hesabiniz bloklandi!");
            return;
        }

        Console.WriteLine($"Sifre yanlisdir. Qalan cehd: {user.RemainingAttempts}");
    }

    Console.WriteLine($"Giris ugurludur! Xos geldiniz, {user.FirstName} ({user.GetRole()})");
    UserMenu(user);
}

void UserMenu(User user)
{
    while (true)
    {
        Console.WriteLine("--Hesabim--");
        Console.WriteLine("1. Profilim");
        if (user is Admin)
        {
            Console.WriteLine("2. Butun istifadeciler");
            Console.WriteLine("3. Bloku ac");
        }
        Console.WriteLine("0. Hesabdan cix");

        Console.Write("Seciminiz: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine(user.GetInfo());
        }
        else if (choice == "2" && user is Admin)
        {
            for (int i = 0; i < database.Count; i++)
            {
                User u = database.GetUser(i);
                string status = "aktiv";
                if (u.IsBlocked)
                    status = "BLOKLU";

                Console.WriteLine($"{i + 1}. {u.UserName} - {u.FirstName} {u.LastName} ({u.GetRole()}) - {status}");
            }
        }
        else if (choice == "3" && user is Admin)
        {
            UnblockUser();
        }
        else if (choice == "0")
        {
            Console.WriteLine("Hesabdan cixdiniz.");
            return;
        }
        else
        {
            Console.WriteLine("Yanlis secim!");
        }
    }
}

void UnblockUser()
{
    Console.Write("Bloku acilacaq username ve ya email: ");
    string login = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(login))
    {
        Console.WriteLine("Username ve ya email bos ola bilmez.");
        return;
    }

    User blockedUser = database.FindUser(login);

    if (blockedUser == null)
    {
        Console.WriteLine("Bele istifadeci tapilmadi.");
        return;
    }

    if (!blockedUser.IsBlocked)
    {
        Console.WriteLine($"{blockedUser.UserName} bloklu deyil.");
        return;
    }

    blockedUser.Unblock();
    Console.WriteLine($"{blockedUser.UserName} hesabinin bloku acildi.");
}