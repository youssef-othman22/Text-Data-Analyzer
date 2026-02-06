using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileAnalyzerProject
{
    public class CsvFileAnalyzer : FileAnalyzer , IFileAnalysis
    {

        public void Analyze(FileInfo fileInfo)
        {
            AnalysisResults results = new AnalysisResults();

            var file = File.ReadAllLines(fileInfo.FullName);

            var colomnsArray = file[0].Split(',');

            results.NumberOfFields = colomnsArray.Length;

            Results =  results;

        }
            


    }
}
