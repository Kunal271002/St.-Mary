using Microsoft.Extensions.FileSystemGlobbing;

namespace StMary.Models.AdmissionForm
{
    public class AdmissionFormView
    {
        public int AdmissionFormId { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string EmergencyContact { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int AuthorId { get; set; }
        public string AuthorEmail { get; set; }
        public int PupilId { get; set; }
        public string PupilSurname { get; set; }
        public string PupilName { get; set; }
        public DateTime? PupilBirthDate { get; set; }
        public string PupilBirthPlace { get; set; }
        public string PupilReligon { get; set; }
        public string PupilMotherTounge { get; set; }
        public string PupilLastSchool { get; set; }
        public bool PupilNewAdmission { get; set; }
		public int PupilAdmissionFormId { get; set; }
        public int FatherId { get; set; }
        public string FatherSurname { get; set; }
        public string FatherName { get; set; }
        public int FatherAge { get; set; }
        public string FatherQualification { get; set; }
        public string FatherMobile { get; set; }
        public string FatherOccupation { get; set; }
        public int FatherMonthlyIncome { get; set; }
        public int MotherId { get; set; }
        public string MotherSurname { get; set; }
        public string MotherName { get; set; }
        public int MotherAge { get; set; }
        public string MotherQualification { get; set; }
        public string MotherMobile { get; set; }
        public string MotherOccupation { get; set; }
        public int MotherMonthlyIncome { get; set; }
    }
}
