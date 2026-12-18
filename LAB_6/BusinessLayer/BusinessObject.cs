#nullable disable
using System.Collections.Generic;
using System.ComponentModel; 

namespace BusinessLayer
{
    public abstract class BusinessObject
    {
        private List<BusinessRule> rules = new List<BusinessRule>();
        private List<string> errors = new List<string>();

        
        [Browsable(false)]
        public List<string> Errors { get { return errors; } }

        protected void AddRule(BusinessRule rule)
        {
            rules.Add(rule);
        }

        public bool IsValid()
        {
            errors.Clear();
            foreach (var rule in rules)
            {
                if (!rule.Validate(this))
                    errors.Add(rule.Error);
            }
            return errors.Count == 0;
        }
    }
}