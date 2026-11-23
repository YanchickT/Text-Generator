using System;
using System.Collections.Generic;
using System.Text;

namespace Text_Generator
{
    internal class Generator
    {
        //word and its ID
        Dictionary<string, int> wordIds;
        //ID of context and dictionary of possible next words and their weights
        Dictionary<int, Dictionary<string, int>> weights;
        //next free id for word
        int lastId;
        
        public Generator()
        {
            wordIds = new Dictionary<string, int>();
            weights = new Dictionary<int, Dictionary<string, int>>();
            lastId = 0;
        }

        public void PrintWeights()
        {
            if (weights.Count == 0)
            {
                Console.WriteLine("No info about weights");
                return;
            }
            foreach (var pairOfWords in wordIds)
            {
                if (!weights.ContainsKey(pairOfWords.Value))
                {
                    Console.WriteLine($"For context {pairOfWords.Key} no weigths found");
                    continue;
                }
                Console.WriteLine($"For context {pairOfWords.Key} :");
                foreach (var pairOfWeights in weights[pairOfWords.Value])
                {
                    Console.WriteLine($"\t{pairOfWeights.Key} has weight of {pairOfWeights.Value}");
                }
            }
        }

        public void Train(IEnumerable<string> text)
        {
            string? previous = null;
            foreach (string word in text)
            {
                if (previous is null)
                {   
                    wordIds.Add(word, lastId);
                    lastId++;
                    weights.Add(wordIds[word], new Dictionary<string, int>());
                }
                else
                {
                    if (!wordIds.ContainsKey(word))
                    {
                        wordIds.Add(word, lastId);
                        lastId++;
                        weights.Add(wordIds[word], new Dictionary<string, int>());
                    }
                    if (weights[wordIds[previous]].ContainsKey(word))
                    {
                        weights[wordIds[previous]][word]++;
                    }
                    else
                    {
                        weights[wordIds[previous]].Add(word, 1);
                    }
                }
                previous = word;
            }
        }

        public string PredictNextWord(string context)
        {
            if (wordIds.ContainsKey(context))
            {
                return PickWord(weights[wordIds[context]]);
            }
            else
            {
                return "";
            }
        }
        //pick a word using random and weights for probabilities
        string PickWord(Dictionary<string, int> words)
        {
            int sum = 0;
            foreach (var pair in words) sum += pair.Value;
            var random = new Random();
            int prediction = random.Next(sum);
            string? ans = null;
            foreach (var pair in words)
            {
                prediction -= pair.Value;
                if (prediction <= 0)
                {
                    ans = pair.Key;
                }
            }
            return ans ?? "error";
        }
    }
}
