using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BeginnerTool;
    
    public class MagicJobs(string job, string hitDie, string hasMagic, string magicType, string description)
    {
        public string Job{get; set;} = job;
        public string HitDie{get; set;} = hitDie;
        public string MagicType{get; set;} = magicType;
        public string Description{get; set;} = description;
        public string HasMagic{get; set;} = hasMagic;

        public override string ToString()
        {
            return $"\nClass: {Job}\nHit Die: {HitDie}\nMagic Type: {MagicType}\n\n{Description}";

        }
    }