using System;
using System.IO;

namespace QDAsset
{
    class Asset
    {
        public string AssetName { get; set; }
        public string Possessor { get; set; }
        public string Creator { get; set; }
        public string Serial { get; set; }
        public string Notes { get; set; }
        public Asset(string assetName, string possessor, string creator,
                 string serial, string notes)
        {
            AssetName = assetName;
            Possessor = possessor;
            Creator = creator;
            Serial = serial;
            Notes = notes;
        }
        // Source - https://stackoverflow.com/a/17405207
        // Posted by Darren, modified by community. - Thanks Darren - Adam
        // Retrieved 2026-07-05, License - CC BY-SA 4.0
        public string getAll()
        {
            return $"{AssetName},{Possessor},{Creator},{Serial},{Notes}"; //I do love interpolation
        }
    }
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine(); //Space console for next command
                PrintMenu();
                choice(Console.ReadLine());
            }
        }
        
        static void PrintMenu()
        {
            Console.WriteLine("1. Add Asset \n2. Remove Asset \n3. List Assets");
        }
        static void choice(string userChoice)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "Assets.txt");
            if (userChoice.Trim() == "1")
            {
                Console.WriteLine("Enter the Asset Name, Current Possessor, Record Creator, Serial Number and Notes of the Asset");
                Console.WriteLine("Asset Name: ");
                string AssetName = Console.ReadLine();
                Console.WriteLine("Current Possessor Name: ");
                string Possessor = Console.ReadLine();
                Console.WriteLine("Record Creator Name (Your Name): ");
                string Creator = Console.ReadLine();
                Console.WriteLine("Serial Number");
                string Serial = Console.ReadLine();
                Console.WriteLine("Notes about the Asset: ");
                string Notes = Console.ReadLine();
                Asset userAsset = new Asset(AssetName, Possessor, Creator, Serial, Notes);
                if (!File.Exists(path))
                {
                    using (StreamWriter sw = File.CreateText(path))
                    {
                        sw.WriteLine(userAsset.getAll()); //Apparently i could also call each independently like userAsset.Serial, etc. as its a public class
                    }
                } else
                {
                    using (StreamWriter sw = File.AppendText(path)){
                        sw.WriteLine(userAsset.getAll());
                    }
                }
            } else if (userChoice.Trim() == "2")
            {
                Console.WriteLine("Enter the serial number of the Asset to delete");
                string serial = Console.ReadLine();
                List<string> lines = File.ReadAllLines(path).ToList(); //Stores all lines in an array. Handy function
                lines.RemoveAll(line => //essentially remove all the lines where index 3 of line part is equal to the serial
                {
                    string[] parts = line.Split(',');
                    return parts[3] == serial;
                });
                File.WriteAllLines(path, lines);
            } else if (userChoice.Trim() == "3")
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("No assets recorded.");
                    return;
                } else {
                    List<string> lines = File.ReadAllLines(path).ToList();
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        Console.WriteLine($"Asset: {parts[0]}");
                        Console.WriteLine($"Possessor: {parts[1]}");
                        Console.WriteLine($"Creator: {parts[2]}");
                        Console.WriteLine($"Serial: {parts[3]}");
                        Console.WriteLine($"Notes: {parts[4]}");
                        Console.WriteLine();
                    }
                }
            } else
            {
                Console.WriteLine($"{userChoice.Trim()} is not a valid choice");
            }
        }
    }
}

