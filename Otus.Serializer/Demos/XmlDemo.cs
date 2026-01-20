using System;
using System.IO;
using System.Xml.Serialization;

namespace Otus.Serializer
{

    public enum ShopType
    {
        Private = 1,
        Public = 2
    }
    [XmlRoot("Магазин")]
    public class AutoShop
    {
        public ShopType ShopType { get; set; }

        [XmlArray("Моя машина")]
        public Car[] Cars { get; set; }
    }


    [XmlRoot("Машина")]
    public class Car
    {
        [XmlAttribute("Цвет")]
        public string Color { get; set; }

        [XmlElement("Имя")]
        public string Name { get; set; }

        [XmlIgnore]
        public int Price { get; set; }
    }

    public class XmlDemo
    {
        public void Show()
        {
            var car = new Car { Name = "BMW", Color = "Black", Price = 222 };
            var car1 = new Car { Name = "Ниссан", Color = "Green", Price = 222 };
            var shop = new AutoShop { Cars = new[] { car, car1 }, ShopType = ShopType.Public };


            var s = new XmlSerializer(typeof(AutoShop));


            using (var fs = new FileStream("demoDataFiles\\demo.xml", FileMode.Create))
            {
                s.Serialize(fs, shop);
            }
        }
    }
}