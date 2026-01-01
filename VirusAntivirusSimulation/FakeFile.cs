using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirusAntivirusSimulation
{
    internal class FakeFile
    {
        public string FileName;
        public bool IsInfected;

        public FakeFile(string fileName)
        {
            FileName = fileName;
            IsInfected = false;
        }
    }
}
