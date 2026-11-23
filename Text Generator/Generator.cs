using System;
using System.Collections.Generic;
using System.Text;

namespace Text_Generator
{
    //predicts next number acccording to previous one
    internal class Generator
    {
        //ID of context and dictionary of IDs of possible next words and their weights
        public Dictionary<int, Dictionary<int, int>> weights;
        //next free id for word
        int lastId;
        
        public Generator()
        {
            weights = new Dictionary<int, Dictionary<int, int>>();
            lastId = 0;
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
            
        }

        public int PredictNextWord(int context)
        {
            return 0;
        }
        //pick a word using random and weights for probabilities
        int PickWord(Dictionary<int, int> words)
        {
            return 0;
        }
    }
}
