#nullable disable
using System.Collections.Generic;

namespace BusinessLayer
{
    public class ElectronicMedicalRecord : BusinessObject
    {
        public int PatientId { get; set; }
        public List<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}