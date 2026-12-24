
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Hospitalll
{
    class User
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    class Doctor
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Experience { get; set; }

        public Doctor(string name, string surname, int experience)
        {
            Name = name;
            Surname = surname;
            Experience = experience;
        }

        public override string ToString()
        {
            return $"{Name} {Surname} - {Experience} il tecrube";
        }
    }

    class Department
    {
        public string Name { get; set; }
        public List<Doctor> Doctors { get; set; }

        public Department(string name, List<Doctor> doctors)
        {
            Name = name;
            Doctors = doctors;
        }
    }

    internal class Program
    {
        static List<string> times = new List<string>()
        {
            "09:00-11:00",
            "12:00-14:00",
            "15:00-17:00"
        };

        static void Main(string[] args)
        {
            List<Department> departments = new List<Department>()
            {
                new Department("Pediatriya", new List<Doctor>()
                {
                    new Doctor("Aysel", "Memmedova", 8),
                    new Doctor("Nigar", "Eliyeva", 5),
                    new Doctor("Rauf", "Hesenov", 12)
                }),

                new Department("Travmatologiya", new List<Doctor>()
                {
                    new Doctor("Hesen", "Aliyev", 15),
                    new Doctor("Elvin", "Quliyev", 7)
                }),

                new Department("Stomatologiya", new List<Doctor>()
                {
                    new Doctor("Leyla", "Mammadova", 10),
                    new Doctor("Murad", "Eliyev", 6),
                    new Doctor("Sevinc", "Hesenova", 9),
                    new Doctor("Orxan", "Memmedov", 4)
                })
            };

            List<string> reservations = new List<string>();

            if (File.Exists("reservations.txt"))
            {
                using (FileStream fs = new FileStream("reservations.txt", FileMode.Open, FileAccess.Read))
                {
                    using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
                    {
                        string line;

                        while ((line = reader.ReadLine()) != null)
                        {
                            reservations.Add(line);
                        }
                    }
                }
            }

            while (true)
            {
                try
                {
                    User user = new User();

                    Console.WriteLine("Adinizi daxil edin:");
                    user.Name = Console.ReadLine();

                    Console.WriteLine("Soyadinizi daxil edin:");
                    user.Surname = Console.ReadLine();

                    Console.WriteLine("Email daxil edin:");
                    user.Email = Console.ReadLine();

                    Console.WriteLine("Telefon daxil edin:");
                    user.Phone = Console.ReadLine();

                    Console.WriteLine("Sobeler:");

                    for (int i = 0; i < departments.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {departments[i].Name}");
                    }

                    Console.WriteLine("Sobe secin:");
                    int departmentIndex = int.Parse(Console.ReadLine()) - 1;

                    if (departmentIndex < 0 || departmentIndex >= departments.Count)
                        throw new Exception("Yanlis sobe secimi!");

                    Department department = departments[departmentIndex];

                    Console.WriteLine("Hekimler:");

                    for (int i = 0; i < department.Doctors.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {department.Doctors[i]}");
                    }

                    Console.WriteLine("Hekim secin:");
                    int doctorIndex = int.Parse(Console.ReadLine()) - 1;

                    if (doctorIndex < 0 || doctorIndex >= department.Doctors.Count)
                        throw new Exception("Yanlis hekim secimi!");

                    Doctor doctor = department.Doctors[doctorIndex];

                    Console.WriteLine("Tarixi daxil edin (gun.ay.il):");
                    DateTime date = DateTime.Parse(Console.ReadLine());

                    if (date.Date < DateTime.Today)
                        throw new Exception("Kecmis tarix secmek olmaz!");

                    string selectedTime = ChooseTime(doctor, date, reservations);

                    string key = date.ToString("dd.MM.yyyy") + "|" +
                                 doctor.Name + " " + doctor.Surname + "|" +
                                 selectedTime;

                    string record = key + "|" + user.Name + " " + user.Surname +
                                    "|" + user.Email + "|" + user.Phone;

                    using (FileStream fs = new FileStream("reservations.txt", FileMode.Append, FileAccess.Write))
                    {
                        using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
                        {
                            writer.WriteLine(record);
                        }
                    }

                    reservations.Add(record);

                    Console.WriteLine($"Tesekkurler {user.Name} {user.Surname}!");
                    Console.WriteLine($"Siz {date:dd.MM.yyyy} tarixinde saat {selectedTime} ucun {doctor.Name} {doctor.Surname} hekimine yazildiniz.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xeta: " + ex.Message);
                }

                Console.WriteLine("Yeni rezervasiya etmek ucun davam edin.");
            }
        }

        static string ChooseTime(Doctor doctor, DateTime date, List<string> reservations)
        {
            Console.WriteLine("Qebul saatlari:");

            for (int i = 0; i < times.Count; i++)
            {
                string key = date.ToString("dd.MM.yyyy") + "|" +
                             doctor.Name + " " + doctor.Surname + "|" +
                             times[i];

                bool reserved = false;

                foreach (string reservation in reservations)
                {
                    if (reservation.Contains(key))
                    {
                        reserved = true;
                        break;
                    }
                }

                if (reserved)
                    Console.WriteLine($"{i + 1}. {times[i]} - Rezerv olunub");
                else
                    Console.WriteLine($"{i + 1}. {times[i]} - Rezerv olunmayib");
            }

            Console.WriteLine("Saat secin:");
            int choice = int.Parse(Console.ReadLine()) - 1;

            if (choice < 0 || choice >= times.Count)
                throw new Exception("Yanlis saat secimi!");

            string selectedTime = times[choice];

            string selectedKey = date.ToString("dd.MM.yyyy") + "|" +
                                 doctor.Name + " " + doctor.Surname + "|" +
                                 selectedTime;

            foreach (string reservation in reservations)
            {
                if (reservation.Contains(selectedKey))
                {
                    Console.WriteLine("Bu vaxt artiq rezerv olunub. Zehmet olmasa basqa vaxt secin.");
                    return ChooseTime(doctor, date, reservations);
                }
            }

            return selectedTime;
        }
    }
}
