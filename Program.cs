using System;
using System.Text;

namespace Lab1_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            BinaryTree tree =
                new BinaryTree();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine(
                    "=== ЛР 1.3 ===");
                Console.WriteLine(
                    "1. Додати студента");
                Console.WriteLine(
                    "2. Показати дерево");
                Console.WriteLine(
                    "0. Вихід");

                Console.Write("\nВибір: ");

                string choice =
                    Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Student student =
                            CreateStudent();

                        tree.Add(student);

                        Console.WriteLine(
                            "Студента додано.");

                        Pause();
                        break;

                    case "2":
                        tree.ParallelTraversal();
                        Pause();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine(
                            "Невірний вибір!");

                        Pause();
                        break;
                }
            }
        }

        static Student CreateStudent()
        {
            Console.Write(
                "Прізвище: ");
            string surname =
                Console.ReadLine();

            Console.Write(
                "Студентський квиток: ");
            string studentCard =
                Console.ReadLine();

            Console.Write(
                "Середній бал: ");
            double averageGrade =
                Convert.ToDouble(
                    Console.ReadLine());

            Console.Write(
                "Участь у конференціях (так/ні): ");

            bool conferences =
                Console.ReadLine()
                .ToLower() == "так";

            return new Student(
                surname,
                studentCard,
                averageGrade,
                conferences);
        }

        static void Pause()
        {
            Console.WriteLine(
                "\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}