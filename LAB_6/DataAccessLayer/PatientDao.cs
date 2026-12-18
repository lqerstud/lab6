#nullable disable
using System.Collections.Generic;
using System.Linq;
using BusinessLayer;

namespace DataAccessLayer
{
    public class PatientDao : IPatientDao
    {
        private static Dictionary<int, Patient> _database = new Dictionary<int, Patient>();

        public void Add(Patient patient) { _database[patient.Id] = patient; }
        public Patient GetById(int id) { return _database.ContainsKey(id) ? _database[id] : null; }
        public List<Patient> GetAll() { return _database.Values.ToList(); }
        public void Update(Patient patient) { _database[patient.Id] = patient; }
    }
}