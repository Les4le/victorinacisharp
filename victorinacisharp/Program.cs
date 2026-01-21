using victorinacisharp.Models;
using victorinacisharp.Services;

namespace victorinacisharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AuthService auth = new AuthService();
            QuizService quizService = new QuizService();
            ResultService resultService = new ResultService();

            Console.WriteLine("1. Вход\n2. Регистрация");
            if (Console.ReadLine() == "2")
                auth.Register();

            var user = auth.Login();
            if (user == null) return;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Новая викторина");
                Console.WriteLine("2. Мои результаты");
                Console.WriteLine("3. Top-20");
                Console.WriteLine("0. Выход");

                switch (Console.ReadLine())
                {
                    case "1":
                        var quiz = quizService.SelectQuiz();
                        int score = quizService.StartQuiz(quiz);
                        resultService.Add(new Result
                        {
                            Login = user.Login,
                            QuizCategory = quiz.Category,
                            Score = score
                        });
                        Console.WriteLine($"Результат: {score}");
                        Console.ReadKey();
                        break;

                    case "2":
                        resultService.ShowUserResults(user.Login);
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Write("Категория: ");
                        resultService.ShowTop(Console.ReadLine());
                        Console.ReadKey();
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
