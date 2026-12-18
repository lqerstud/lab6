#nullable disable
using System.Collections.Generic;
using BusinessLayer;

namespace DataAccessLayer
{
    public interface IPatientDao
    {
        void Add(Patient patient);
        Patient GetById(int id);
        List<Patient> GetAll();
        void Update(Patient patient);
    }
}