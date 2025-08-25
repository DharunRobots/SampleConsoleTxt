using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleConsoleTxt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string currtime = DateTime.Today.DayOfWeek+"-"+DateTime.Now.ToString("dd-MM-yyyy");
            string filePath = "TEST.txt";
            File.WriteAllText(filePath, currtime);
        }
    }
}
