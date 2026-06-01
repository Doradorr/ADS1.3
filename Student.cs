using System;

namespace Lab1_3
{
    public class Student
    {
        public string Surname { get; set; }
        public string StudentCard { get; set; }
        public double AverageGrade { get; set; }
        public bool ParticipatesInConferences { get; set; }

        public Student(
            string surname,
            string studentCard,
            double averageGrade,
            bool participatesInConferences)
        {
            Surname = surname;
            StudentCard = studentCard;
            AverageGrade = averageGrade;
            ParticipatesInConferences = participatesInConferences;
        }

        public void Print()
        {
            Console.WriteLine(
                $"Прізвище: {Surname}, " +
                $"Студ. квиток: {StudentCard}, " +
                $"Середній бал: {AverageGrade:F2}, " +
                $"Конференції: {(ParticipatesInConferences ? "Так" : "Ні")}");
        }
    }
}