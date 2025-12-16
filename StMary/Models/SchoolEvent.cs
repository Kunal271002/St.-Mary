namespace StMary.Models
{
    public class SchoolEvent
    {
        public int Id { get; set; }
        public int DetailId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string VideoThumbnail { get; set; }
        public string VideoUrl { get; set; }
        public string VideoTitle { get; set; }
        public string VideoDescription { get; set; }
        public string Quote { get; set; }
        public string QuoteAuthor { get; set; }


        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public virtual Author Author { get; set; }
        public virtual IList<Tag> Tags { get; set; }
        public virtual IList<SocialLinks> SocialLinks { get; set; }

    }
    
    public class Tag
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }

    }
    public class SocialLinks
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
    }
}
