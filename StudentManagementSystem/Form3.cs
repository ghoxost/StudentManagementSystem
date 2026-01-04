using System;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// Form for modifying an existing student's information
    /// </summary>
    public partial class Form3 : Form
    {
        // Data storage interface (file or database)
        private IDataStorage dataStorage;

        // ID of the student being modified
        private int studentId;

        /// <summary>
        /// Constructor - receives student data to be modified
        /// </summary>
        /// <param name="storage">Data storage implementation (file or database)</param>
        /// <param name="id">Student ID</param>
        /// <param name="firstName">Student's first name</param>
        /// <param name="lastName">Student's last name</param>
        /// <param name="birthdate">Student's birthdate</param>
        /// <param name="email">Student's email</param>
        /// <param name="address">Student's address</param>
        public Form3(IDataStorage storage, int id, string firstName, string lastName,
            DateTime birthdate, string email, string address)
        {
            InitializeComponent();

            // Store data storage interface and student ID
            dataStorage = storage;
            studentId = id;

            // Populate form fields with existing student data
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            dtpBirthdate.Value = birthdate;
            txtEmail.Text = email;
            txtAddress.Text = address;
        }

        /// <summary>
        /// Save Modifications button click event - validates and updates student
        /// </summary>
        private void btnSaveModifications_Click(object sender, EventArgs e)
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
                // Create student object with updated data
                Student updatedStudent = new Student
                {
                    Id = studentId,
                    FirstName = firstName,
                    LastName = lastName,
                    Birthdate = birthdate,
                    Email = email,
                    Address = address
                };

                // Update student using the data storage interface
                bool success = dataStorage.UpdateStudent(updatedStudent);

                if (success)
                {
                    MessageBox.Show(
                        $"Student '{firstName} {lastName}' updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.Close(); // Close form after successful update
                }
                else
                {
                    MessageBox.Show(
                        "Failed to update student. The student may no longer exist.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error updating student: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Form load event - initializes form settings
        /// </summary>
        private void Form3_Load(object sender, EventArgs e)
        {
            // Set date picker constraints
            dtpBirthdate.MaxDate = DateTime.Now;
            dtpBirthdate.MinDate = DateTime.Now.AddYears(-120);

            // Set form title with student ID
            this.Text = $"Modify Student (ID: {studentId})";

            // Focus on first name field
            txtFirstName.Focus();
        }
    }
}