using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirusAntivirusSimulation
{
    internal class Antivirus
    {
        public void ScanAndClean(List<FakeFile> files)
        {
            Console.WriteLine("\nAntivirüs taraması başladı...\n");

            foreach (FakeFile file in files)
            {
                if (file.IsInfected)
                {
                    file.IsInfected = false;
                    Console.WriteLine(file.FileName + " temizlendi ✔");
                }
                else
                {
                    Console.WriteLine(file.FileName + " temiz.");
                }
            }
        }
    }
}
