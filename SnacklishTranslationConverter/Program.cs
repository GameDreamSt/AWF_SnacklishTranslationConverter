
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace SnacklishTranslationConverter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Snackiness value 0-100");
            int snackiness = int.Parse(Console.ReadLine());
            float snackinessFloat = snackiness / 100f;

            Console.WriteLine("Drag and drop the file to convert:");
            string languagePath = Console.ReadLine();

            var json = File.ReadAllText(languagePath);
            var serializedDictionary = JsonConvert.DeserializeObject<SortedDictionary<string, string>>(json);
            var languageDictionary = new SortedDictionary<string, string>(serializedDictionary, StringComparer.Create(System.Globalization.CultureInfo.InvariantCulture, true));

            SortedDictionary<string, string> newTranslation = new SortedDictionary<string, string>();
            foreach(var keyValue in languageDictionary)
            {
                newTranslation.Add(keyValue.Key, Converter.Convert(keyValue.Value, snackinessFloat));
            }

            var directory = Path.GetDirectoryName(languagePath);
            var newPath = Path.Combine(directory, "language") + ".json";

            json = JsonConvert.SerializeObject(newTranslation, Formatting.Indented);
            File.WriteAllText(newPath, json);
        }
    }
}
