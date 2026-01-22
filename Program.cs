using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeginnerTool;

class Program
{

    
    static void Main(string[] args)
    {
        bool quit = false;
        List<Jobs> jobs = Tools.GetJobs();
        List<MagicJobs> magicJobs = Tools.GetMagic();
        List<NonMagicJobs> nonMagicJobs = Tools.GetNonMagic();
        
        Console.WriteLine("This small tool is intended to help players that are new");
        Console.WriteLine("to Dungeons and Dragons choose a class!");

        while (quit == false)
        {
        Intro();
        
        string choice = Console.ReadLine().ToUpper();

        switch (choice)
            {
                case "A":
                    Tools.ShowJobs(jobs);
                    break;

                case "B":
                    Tools.ShowNonMagic(nonMagicJobs);
                    break;

                case "C":
                    Tools.ShowMagic(magicJobs);
                    break;
                
                case "D":
                    quit = true;
                    break;
                
                default:
                    Console.WriteLine("Rolled a 1. Choose again.");
                    break;
            }

        }

        
    }

    public static void Intro()
    {        
        Console.WriteLine("\nPlease choose from the following options.");
        Console.WriteLine("A: List all classes");
        Console.WriteLine("B: List all classes without magic");
        Console.WriteLine("C: List all classes with magic");
        Console.WriteLine("D: Quit");
    }

    class Tools
    {
        
        static string magicFilePath = "magicclasses.json";
        static string nonMagicFilePath = "nonmagicclasses.JSON";
        static string allFilePath = "allclasses.json";

        
        public static List<Jobs> GetJobs()
        {
            JsonSerializerOptions options = new() {PropertyNameCaseInsensitive = true};
            string allJobsJsonString = File.ReadAllText(allFilePath);
            return JsonSerializer.Deserialize<List<Jobs>>(allJobsJsonString, options)!;
        }

        public static List<MagicJobs> GetMagic()
        {
            JsonSerializerOptions options = new() {PropertyNameCaseInsensitive = true};
            string jobsJsonString = File.ReadAllText(magicFilePath);
            return JsonSerializer.Deserialize<List<MagicJobs>>(jobsJsonString, options)!;
        }

        public static List<NonMagicJobs> GetNonMagic()
        {
            JsonSerializerOptions options = new() {PropertyNameCaseInsensitive = true, };

            string jobsJsonString = File.ReadAllText(nonMagicFilePath);
            return JsonSerializer.Deserialize<List<NonMagicJobs>>(jobsJsonString, options)!;
        }

        public static void ShowJobs(List<Jobs> classes)
        {
            foreach (var job in classes)
            {
                Console.WriteLine(job);
            }
        }

        public static void ShowMagic(List<MagicJobs> classes)
        {            
                foreach (var job in classes)
                {
                    
                    Console.WriteLine(job);
                    
                }
        }

        public static void ShowNonMagic(List<NonMagicJobs> classes)
        {
                foreach (var job in classes)
                {
                    
                    Console.WriteLine(job);
                    
                }            
        }
    }
}