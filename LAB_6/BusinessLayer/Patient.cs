#nullable disable
using System;

namespace BusinessLayer
{
    public class Patient : BusinessObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string DiagnosisOnAdmission { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string Department { get; set; }
        public string AssignedDoctor { get; set; }

        public Patient()
        {
            AddRule(new PatientAgeRule());
        }
    }
}