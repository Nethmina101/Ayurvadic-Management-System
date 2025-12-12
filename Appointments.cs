using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;


namespace Ayurvadic_Management
{
    public partial class Appointments : Form
    {
        public Appointments()
        {
            InitializeComponent();
        }

        private void name_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Appointments" || openForm is Appointments)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Patient_Management Form = new Patient_Management();
            Form.Show();
        }

        private void register_Click(object sender, EventArgs e)
        {
            string ConnectionString = @"Data Source=nethmina\sqlexpress;Initial Catalog=AyurWell;Integrated Security=True;TrustServerCertificate=True";

            SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string Date = dateTimePicker1.Text;
            string Doctor = comboBox3.Text;
            string Patient_Name = textBox1.Text;
            string Treatments_Medicine = textBox2.Text;
            string Total = textBox3.Text;


            string Query = "INSERT INTO Appoinments (Date,Doctor,Patient_Name,Treatments_Medicine,Total) VALUES ('" + Date + "','" + Doctor + "', '" + Patient_Name + "','" + Treatments_Medicine + "','" + Total + "')";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Booking Confirmed");
        }

        

        private void Appointments_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Appointments" || openForm is Appointments)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Manage_Patients Form = new Manage_Patients();
            Form.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Appointments" || openForm is Appointments)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Manage_Doctors Form = new Manage_Doctors();
            Form.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            comboBox3.SelectedIndex = -1;   //Doctor
            textBox1.Clear();        // patient Name
            textBox2.Clear();   // Treatments & Medicine
            textBox3.Clear();   // Total
        }

        private void button2_Click(object sender, EventArgs e)
        {

            History Form = new History();
            Form.Show();
        }
    }
}
