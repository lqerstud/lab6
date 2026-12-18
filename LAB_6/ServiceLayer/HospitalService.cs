#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer;
using DataAccessLayer;

namespace ServiceLayer
{
    public class HospitalService
    {
        private readonly IPatientDao _patientDao = new PatientDao();
        private readonly IEmrDao _emrDao = new EmrDao();

        public List<Patient> GetAllPatients()
        {
            return _patientDao.GetAll();
        }

        public ElectronicMedicalRecord GetEmr(int patientId)
        {
            return _emrDao.GetByPatientId(patientId);
        }

        public bool AdmitPatient(Patient patient, string department)
        {
            if (!patient.IsValid())
            {
                System.Windows.Forms.MessageBox.Show("Ошибка валидации: " + string.Join(", ", patient.Errors));
                return false;
            }

            patient.AdmissionDate = DateTime.Now;
            patient.Department = department;
            _patientDao.Add(patient);

            var emr = new ElectronicMedicalRecord { PatientId = patient.Id };
            _emrDao.Create(emr);

            return true;
        }

        public void AssignPrescription(int patientId, Prescription prescription)
        {
            var emr = _emrDao.GetByPatientId(patientId);
            if (emr != null)
            {
                prescription.Id = emr.Prescriptions.Count + 1;
                emr.Prescriptions.Add(prescription);
                _emrDao.Update(emr);
            }
        }

        public string ExecutePrescription(int patientId, int prescriptionId, string executorRole, string executorName)
        {
            var emr = _emrDao.GetByPatientId(patientId);
            if (emr == null) return "ЭМК не найдена.";

            var prescription = emr.Prescriptions.FirstOrDefault(p => p.Id == prescriptionId);
            if (prescription == null) return "Назначение не найдено.";
            if (prescription.IsExecuted) return "Назначение уже выполнено.";

            if (prescription is MedicationPrescription && executorRole != "Медсестра")
            {
                return "Ошибка: Медикаментозные назначения выполняет только медсестра!";
            }
            if ((prescription is DiagnosticPrescription || prescription is PreventivePrescription) && executorRole != "Врач")
            {
                return "Ошибка: Диагностические/профилактические назначения выполняет только врач!";
            }

            prescription.IsExecuted = true;
            prescription.ExecutedBy = executorName;
            _emrDao.Update(emr);

            return $"Успешно: Назначение '{prescription.Description}' выполнено ({executorName}).";
        }

        public string DischargePatient(int patientId)
        {
            var patient = _patientDao.GetById(patientId);
            var emr = _emrDao.GetByPatientId(patientId);

            if (patient == null || emr == null) return "Пациент не найден.";

            patient.DischargeDate = DateTime.Now;
            _patientDao.Update(patient);

            string summary = $"--- ВЫПИСНОЙ ЭПИКРИЗ ---\r\n";
            summary += $"Пациент: {patient.Name}, Возраст: {patient.Age}\r\n";
            summary += $"Диагноз при поступлении: {patient.DiagnosisOnAdmission}\r\n";
            summary += $"Период пребывания: {patient.AdmissionDate.ToShortDateString()} - {patient.DischargeDate.Value.ToShortDateString()}\r\n";
            summary += $"Отделение: {patient.Department}\r\n";
            summary += "Выполненные назначения:\r\n";

            var executed = emr.Prescriptions.Where(p => p.IsExecuted).ToList();
            if (!executed.Any()) summary += " - Нет выполненных назначений.\r\n";

            foreach (var p in executed)
            {
                summary += $" - [{p.GetType().Name}] {p.Description} (Выполнил: {p.ExecutedBy})\r\n";
            }
            summary += "-------------------------";

            return summary;
        }
    }
}