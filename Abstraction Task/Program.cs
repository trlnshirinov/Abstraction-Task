

namespace Abstraction_Task
{
    public class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("FullName daxil edin");
            string fullName = Console.ReadLine();

            Console.Write("Email daxil edin: ");
            string email = Console.ReadLine();

            string password;
            while (true)
            {
                Console.Write("Parol daxil edin: ");
                password = Console.ReadLine();

                User temp = new User(fullName, email, password);

                if (temp.Password != null)
                {
                    break;
                }

                Console.WriteLine("Password qaydalara uygun olmalidir. Qaydalar:");
                Console.WriteLine("Min 8 simvol olmalidir");
                Console.WriteLine("En azi 1 boyuk herf olmalidir");
                Console.WriteLine("En azi 1 kicik herf olmalidir");
                Console.WriteLine("En azi 1 reqem olmalidir\n");
            }
            

            User user = new User(fullName, email, password);
            Console.Clear();

            if (user.Password !=  null)
            {
                Console.WriteLine();
                user.ShowInfo();
            }
            else
            {
                Console.WriteLine("Istifadeci yaradila bilmedi cunku parolu duzgun formatda yazmirsan.");
            }

            Console.Clear();
            Console.WriteLine("1. Show info");
            Console.WriteLine("2. Create new group");
            Console.Write("Seciminzi daxil edin: ");
            string firstChoice = Console.ReadLine();

            Group group = null;

            if (firstChoice == "1")
            {
                user.ShowInfo();
            }
            else if (firstChoice == "2")
            {
                Console.Write("GroupNo daxil edin (mes: AB123): ");
                string groupNo = Console.ReadLine();

                Console.Write("StudentLimit daxil edin (5-18): ");
                int limit;
                while (!int.TryParse(Console.ReadLine(), out limit))
                {
                    Console.Write("Reqem daxil edin: ");
                }

                try
                {
                    group = new Group(groupNo, limit);
                    Console.WriteLine("Qrup yaradildi!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return;
                }

                bool running = true;
                while (running)
                {
                    Console.WriteLine("\n---- GROUP MENU ----");
                    Console.WriteLine("1. Show all students");
                    Console.WriteLine("2. Get student by id");
                    Console.WriteLine("3. Add student");
                    Console.WriteLine("0. Quit");
                    Console.Write("Seciminizi daxil edin: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            var students = group.GetAllStudents();
                            if (students.Length == 0)
                            {
                                Console.WriteLine("Qrupda telebe yoxdur.");
                            }
                            else
                            {
                                foreach (var s in students)
                                {
                                    s.ShowInfo();
                                }
                            }
                            break;

                        case "2":
                            Console.Write("Axtardiginiz telebenin ID sini daxil edin: ");
                            if (int.TryParse(Console.ReadLine(), out int id))
                            {
                                var student = group.GetStudent(id);
                                if (student == null)
                                    Console.WriteLine("Bu ID li telebe tapilmadi.");
                                else
                                    student.ShowInfo();
                            }
                            else
                            {
                                Console.WriteLine("Yanlis ID formati.");
                            }
                            break;

                        case "3":
                            Console.Write("Telebenin FullName daxil edin: ");
                            string sFullName = Console.ReadLine();

                            Console.Write("Telebenin point daxil edin (0-100): ");
                            double point;
                            while (!double.TryParse(Console.ReadLine(), out point))
                            {
                                Console.Write("Yanlis deyer, yeniden daxil edin: ");
                            }

                            try
                            {
                                Student newStudent = new Student(sFullName, point);
                                group.AddStudent(newStudent);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Proqram dayandirildi.");
                            break;

                        default:
                            Console.WriteLine("Yanlis secim!");
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Yanlis secim!");
            }
        }
    }
    
}
