using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ayurvadic_Management
{
    public partial class Manage_Patients : Form
    {
        public Manage_Patients()
        {
            InitializeComponent();
        }

        private void Preg_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Manage Doctors" || openForm is Manage_Patients)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Patient_Management Form = new Patient_Management();
            Form.Show();
        }

        private void Manage_Patients_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'patient.Patient_Register' table. You can move, or remove it, as needed.
            this.patient_RegisterTableAdapter1.Fill(this.patient.Patient_Register);
            // TODO: This line of code loads data into the 'ayurWellDataSet.Patient_Register' table. You can move, or remove it, as needed.
            this.patient_RegisterTableAdapter.Fill(this.ayurWellDataSet.Patient_Register);

        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Manage Patient" || openForm is Manage_Patients)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Appointments Form = new Appointments();
            Form.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Manage Patients" || openForm is Manage_Patients)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Manage_Doctors Form = new Manage_Doctors();
            Form.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
