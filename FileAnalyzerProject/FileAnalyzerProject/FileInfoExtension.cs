using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n1
{
    public static class FileInfoExtension
    {
        public static bool IsTextFile(this FileInfo file) => file.Extension == ".txt";
         

        public static bool IsCsvFile(this FileInfo file)=> file.Extension == ".csv";

    }
}
