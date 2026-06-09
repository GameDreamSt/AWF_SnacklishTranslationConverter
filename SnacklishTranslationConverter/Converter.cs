using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SnacklishTranslationConverter
{
    public static class Converter
    {
        static Random rnd = new Random();

        static string FirstLetterToUpper(string str)
        {
            if (str == null)
                return null;

            if (str.Length > 1)
                return char.ToUpper(str[0]) + str.Substring(1);

            return str.ToUpper();
        }

        public static string Convert(string text, float snackiness01)
        {
            text = text.ToLower();

            Regex rx = new Regex(@"[\w']+");

            text = rx.Replace(text, (x) => EvaluateMatch(x, snackiness01));

            return FirstLetterToUpper(text);
        }

        static string EvaluateMatch(Match x, float snackiness01)
        {
            var token = x.ToString();
            if (rnd.NextDouble() < snackiness01)
                return ConvertToken(token);
            return token;
        }

        static string ConvertToken(string token)
        {
            if (Blacklist.blacklist.Contains(token))
                return token;

            if (Fixed.fixedDictionary.TryGetValue(token, out string tokenOut))
                return tokenOut;

            Dictionary<Regex, Regex> viableRules = new Dictionary<Regex, Regex>();
            foreach (var keyValue in Rules.rules)
            {
                var pattern = keyValue.Key;
                var transformation = keyValue.Value;
                if (pattern.IsMatch(token))
                {
                    viableRules.Add(pattern, transformation);
                }
            }

            if (viableRules.Count > 0)
            {
                //Console.Write(viableRules);

                var keys = viableRules.Keys.ToList();
                Random rnd = new Random();
                var index = rnd.Next(keys.Count);

                var randomKey = keys[index];
                var randomTransformation = viableRules[randomKey];
                //Console.Write(randomKey.ToString() + "\t" + randomTransformation.ToString());

                return randomKey.Replace(token, randomTransformation.ToString());
            }

            return token;
        }
    }
}
