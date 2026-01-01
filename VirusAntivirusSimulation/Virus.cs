using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirusAntivirusSimulation
{
    internal class Virus
    {
        public void Infect(FakeFile file)
        {
            file.IsInfected = true;
            Console.WriteLine(file.FileName + " virüs kaptı!");
        }
    }
}
