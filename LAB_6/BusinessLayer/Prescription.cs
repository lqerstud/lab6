#nullable disable
namespace BusinessLayer
{
    public abstract class Prescription : BusinessObject
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public bool IsExecuted { get; set; }
        public string ExecutedBy { get; set; }
    }
}