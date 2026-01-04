using System;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// Form for inserting a new student into the system
    /// </summary>
    public partial class Form2 : Form
    {
        // Data storage interface (file or database)
        private IDataStorage dataStorage;

        /// <summary>
        /// Constructor - receives data storage interface from main form
        /// </summary>
        /// <param name="storage">Data storage implementation (file or database)</param>
        public Form2(IDataStorage storage)
        {
            InitializeComponent();
            dataStorage = storage;
        }

        /// <summary>
        /// Save button click event - validates and saves new student
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Get input values
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            DateTime birthdate = dtpBirthdate.Value.Date;
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            // Validate all student data
            string errorMessage;
            if (!DataValidator.ValidateStudentData(firstName, lastName, birthdate, email, out errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Additional validation: Check if address is empty (optional field, but give warning)
            if (string.IsNullOrWhiteSpace(address))
            {
                DialogResult result = MessageBox.Show(
                    "Address is empty. Do you want to continue without an address?",
                    "Address Empty",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    txtAddress.Focus();
                    return;
                }
            }

            try
            {
                // Create new student object
                Student newStudent = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Birthdate = birthdate,
                    Email = email,
                    Address = address
                };

                // Insert student using the data storage interface
                bool success = dataStorage.InsertStudent(newStudent);

                if (success)
                {
                    MessageBox.Show(
                        $"Student '{firstName} {lastName}' added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Clear form for next entry
                    ClearForm();

                    // Ask if user wants to add another student
                    DialogResult addAnother = MessageBox.Show(
                        "Do you want to add another student?",
                        "Add Another",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (addAnother == DialogResult.No)
                    {
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Failed to add student. Please try again.",
                        "Insert Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error adding student: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears all input fields in the form
        /// </summary>
        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            dtpBirthdate.Value = DateTime.Now.AddYears(-18); // Set to 18 years ago as default
            txtFirstName.Focus(); // Set focus to first field
        }

        /// <summary>
        /// Form load event - initializes default values
        /// </summary>
        private void Form2_Load(object sender, EventArgs e)
        {
            // Set default birthdate to 18 years ago (typical student age)
            dtpBirthdate.Value = DateTime.Now.AddYears(-18);

            // Set maximum date to today (can't be born in the future)
            dtpBirthdate.MaxDate = DateTime.Now;

            // Set minimum date to 120 years ago (reasonable limit)
            dtpBirthdate.MinDate = DateTime.Now.AddYears(-120);

            // Focus on first name field
            txtFirstName.Focus();
        }
    }
}