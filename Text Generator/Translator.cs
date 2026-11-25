using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Text_Generator
{
    //translates text to separate words and then to numbers and decodes them back
    internal class Translator
    {
        Dictionary<string, int> wordsToID;
        Dictionary<int, string> iDToWords;

        int lastID;

        public Translator()
        {
            wordsToID = new Dictionary<string, int>();
            iDToWords = new Dictionary<int, string>();
            lastID = 1;
        }

        public IEnumerable<int> ConvertToIDs(IEnumerable<string> words)
        {
            foreach (string word in words)
            {
                if (!wordsToID.ContainsKey(word))
                {
                    wordsToID.Add(word, lastID);
                    iDToWords.Add(lastID, word);
                    lastID++;
                }
                yield return wordsToID[word];
            }
        }

        public IEnumerable<string> ConvertToText(IEnumerable<int> ids)
        {
            foreach (int id in ids)
            {
                if (iDToWords.ContainsKey(id))
                {
                    yield return iDToWords[id];
                }
                else
                {
                    throw new Exception("Error with converting numbers to text");
                }
            }
        }

        public IEnumerable<string> ConvertToTokens(IEnumerable<string> lines)
        {
            foreach (string line in lines)
            {
                var tokens = Regex.Matches(line.ToLower() + " ", @"\w+\s*|[^\w\s]\s").Select(x => x.Value).ToArray();
                foreach (var token in tokens)
                {
                    yield return token;
                }
            }
        }

        public void PrintIDs()
        {
            foreach (var pair in wordsToID)
            {
                Console.WriteLine($"Word : {pair.Key}, id : {pair.Value}");
            }
        }
    }
}
