using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;


namespace Otus.Task1.Models
{


    public enum Gender{
        None = 0,
        Male=1,
        Female=2,
    }

    
    [Serializable]
    public class Item
    {
       
        public string Name { get; set; }

      
        public int Quantity { get; set; }
    }

  
    [Serializable]
    public class User
    {
        
        [XmlAttribute("level")]
        public int Level { get; set; }


        
        public string Name { get; set; }


      
        [XmlIgnore]
        [JsonIgnore]
        public Gender Gender { get; set; }

        [XmlElement("gender")]
        [JsonPropertyName("gender")]
        public string GenderCode
        {
            get => Gender == Gender.Male ? "m" : Gender == Gender.Female ? "f" : "";
            set
            {
                if (string.Equals(value, "m", StringComparison.OrdinalIgnoreCase))
                    Gender = Gender.Male;
                else if (string.Equals(value, "f", StringComparison.OrdinalIgnoreCase))
                    Gender = Gender.Female;
                else
                    Gender = Gender.None;
            }
        }

    }


    
    [Serializable]
    public class GameStatus
    {


        
        public string CurrentLocation { get; set; }

        
        [XmlElement("u")]
        [JsonPropertyName("u")]
        public User User { get; set; }


        public Item[] Items { get; set; }

       
        [NonSerialized]
        private (double, double) _coords;

        [XmlIgnore]
        [JsonIgnore]
        public (double, double) Coords
        {
            get => _coords;
            set => _coords = value;
        }

    }

    
    [Serializable]
    public class SaveFile : GameStatus
    {

      
        public DateTime CreatedDate { get; set; }
        public DateTime? SaveDate { get; set; }

        public string FileName { get; set; }



    }
}