using StMary.Data;

namespace StMary.Models.AdmissionForm
{
    public class AdmissionForm
    {
        public int Id { get; set; }

    public DateTime? AdmissionDate { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }

    public string EmergencyContact { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public virtual MyUser CreatedByUser { get; set; }

    public virtual ICollection<Parent> Parents { get; set; } = new List<Parent>();

    public virtual Pupil Pupil { get; set; }        
    }
}
