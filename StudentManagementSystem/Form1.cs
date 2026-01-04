using System;
using System.Data;
using System.Windows.Forms;
using System.Configuration;
using Npgsql;

namespace StudentManagementSystem
{
    /// <summary>
    /// Main form for the Student Management System
    /// Displays student list and provides CRUD operations
    /// </summary>
    public partial class Form1 : Form
    {
        // Data storage interface - can be either file or database storage
        private IDataStorage dataStorage;

        // Connection string for PostgreSQL database (from app.config)
        private string connectionString = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;

        /// <summary>
        /// Form constructor
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Initialize with database storage by default
            dataStorage = new DatabaseStorage(connectionString);
        }

        /// <summary>
        /// Form load event - displays storage selection dialog and loads initial data
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            ShowStorageSelectionDialog();
            LoadData();
        }

        /// <summary>
        /// Displays a dialog for user to select storage type (File or Database)
        /// </summary>
        private void ShowStorageSelectionDialog()
        {
            Form storageDialog = new Form
            {
                Text = "Select Storage Type",
                Width = 400,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblInfo = new Label
            {
                Text = "Please select the storage method for student data:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            RadioButton rbFile = new RadioButton
            {
                Text = "File-based Storage (JSON)",
                Location = new System.Drawing.Point(40, 60),
                AutoSize = true,
                Checked = false
            };

            RadioButton rbDatabase = new RadioButton
            {
                Text = "PostgreSQL Database",
                Location = new System.Drawing.Point(40, 90),
                AutoSize = true,
                Checked = true
            };

            Button btnOk = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(150, 120),
                Width = 80
            };

            storageDialog.Controls.AddRange(new Control[] { lblInfo, rbFile, rbDatabase, btnOk });
            storageDialog.AcceptButton = btnOk;

            if (storageDialog.ShowDialog() == DialogResult.OK)
            {
                if (rbFile.Checked)
                {
                    dataStorage = new FileStorage();
                    this.Text = "Student Management System - File Storage";

                    if (!dataStorage.TestConnection())
                    {
                        MessageBox.Show("Error: Cannot access file storage. Please check permissions.",
                            "Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    dataStorage = new DatabaseStorage(connectionString);
                    this.Text = "Student Management System - Database Storage";

                    if (!dataStorage.TestConnection())
                    {
                        MessageBox.Show("Error: Cannot connect to database. Please check:\n" +
                            "1. PostgreSQL is running\n" +
                            "2. Database credentials are correct\n" +
                            "3. 'student' table exists in the database",
                            "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Loads all student data into the DataGridView
        /// </summary>
        private void LoadData()
        {
            try
            {
                DataTable dt = dataStorage.GetAllStudents();
                dataGridView1.DataSource = dt;
                this.Text = $"Student Management System - {dataStorage.GetType().Name} ({dt.Rows.Count} students)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}",
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    MessageBox.Show("Please enter a search term.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    return;
                }

                DataTable dt = dataStorage.SearchStudents(searchTerm);
                dataGridView1.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"No students found matching '{searchTerm}'.",
                        "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Found {dt.Rows.Count} student(s) matching '{searchTerm}'.",
                        "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching: {ex.Message}", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Form2 insertForm = new Form2(dataStorage);
                insertForm.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening insert form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to modify.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                int id = Convert.ToInt32(row.Cells["id"].Value);
                string firstName = row.Cells["first_name"].Value.ToString();
                string lastName = row.Cells["last_name"].Value.ToString();
                DateTime birthdate = Convert.ToDateTime(row.Cells["birthdate"].Value);
                string email = row.Cells["email"].Value.ToString();
                string address = row.Cells["address"].Value?.ToString() ?? "";

                Form3 modifyForm = new Form3(dataStorage, id, firstName, lastName, birthdate, email, address);
                modifyForm.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening modify form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                string firstName = dataGridView1.SelectedRows[0].Cells["first_name"].Value.ToString();
                string lastName = dataGridView1.SelectedRows[0].Cells["last_name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the student:\n\n{firstName} {lastName}\n\nThis action cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool success = dataStorage.DeleteStudent(id);

                    if (success)
                    {
                        MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete student. The student may not exist.",
                            "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting student: {ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                txtSearch.Clear();
                MessageBox.Show("Data refreshed successfully!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Currently unused
        }
    }
}
