using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileAnalyzerProject
{
    internal class TxtFileAnalyzer : FileAnalyzer , IFileAnalysis
    {
        public void Analyze(FileInfo fileInfo)
        {

            string s = File.ReadAllText(fileInfo.FullName);

            AnalysisResults ret = new AnalysisResults();

            var words = s.Split(new char[] { ' ', '\n', '\r' });

            ret.NumberOfWords = words.Length;

            ret.NumberOfCharacters = s.Length;

            var lines = s.Split(new char[] { '\n' });

            ret.NumberOfLines = lines.Length;

            ret.NumberOfFields = null;

            Results = ret;

        }


    }
}
