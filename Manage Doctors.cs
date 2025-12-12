using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ayurvadic_Management
{
    public partial class Manage_Doctors : Form
    {
        public Manage_Doctors()
        {
            InitializeComponent();
        }

        private void Manage_Doctors_Load(object sender, EventArgs e)
        {

        }

        private void Preg_Click(object sender, EventArgs e)
        {
            // Close the previous form 
            foreach (Form openForm in Application.OpenForms)
            {
                
                if (openForm.Name == "Manage Doctors" || openForm is Manage_Doctors)
                {
                    openForm.Close();
                    break; 
                }
            }

         
            Patient_Management Form = new Patient_Management();
            Form.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            // Close the previous form 
            foreach (Form openForm in Application.OpenForms)
            {
                
                if (openForm.Name == "Manage Doctors" || openForm is Manage_Doctors)
                {
                    openForm.Close();
                    break; 
                }
            }

            
            Manage_Patients Form = new Manage_Patients();
            Form.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Manage Doctors" || openForm is Manage_Doctors)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Appointments Form = new Appointments();
            Form.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();   // Name
            maskedTextBox2.Clear();  //age
            maskedTextBox1.Clear();   // Phone Number
            comboBox1.SelectedIndex = -1; // Specialization 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ConnectionString = @"Data Source=nethmina\sqlexpress;Initial Catalog=AyurWell;Integrated Security=True;TrustServerCertificate=True";

            SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string Name = textBox1.Text;
            string Age = maskedTextBox2.Text;
            string Phone_Number = maskedTextBox1.Text;
            string Specialization = comboBox1.Text;

            string Query = "INSERT INTO Doctor (Name,Age,Phone_Number,Specialization) VALUES ('" + Name + "','" + Age + "','" + Phone_Number + "','"+Specialization+"')";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Doctor Registered Successfully");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Doctor_Details Form = new Doctor_Details();
            Form.Show();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
