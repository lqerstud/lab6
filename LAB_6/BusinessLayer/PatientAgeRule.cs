#nullable disable
namespace BusinessLayer
{
    public class PatientAgeRule : BusinessRule
    {
        public PatientAgeRule() : base("Age", "Возраст пациента должен быть больше нуля.") { }

        public override bool Validate(BusinessObject businessObject)
        {
            var patient = businessObject as Patient;
            return patient != null && patient.Age > 0;
        }
    }
}