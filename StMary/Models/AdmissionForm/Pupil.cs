namespace StMary.Models.AdmissionForm
{
    public class Pupil
    {
        public int Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public DateTime? BirthDate { get; set; }
        public string BirthPlace { get; set; }
        public string Religon { get; set; }
        public string MotherTounge { get; set; }
        public string LastSchool { get; set; }
        public bool IsNewAdmission { get; set; }
        public int AdmissionFormId { get; set; }
    }   
}
