using FileAnalyzerProject;
using System;

namespace n1
{
    public class main
    {
        public static void Main(String[] args)
        {

            Console.WriteLine("Welcome To Text File Analyzer :)");
            Console.WriteLine("Please Enter The Entire Folder Path To Analyze");

            string folderPath = Console.ReadLine();

            DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);

            if (!directoryInfo.Exists)
            {
                Console.WriteLine("Sorry , We Couldn't Find a directory with this path !");
                return;
            }

            var files = directoryInfo.GetFiles();

            IFileAnalysis analysis = null;

            foreach(var file in files)
            {
                if (file.IsTextFile())
                {
                    analysis = new TxtFileAnalyzer();
                    analysis.Analyze(file);
                    var results = ((FileAnalyzer)analysis).Results;
                    Console.WriteLine("\n------------------------");
                    Console.WriteLine($"File Name : {file.Name}");
                    Console.WriteLine("------------------------");
                    Console.WriteLine($"Number Of Words : {results.NumberOfWords}");
                    Console.WriteLine($"Number Of Lines : {results.NumberOfLines}");
                    Console.WriteLine($"Number Of Characters : {results.NumberOfCharacters}");
                }
                else if (file.IsCsvFile())
                {
                    analysis = new CsvFileAnalyzer();
                    analysis.Analyze(file);
                    var results = ((FileAnalyzer)analysis).Results;
                    Console.WriteLine("\n------------------------");
                    Console.WriteLine($"File Name : {file.Name}");
                    Console.WriteLine("------------------------");
                    Console.WriteLine($"Number Of Fields : {results.NumberOfFields}");
                }

            }









        }
    }
}