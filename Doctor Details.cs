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

namespace Ayurvadic_Management
{
    public partial class Doctor_Details : Form
    {
        public Doctor_Details()
        {
            InitializeComponent();
        }

        private void Doctor_Details_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'doctor._Doctor' table. You can move, or remove it, as needed.
            this.doctorTableAdapter.Fill(this.doctor._Doctor);

        }

        private void delete_Click(object sender, EventArgs e)
        {
            // Check if a row is selected.
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the ID of the selected row.
                int D_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["D_ID"].Value);

                // Confirm with the user before deleting.
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    string connectionString = "Data Source=nethmina\\sqlexpress;Initial Catalog=AyurWell;Integrated Security=True;TrustServerCertificate=True";
                    string deleteQuery = "DELETE FROM Doctor WHERE D_ID = @D_ID";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            command.Parameters.AddWithValue("@D_ID", D_ID);

                            try
                            {
                                connection.Open();
                                command.ExecuteNonQuery();

                                MessageBox.Show("Record deleted successfully!");
                                // Refresh the DataGridView to show the updated data.
                                // You will need to call a method that reloads your data from the database.
                                // For example, LoadDataIntoDataGridView();
                                LoadDataIntoDataGridView();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("An error occurred: " + ex.Message);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        // This method needs to be implemented to refresh your data after deletion.
        private void LoadDataIntoDataGridView()
        {
            // Your code to fetch data from the database and bind it to the DataGridView.
            // This could be using a SqlDataAdapter and a DataTable.
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
