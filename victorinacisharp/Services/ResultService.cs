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
    class ResultService
    {
        private const string FileName = "Data/results.json";
        private List<Result> results;

        public ResultService()
        {
            results = File.Exists(FileName)
                ? JsonSerializer.Deserialize<List<Result>>(File.ReadAllText(FileName))
                : new List<Result>();
        }

        public void Add(Result r)
        {
            results.Add(r);
            Save();
        }

        public void ShowUserResults(string login)
        {
            foreach (var r in results.Where(x => x.Login == login))
                System.Console.WriteLine($"{r.QuizCategory} - {r.Score}");
        }

        public void ShowTop(string category)
        {
            var top = results
                .Where(r => r.QuizCategory == category)
                .OrderByDescending(r => r.Score)
                .Take(20);

            foreach (var r in top)
                System.Console.WriteLine($"{r.Login} - {r.Score}");
        }

        private void Save()
        {
            File.WriteAllText(FileName,
                JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
