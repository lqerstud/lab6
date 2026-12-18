#nullable disable
namespace BusinessLayer
{
    public abstract class BusinessRule
    {
        public string Property { get; set; }
        public string Error { get; set; }

        public BusinessRule(string property, string error)
        {
            Property = property;
            Error = error;
        }

        public abstract bool Validate(BusinessObject businessObject);
    }
}