using System;
using System.Net.Http;
using System.Threading.Tasks;
using Core;

namespace ConsoleSearch;

public class App
{
    public App()
    {
        string[] a = new string[0];
        var result = String.Join(",", a);
        Console.WriteLine($"result = {result}");
    }

    public void Run()
    {
        var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };
        ISearchLogic mSearchLogic = new SearchProxy(httpClient);
            

        Console.WriteLine("Console Search");
            
        while (true)
        {
            Console.WriteLine("enter search terms - q for quit");
            string input = Console.ReadLine();
            if (input.Equals("q")) break;

            var query = input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
               

            var result = mSearchLogic.Search(query, 10).Result;

            if (result.Ignored.Count > 0) {
                Console.WriteLine($"Ignored: {string.Join(',', result.Ignored)}");
            }

            int idx = 1;
            foreach (var doc in result.DocumentHits) {
                Console.WriteLine($"{idx} : {doc.Document.mUrl} -- contains {doc.NoOfHits} search terms");
                Console.WriteLine("Index time: " + doc.Document.mIdxTime);
                Console.WriteLine($"Missing: {ArrayAsString(doc.Missing.ToArray())}");
                idx++;
            }
            Console.WriteLine("Documents: " + result.Hits + ". Time: " + result.TimeUsed.TotalMilliseconds);
            Console.WriteLine($"Host: {result.Host}");
        }
    }

    string ArrayAsString(string[] s) {
        return s.Length == 0?"[]":$"[{String.Join(',', s)}]";
        //foreach (var str in s)
        //    res += str + ", ";
        //return res.Substring(0, res.Length - 2) + "]";
    }
}