#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using BusinessLayer;
using ServiceLayer;

namespace LAB_6
{
    public class MainForm : Form
    {
        private HospitalService _service = new HospitalService();

        // Вкладка 1: Приемное отделение
        private TextBox txtName, txtAge, txtDiagnosis;
        private ComboBox cmbDepartment;
        private Button btnAdmit;

        // Вкладка 2: Работа с ЭМК
        private ComboBox cmbPatients;
        private DataGridView dgvPrescriptions;
        private ComboBox cmbPrescriptionType, cmbExecutorRole;
        private TextBox txtPrescriptionDesc, txtPrescriptionDetails;
        private Button btnAddPrescription, btnExecute;
        private TextBox txtStatus;

        // Вкладка 3: Выписка
        private Button btnDischarge;
        private TextBox txtSummary;

        public MainForm()
        {
            this.Text = "Больница - Электронная система";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabControl = new TabControl { Dock = DockStyle.Fill };

            // --- ВКЛАДКА 1: Приемное отделение ---
            TabPage tabAdmission = new TabPage("Приемное отделение");
            tabAdmission.BackColor = Color.LightGray;

            Label lblName = new Label { Text = "ФИО Пациента:", Location = new Point(30, 30), AutoSize = true };
            txtName = new TextBox { Location = new Point(150, 27), Width = 200 };

            Label lblAge = new Label { Text = "Возраст:", Location = new Point(30, 70), AutoSize = true };
            txtAge = new TextBox { Location = new Point(150, 67), Width = 50 };

            Label lblDiag = new Label { Text = "Диагноз при поступлении:", Location = new Point(30, 110), AutoSize = true };
            txtDiagnosis = new TextBox { Location = new Point(180, 107), Width = 300 };

            Label lblDept = new Label { Text = "Отделение:", Location = new Point(30, 150), AutoSize = true };
            cmbDepartment = new ComboBox { Location = new Point(150, 147), Width = 150 };
            cmbDepartment.Items.AddRange(new string[] { "Кардиологическое", "Хирургическое", "Неврологическое", "Терапевтическое" });
            cmbDepartment.SelectedIndex = 0;

            btnAdmit = new Button { Text = "Госпитализировать", Location = new Point(150, 200), Size = new Size(150, 40), BackColor = Color.LightGreen };
            btnAdmit.Click += BtnAdmit_Click;

            tabAdmission.Controls.AddRange(new Control[] { lblName, txtName, lblAge, txtAge, lblDiag, txtDiagnosis, lblDept, cmbDepartment, btnAdmit });

            // --- ВКЛАДКА 2: ЭМК и Назначения ---
            TabPage tabEmr = new TabPage("ЭМК и Лечение");

            Label lblSelectPatient = new Label { Text = "Выбрать пациента:", Location = new Point(20, 20), AutoSize = true };
            cmbPatients = new ComboBox { Location = new Point(150, 17), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPatients.SelectedIndexChanged += CmbPatients_SelectedIndexChanged;

            dgvPrescriptions = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(820, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            GroupBox grpAdd = new GroupBox { Text = "Новое назначение", Location = new Point(20, 270), Size = new Size(820, 120) };

            Label lblType = new Label { Text = "Тип:", Location = new Point(10, 25), AutoSize = true };
            cmbPrescriptionType = new ComboBox { Location = new Point(50, 22), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPrescriptionType.Items.AddRange(new string[] { "Медикаментозное (уколы)", "Медикаментозное (таблетки)", "Диагностическое", "Профилактическое" });
            cmbPrescriptionType.SelectedIndex = 0;

            Label lblDesc = new Label { Text = "Описание:", Location = new Point(220, 25), AutoSize = true };
            txtPrescriptionDesc = new TextBox { Location = new Point(290, 22), Width = 200 };

            Label lblDetails = new Label { Text = "Дозировка/Кол-во (дней):", Location = new Point(10, 65), AutoSize = true };
            txtPrescriptionDetails = new TextBox { Location = new Point(180, 62), Width = 100 };

            btnAddPrescription = new Button { Text = "Добавить назначение", Location = new Point(520, 20), Size = new Size(150, 30) };
            btnAddPrescription.Click += BtnAddPrescription_Click;

            grpAdd.Controls.AddRange(new Control[] { lblType, cmbPrescriptionType, lblDesc, txtPrescriptionDesc, lblDetails, txtPrescriptionDetails, btnAddPrescription });

            GroupBox grpExecute = new GroupBox { Text = "Выполнение назначений", Location = new Point(20, 400), Size = new Size(820, 80) };

            Label lblRole = new Label { Text = "Роль сотрудника:", Location = new Point(10, 25), AutoSize = true };
            cmbExecutorRole = new ComboBox { Location = new Point(120, 22), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbExecutorRole.Items.AddRange(new string[] { "Врач", "Медсестра" });
            cmbExecutorRole.SelectedIndex = 0;

            btnExecute = new Button { Text = "Выполнить выбранное", Location = new Point(260, 20), Size = new Size(180, 30), BackColor = Color.LightBlue };
            btnExecute.Click += BtnExecute_Click;

            txtStatus = new TextBox { Location = new Point(20, 490), Width = 820, ReadOnly = true, BackColor = Color.White };

            grpExecute.Controls.AddRange(new Control[] { lblRole, cmbExecutorRole, btnExecute });

            tabEmr.Controls.AddRange(new Control[] { lblSelectPatient, cmbPatients, dgvPrescriptions, grpAdd, grpExecute, txtStatus });

            // --- ВКЛАДКА 3: Выписка ---
            TabPage tabDischarge = new TabPage("Выписка пациента");

            btnDischarge = new Button { Text = "Сформировать эпикриз и выписать", Location = new Point(20, 20), Size = new Size(250, 40), BackColor = Color.Orange };
            btnDischarge.Click += BtnDischarge_Click;

            txtSummary = new TextBox { Location = new Point(20, 70), Size = new Size(820, 450), Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Font = new Font("Consolas", 10) };

            tabDischarge.Controls.AddRange(new Control[] { btnDischarge, txtSummary });

            tabControl.TabPages.Add(tabAdmission);
            tabControl.TabPages.Add(tabEmr);
            tabControl.TabPages.Add(tabDischarge);
            this.Controls.Add(tabControl);

            RefreshPatientCombo();
        }

        private void RefreshPatientCombo()
        {
            var patients = _service.GetAllPatients();
            cmbPatients.DataSource = null;
            cmbPatients.DataSource = patients;
            cmbPatients.DisplayMember = "Name";
            cmbPatients.ValueMember = "Id";
        }

        private void BtnAdmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Заполните корректно данные пациента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var patient = new Patient
            {
                Id = _service.GetAllPatients().Count + 1,
                Name = txtName.Text,
                Age = age,
                DiagnosisOnAdmission = txtDiagnosis.Text
            };

            if (_service.AdmitPatient(patient, cmbDepartment.Text))
            {
                MessageBox.Show($"Пациент {patient.Name} госпитализирован в {patient.Department}.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshPatientCombo();
                txtName.Clear(); txtAge.Clear(); txtDiagnosis.Clear();
            }
        }

        private void CmbPatients_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPatients.SelectedItem is Patient selectedPatient)
            {
                UpdatePrescriptionGrid(selectedPatient.Id);
            }
        }

        private void BtnAddPrescription_Click(object sender, EventArgs e)
        {
            if (!(cmbPatients.SelectedItem is Patient selectedPatient))
            {
                MessageBox.Show("Выберите пациента.", "Ошибка");
                return;
            }

            // Защитная проверка: выбран ли тип назначения
            if (cmbPrescriptionType.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип назначения.", "Ошибка");
                return;
            }

            Prescription presc = null;
            string type = cmbPrescriptionType.Text;

            if (type.Contains("уколы"))
            {
                presc = new MedicationPrescription { Description = txtPrescriptionDesc.Text, Type = "Инъекция", Quantity = int.TryParse(txtPrescriptionDetails.Text, out int q) ? q : 1 };
            }
            else if (type.Contains("таблетки"))
            {
                presc = new MedicationPrescription { Description = txtPrescriptionDesc.Text, Type = "Таблетки", Dosage = txtPrescriptionDetails.Text };
            }
            else if (type == "Диагностическое")
            {
                presc = new DiagnosticPrescription { Description = txtPrescriptionDesc.Text };
            }
            else
            {
                presc = new PreventivePrescription { Description = txtPrescriptionDesc.Text };
            }

            _service.AssignPrescription(selectedPatient.Id, presc);
            UpdatePrescriptionGrid(selectedPatient.Id);
            txtPrescriptionDesc.Clear(); txtPrescriptionDetails.Clear();
        }

        private void BtnExecute_Click(object sender, EventArgs e)
        {
            if (!(cmbPatients.SelectedItem is Patient selectedPatient))
            {
                MessageBox.Show("Выберите пациента.");
                return;
            }

            if (dgvPrescriptions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите назначение из таблицы.");
                return;
            }

            // Защитная проверка: существует ли колонка Id
            if (dgvPrescriptions.SelectedRows[0].Cells["Id"] == null)
            {
                MessageBox.Show("Ошибка: столбец Id не найден.");
                return;
            }

            int prescId = Convert.ToInt32(dgvPrescriptions.SelectedRows[0].Cells["Id"].Value);
            string role = cmbExecutorRole.Text;
            string executorName = role == "Врач" ? "Доктор Петров" : "Медсестра Сидорова";

            string result = _service.ExecutePrescription(selectedPatient.Id, prescId, role, executorName);
            txtStatus.Text = result;

            UpdatePrescriptionGrid(selectedPatient.Id);
        }

        private void BtnDischarge_Click(object sender, EventArgs e)
        {
            if (cmbPatients.SelectedItem is Patient selectedPatient)
            {
                string summary = _service.DischargePatient(selectedPatient.Id);
                txtSummary.Text = summary;
                MessageBox.Show("Пациент выписан. Эпикриз сформирован.", "Выписка");
            }
            else
            {
                MessageBox.Show("Выберите пациента.");
            }
        }

        private void UpdatePrescriptionGrid(int patientId)
        {
            var emr = _service.GetEmr(patientId);
            dgvPrescriptions.DataSource = null;

            if (emr != null)
            {
                dgvPrescriptions.DataSource = emr.Prescriptions;

                // Безопасное скрытие технических колонок
                if (dgvPrescriptions.Columns.Count > 0)
                {
                    if (dgvPrescriptions.Columns["Errors"] != null) dgvPrescriptions.Columns["Errors"].Visible = false;
                    if (dgvPrescriptions.Columns["Id"] != null) dgvPrescriptions.Columns["Id"].Visible = false;
                }
            }
        }
    }
}