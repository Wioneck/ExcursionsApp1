namespace ExcursionsApp.Models
{
    public class Excursion
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationHours { get; set; }
        public int? GuideId { get; set; }
        public string GuideName { get; set; }
        public string PhotoPath { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}