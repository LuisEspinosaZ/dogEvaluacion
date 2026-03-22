using System.Collections.Generic;

namespace EjemploOnlineMVC.Models
{
    public class DogApiResponse
    {
        public List<DogData> Data { get; set; }
    }

    public class DogData
    {
        public string Id { get; set; }
        public DogAttributes Attributes { get; set; }
    }

    public class DogAttributes
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public DogLife Life { get; set; }

        public string Temperament { get; set; }
    }

    public class DogLife
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }
}