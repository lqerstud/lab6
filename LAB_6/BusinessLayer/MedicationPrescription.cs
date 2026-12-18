#nullable disable
namespace BusinessLayer
{
    public class MedicationPrescription : Prescription
    {
        public string Type { get; set; }
        public int Quantity { get; set; }
        public string Dosage { get; set; }
        public int Days { get; set; }
    }
}