using System;
using System.Collections.Generic;
using VirusAntivirusSimulation;

class Program
{
    static void Main()
    {
        FakeFile file1 = new FakeFile("odev.docx");
        FakeFile file2 = new FakeFile("muzik.mp3");
        FakeFile file3 = new FakeFile("foto.jpg");

        List<FakeFile> files = new List<FakeFile>()
        {
            file1, file2, file3
        };

        Virus virus = new Virus();
        Antivirus antivirus = new Antivirus();

        virus.Infect(file1);
        virus.Infect(file3);

        antivirus.ScanAndClean(files);

        Console.ReadLine();
    }
}
