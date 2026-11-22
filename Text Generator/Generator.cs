using System;
using System.Collections.Generic;
using System.Text;

namespace Text_Generator
{
    internal class Generator
    {
        Dictionary<string, int> wordIds;
        Dictionary<int, Dictionary<string, int>> weights;
        
        public Generator()
        {
            wordIds = new Dictionary<string, int>();
            weights = new Dictionary<int, Dictionary<string, int>>();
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

        }

        public string PredictNextWord()
        {
            return "some word";
        }
    }
}
