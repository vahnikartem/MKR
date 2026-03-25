namespace Kontr_1
{
    //1
    delegate string TextOperation(string text);
    internal class Program
    {
        //2
        static string ToUpperCase(string text)
        {
            return text.ToUpper();
        }
        static string CountChars(string text)
        {
            return text.Length.ToString();
        }
        static string CountWords(string text)
        {
            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length.ToString();
        }
        //3
        static void ProcessFile(string inputFile, string outputFile, TextOperation operation)
        {
            string[] lines = File.ReadAllLines(inputFile);

            using (StreamWriter writer = new StreamWriter(outputFile, true))
            {
                foreach (string line in lines)
                {
                    string result = operation(line);
                    writer.WriteLine(result);
                }
                writer.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            string inputFile = "textPD21.txt";
            string outputFile = "resultPD21.txt";

            File.WriteAllText(outputFile, "");

            //4
            ProcessFile(inputFile, outputFile, ToUpperCase);
            ProcessFile(inputFile, outputFile, CountChars);
            ProcessFile(inputFile, outputFile, CountWords);
        }
    }
}