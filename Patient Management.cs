using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Ayurvadic_Management
{
    public partial class Patient_Management : Form
    {
        public Patient_Management()
        {
            InitializeComponent();
        }

        private void name_Click(object sender, EventArgs e)
        {
            
        }
        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void nic_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void nic_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control characters like Backspace, so the user can make corrections.
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            var textBox = sender as TextBox;
            string currentText = textBox.Text;
            char inputChar = e.KeyChar;

            // --- Validation Logic for Sri Lankan NIC ---

            // 1. Block input if the maximum length is already reached.
            // (10 for old format like "123456789V", or 12 for new format)
            if (currentText.Length >= 12 ||
               (currentText.Length >= 10 && (currentText.EndsWith("V", StringComparison.OrdinalIgnoreCase)  )))
            {
                e.Handled = true; // Stop the character from being entered
                return;
            }

            // 2. For the first 9 characters, only allow digits.
            if (currentText.Length < 9)
            {
                if (!char.IsDigit(inputChar))
                {
                    e.Handled = true; // It's not a digit, so block it.
                }
            }
            
            else if (currentText.Length == 9)
            {
                if (!char.IsDigit(inputChar) && !(inputChar == 'V' || inputChar == 'v' ))
                {
                    e.Handled = true; 
                }
            }
            // 4. For the 11th and 12th characters, only allow digits (for new format).
            else
            {
                if (!char.IsDigit(inputChar))
                {
                    e.Handled = true; // It's not a digit, so block it.
                }
            }
        }

        private void register_Click(object sender, EventArgs e)
        {
            string ConnectionString = @"Data Source=nethmina\sqlexpress;Initial Catalog=AyurWell;Integrated Security=True;TrustServerCertificate=True";

            SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();

            string Name = textBox1.Text;
            string Age = age.Text;
            string Nic = nic.Text;
            string Gender = gender.Text;
            string BloodGroup = comboBox2.Text;
            string Phone_Number = maskedTextBox1.Text;

            string Query = "INSERT INTO Patient_Register (Name,Age,Nic,Gender,BloodGroup,Phone_Number) VALUES ('"+Name+"','"+Age+"', '"+Nic+"','"+Gender+"','"+BloodGroup+ "', '"+Phone_Number+"')";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Patient Registered Successfully");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Patient Managment" || openForm is Patient_Management)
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
                if (openForm.Name == "Patient Management" || openForm is Patient_Management)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Manage_Doctors Form = new Manage_Doctors();
            Form.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            // Close the previous form (Patient Registration) if it is open
            foreach (Form openForm in Application.OpenForms)
            {
                // Check if the form's name or type is "PatientRegistrationForm"
                if (openForm.Name == "Patient Management" || openForm is Patient_Management)
                {
                    openForm.Close();
                    break; // Exit the loop after closing the form
                }
            }

            // Now, open the Appointments form
            Manage_Patients Form = new Manage_Patients();
            Form.Show();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();   // Name
            nic.Clear();        // NIC
            gender.SelectedIndex = -1;     // Gender
            comboBox2.SelectedIndex = -1; // BloodGroup (reset selection)
            maskedTextBox1.Clear();   // Phone Number

        }

        private void age_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
