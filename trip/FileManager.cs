using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trip
{
    public class FileManager
    {
        public static List<Participant> ReadFile(string fileName)
        {
            List<Participant> list = new List<Participant>();
            try
            {
                foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8))
                {
                    list.Add(new Participant(line.Split(';')));
                }
            }
            catch (Exception Error)
            {
                Console.WriteLine(Error.Message);

            }
            return list;
        }
    }
}
