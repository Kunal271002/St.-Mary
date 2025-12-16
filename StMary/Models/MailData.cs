namespace StMary.Models
{
    public class MailData
    {
        public string RecipientEmailId { get; set; }
        public string RecipientName { get; set; }
        public string[] CcEmailAddresses { get; set; }
        public string[] BccEmailAddresses { get; set; }

        public string EmailSubjectLine { get; set; }
        public string EmailMessageBody { get; set; }
        public string[] EmailAttachments { get; set; }
    }
}
