using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade_Ledger
{
    class Student
    {
        public string Name { get; set; }
        public List<double> Quizzes { get; set; }
        public List<double> Exams { get; set; }
        public List<double> Projects { get; set; }

        public Student(string name, List<double> quizList, List<double> examList, List<double> projectList)
        {
            Name = name;
            Quizzes = quizList;
            Exams = examList;
            Projects = projectList;
        }

        public double FinalGrade(double quizWeight, double examWeight, double projectWeight)
        {
            double quizAvg = Quizzes.Count > 0 ? Quizzes.Average() : 0;
            double examAvg = Exams.Count > 0 ? Exams.Average() : 0;
            double projectAvg = Projects.Count > 0 ? Projects.Average() : 0;

            return quizAvg * quizWeight + examAvg * examWeight + projectAvg * projectWeight;
        }

        public string GetLetterGrade(double finalGrade)
        {
            if (finalGrade >= 90) return "A";
            else if (finalGrade >= 80) return "B";
            else if (finalGrade >= 70) return "C";
            else if (finalGrade >= 60) return "D";
            else return "F";
        }

        public string GetRemark(string letterGrade)
        {
            switch (letterGrade)
            {
                case "A": return "Excellent";
                case "B": return "Good job";
                case "C": return "Fair effort";
                case "D": return "Needs improvement";
                default: return "Failing - see teacher";
            }
        }
    }

    class Program
    {
        static double ReadValidatedScore(string prompt)
        {
            double score;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                    return score;
                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
            }
        }

        static List<double> ReadScores(string componentName, int count)
        {
            var scores = new List<double>();
            for (int i = 0; i < count; i++)
            {
                scores.Add(ReadValidatedScore($"{componentName} Score {i + 1}: "));
            }
            return scores;
        }

        static void Main()
        {
            Console.WriteLine("=== Student Grading System ===");

            Console.Write("Enter number of students: ");
            int studentCount = int.Parse(Console.ReadLine());

            Console.Write("Number of quizzes per student: ");
            int quizCount = int.Parse(Console.ReadLine());
            Console.Write("Number of exams per student: ");
            int examCount = int.Parse(Console.ReadLine());
            Console.Write("Number of projects per student: ");
            int projectCount = int.Parse(Console.ReadLine());

            Console.WriteLine("\nEnter weight percentages (e.g., 30 50 20): ");
            string[] weights = Console.ReadLine().Split();
            double quizWeight = double.Parse(weights[0]) / 100.0;
            double examWeight = double.Parse(weights[1]) / 100.0;
            double projectWeight = double.Parse(weights[2]) / 100.0;

            var students = new List<Student>();

            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine($"\n--- Enter data for Student {i + 1} ---");
                Console.Write("Name: ");
                string name = Console.ReadLine();

                var quizzes = ReadScores("Quiz", quizCount);
                var exams = ReadScores("Exam", examCount);
                var projects = ReadScores("Project", projectCount);

                students.Add(new Student(name, quizzes, exams, projects));
            }

            Console.WriteLine("\n=== Final Grades ===");

            var gradedList = students.Select(s =>
            {
                double final = s.FinalGrade(quizWeight, examWeight, projectWeight);
                string letter = s.GetLetterGrade(final);
                string remark = s.GetRemark(letter);
                return new { Student = s, Final = final, Letter = letter, Remark = remark };
            })
            .OrderByDescending(g => g.Final)
            .ToList();

            foreach (var g in gradedList)
            {
                Console.WriteLine($"{g.Student.Name}: {g.Final:F2} ({g.Letter}) - {g.Remark}");
            }

            Console.WriteLine("\n=== Top 3 Students ===");
            foreach (var g in gradedList.Take(3))
            {
                Console.WriteLine($"{g.Student.Name}: {g.Final:F2} ({g.Letter})");
            }

            Console.WriteLine("\n=== Students Below Passing (Below 60) ===");
            foreach (var g in gradedList.Where(g => g.Final < 60))
            {
                Console.WriteLine($"{g.Student.Name}: {g.Final:F2} ({g.Letter})");
            }

            Console.WriteLine("\n=== Done ===");
        }
    }
    }
