using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
namespace лаба_1._2__2_сем_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> dict = new Dictionary<int, string>
            {
                {1, "apple"},
                {2, "banana"},
                {3, "apple"},
                {4, "orange"},
                {5, "banana"},
                {6, "grape"}
            };
            SaveDictionaryToJson(dict, "initial_dict.json");
            Console.WriteLine("Исходный словарь сохранен в initial_dict.json");

            Dictionary<int, string> distinctDict = dict
                .GroupBy(pair => pair.Value)
                .Select(group => group.First())
                .ToDictionary(pair => pair.Key, pair => pair.Value);

            SaveDictionaryToJson(distinctDict, "distinct_dict.json");
            Console.WriteLine("Словарь без повторяющихся значений сохранен в distinct_dict.json");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void SaveDictionaryToJson(Dictionary<int, string> dictionary, string filename)
        {
            string json = JsonSerializer.Serialize(dictionary, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, json);
        }
    }
}

