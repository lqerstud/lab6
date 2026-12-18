#nullable disable
using System.Collections.Generic;
using BusinessLayer;

namespace DataAccessLayer
{
    public class EmrDao : IEmrDao
    {
        private static Dictionary<int, ElectronicMedicalRecord> _database = new Dictionary<int, ElectronicMedicalRecord>();

        public void Create(ElectronicMedicalRecord emr) { _database[emr.PatientId] = emr; }
        public ElectronicMedicalRecord GetByPatientId(int patientId) { return _database.ContainsKey(patientId) ? _database[patientId] : null; }
        public void Update(ElectronicMedicalRecord emr) { _database[emr.PatientId] = emr; }
    }
}