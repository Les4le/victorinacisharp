using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using victorinacisharp.Models;

namespace victorinacisharp.Services
{

    class QuizService
    {
        private const string FileName = "Data/quizzes.json";
        private List<Quiz> quizzes;

        public QuizService()
        {
            Directory.CreateDirectory("Data");

            if (!File.Exists(FileName))
            {
                File.WriteAllText(FileName, "[]");
            }

            var json = File.ReadAllText(FileName);

            quizzes = string.IsNullOrWhiteSpace(json)
                ? new List<Quiz>()
                : JsonSerializer.Deserialize<List<Quiz>>(json)
                  ?? new List<Quiz>();
        }

        public Quiz SelectQuiz()
        {
            if (quizzes.Count == 0)
            {
                Console.WriteLine("Викторины не найдены.");
                Console.ReadKey();
                return null;
            }

            Console.WriteLine("Категории:");
            for (int i = 0; i < quizzes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {quizzes[i].Category}");
            }

            int index = int.Parse(Console.ReadLine()) - 1;
            return quizzes[index];
        }

        public int StartQuiz(Quiz quiz)
        {
            int score = 0;
            var questions = quiz.Questions
                .OrderBy(x => Guid.NewGuid())
                .Take(20);

            foreach (var q in questions)
            {
                Console.WriteLine("\n" + q.Text);
                for (int i = 0; i < q.Answers.Count; i++)
                    Console.WriteLine($"{i + 1}. {q.Answers[i]}");

                Console.Write("Ответы (через запятую): ");
                var userAnswers = Console.ReadLine()
                    .Split(',')
                    .Select(x => int.Parse(x) - 1)
                    .OrderBy(x => x)
                    .ToList();

                if (userAnswers.SequenceEqual(
                    q.CorrectAnswers.OrderBy(x => x)))
                    score++;
            }

            return score;
        }
    }

}
