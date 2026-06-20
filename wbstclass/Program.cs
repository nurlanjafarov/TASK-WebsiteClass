using System;
namespace wbstclass
{
    class Website
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Description { get; set; }
        public string IP { get; set; }

        public Website(string name, string path, string description, string ip)
        {
            Name = name;
            Path = path;
            Description = description;
            IP = ip;
        }


        public void Display()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Path: {Path}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"IP: {IP}");
        }
    }
    class Magazine
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public string Info { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Magazine(string name, int year, string info, string phone, string email)
        {
            Name = name;
            Year = year;
            Info = info;
            Phone = phone;
            Email = email;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Info: {Info}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Email: {Email}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Website w1 = new Website("turboaz", "https://turbo.az/", "Car sale website", "064.038.22.06");

            Console.WriteLine("Task 1 - Website class");
            w1.Display();
            w1.Name = "TurboAz guncellendi";
            Console.WriteLine("Updated Name:");
            Console.WriteLine(w1.Name);
            Console.WriteLine("******************************");
            Magazine m1 = new Magazine("PATRULAZ", 2021, "Operativ Xeber Sayti", "+994997782212(Zeng edin:)", "@insta:patrulaz");
            Console.WriteLine("Task 2 - Magazine class");
            m1.Display();
            m1.Email = "@insta:patrulaz";
            Console.WriteLine("Updated Email:");
            Console.WriteLine(m1.Email);
            Console.WriteLine("***************************");
            Console.WriteLine("Proqram bitdi.");
        }
    }
}