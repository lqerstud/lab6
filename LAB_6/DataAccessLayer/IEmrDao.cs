#nullable disable
using BusinessLayer;

namespace DataAccessLayer
{
    public interface IEmrDao
    {
        void Create(ElectronicMedicalRecord emr);
        ElectronicMedicalRecord GetByPatientId(int patientId);
        void Update(ElectronicMedicalRecord emr);
    }
}