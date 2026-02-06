using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileAnalyzerProject
{
    public struct AnalysisResults
    {
        public int? NumberOfWords { set; get; }
        public int? NumberOfCharacters { set; get; }

        public int? NumberOfLines  { set; get; }

        public int? NumberOfFields { set; get; }


    }
}
