namespace StMary.Models
{
    enum ContentType
    {
        Article = 1,
        Subject = 2,
        Facility = 3,
        Announcement = 4,
        SchoolEvent = 5
    }
    public class Content
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public int Type { get; set; }
        public string Post { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}