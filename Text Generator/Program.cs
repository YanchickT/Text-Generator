using System.Text.RegularExpressions;

namespace Text_Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var g = new Generator();
            var t = new Translator();

            var text = File.ReadAllLines(@"E:\C#\Text Generator\text.txt");

            var tokens = t.ConvertToTokens(text);
            var data = t.ConvertToIDs(tokens);
            g.Train(data);
            var predicted = g.GenerateText(300);
            var output = t.ConvertToText(predicted);

            foreach (var word in output)
            {
                Console.Write(word);
                Thread.Sleep(25);
            }
        }
    }
}
