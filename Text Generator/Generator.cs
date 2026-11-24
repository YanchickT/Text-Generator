using System;
using System.Collections.Generic;
using System.Text;

namespace Text_Generator
{
    //predicts next number acccording to previous one
    internal class Generator
    {
        //ID of context and dictionary of IDs of possible next words and their weights
        Dictionary<int, Dictionary<int, int>> weights;
        
        public Generator()
        {
            weights = new Dictionary<int, Dictionary<int, int>>();
        }

        public void PrintWeights()
        {
            if (weights.Count == 0)
            {
                Console.WriteLine("No info about weights");
                return;
            }
            else
            {
                foreach (var pair in weights)
                {
                    Console.WriteLine($"For context with id {pair.Key} :");
                    foreach (var weightPair in pair.Value)
                    {
                        Console.WriteLine($"\tWord with id {weightPair.Key} has weight of {weightPair.Value}");
                    }
                }
            }
        }

        public void Train(IEnumerable<int> ids)
        {
            int previous = 0;
            foreach (int id in ids)
            {
                if (!weights.ContainsKey(previous))
                {
                    weights.Add(previous, new Dictionary<int, int>() { [id] = 1 });
                }
                else if (!weights[previous].ContainsKey(id))
                {
                    weights[previous].Add(id, 1);
                }
                else
                {
                    weights[previous][id]++;
                }
                previous = id;
            }
        }

        //generates text of some specified length
        public void GenerateText(int length)
        {
            if (weights.Count == 0)
            {
                Console.WriteLine("No data for generation");
                return;
            }
            int context = 0;
            for (int i = 0; i < length; i++)
            {
                if (!weights.ContainsKey(context))
                {
                    var rand = new Random();
                    while (!weights.ContainsKey(context)) context = rand.Next(weights.Count);
                }
                context = PickWord(weights[context]);
                Console.Write($"{context} ");
                Thread.Sleep(500);
            }
        }
        
        //pick a word using random and weights for probabilities
        int PickWord(Dictionary<int, int> words)
        {
            int sum = 0;
            foreach (var pair in words) sum += pair.Value;
            var random = new Random();
            int prediction = random.Next(sum);
            foreach (var pair in words)
            {
                prediction -= pair.Value;
                if (prediction <= 0)
                {
                    return pair.Key;
                }
            }
            return -1;
        }
    }
}