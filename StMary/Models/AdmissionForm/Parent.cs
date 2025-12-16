namespace StMary.Models.AdmissionForm
{
    public class Parent
    {
        public int Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string Qualification { get; set; }
        public string Occupation { get; set; }
        public string MonthlyIncome { get; set; }
        public string Mobile { get; set; }
        public int ParentTypeId { get; set; }
        public enum ParentType { Father, Mother, Gaurdian }
        public int AdmissionFormId { get; set; }
    }
}
