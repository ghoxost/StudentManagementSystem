using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace StudentManagementSystem
{
    /// <summary>
    /// Implements file-based storage using JSON format
    /// </summary>
    public class FileStorage : IDataStorage
    {
        private readonly string filePath;
        private List<Student> students;

        /// <summary>
        /// Constructor initializes file storage
        /// </summary>
        /// <param name="fileName">Name of the JSON file to store data (default: students.json)</param>
        public FileStorage(string fileName = "students.json")
        {
            // Get the application's directory
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            filePath = Path.Combine(appDirectory, fileName);

            // Load existing data or create new file
            LoadFromFile();
        }

        /// <summary>
        /// Loads student data from JSON file
        /// </summary>
        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    students = JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
                }
                else
                {
                    students = new List<Student>();
                    SaveToFile(); // Create the file
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading data from file: {ex.Message}");
            }
        }

        /// <summary>
        /// Saves student data to JSON file
        /// </summary>
        private void SaveToFile()
        {
            try
            {
                string json = JsonConvert.SerializeObject(students, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving data to file: {ex.Message}");
            }
        }

        /// <summary>
        /// Converts list of students to DataTable
        /// </summary>
        private DataTable ConvertToDataTable(List<Student> studentList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("first_name", typeof(string));
            dt.Columns.Add("last_name", typeof(string));
            dt.Columns.Add("birthdate", typeof(DateTime));
            dt.Columns.Add("email", typeof(string));
            dt.Columns.Add("address", typeof(string));

            foreach (var student in studentList)
            {
                dt.Rows.Add(student.Id, student.FirstName, student.LastName,
                    student.Birthdate, student.Email, student.Address);
            }

            return dt;
        }

        /// <summary>
        /// Gets the next available ID for a new student
        /// </summary>
        private int GetNextId()
        {
            return students.Count > 0 ? students.Max(s => s.Id) + 1 : 1;
        }

        /// <summary>
        /// Retrieves all students from file storage
        /// </summary>
        public DataTable GetAllStudents()
        {
            LoadFromFile(); // Refresh data from file
            return ConvertToDataTable(students);
        }

        /// <summary>
        /// Searches for students by name
        /// </summary>
        public DataTable SearchStudents(string searchTerm)
        {
            LoadFromFile(); // Refresh data from file

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return ConvertToDataTable(students);
            }

            var results = students.Where(s =>
                s.FirstName.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                s.LastName.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            return ConvertToDataTable(results);
        }

        /// <summary>
        /// Inserts a new student into file storage
        /// </summary>
        public bool InsertStudent(Student student)
        {
            try
            {
                LoadFromFile(); // Refresh data from file

                // Assign new ID
                student.Id = GetNextId();

                // Add to list
                students.Add(student);

                // Save to file
                SaveToFile();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates an existing student's information
        /// </summary>
        public bool UpdateStudent(Student student)
        {
            try
            {
                LoadFromFile(); // Refresh data from file

                // Find existing student
                var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);

                if (existingStudent == null)
                {
                    return false;
                }

                // Update properties
                existingStudent.FirstName = student.FirstName;
                existingStudent.LastName = student.LastName;
                existingStudent.Birthdate = student.Birthdate;
                existingStudent.Email = student.Email;
                existingStudent.Address = student.Address;

                // Save to file
                SaveToFile();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Deletes a student from file storage
        /// </summary>
        public bool DeleteStudent(int id)
        {
            try
            {
                LoadFromFile(); // Refresh data from file

                // Find and remove student
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    return false;
                }

                students.Remove(student);

                // Save to file
                SaveToFile();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tests if file storage is accessible
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                // Try to read from file
                LoadFromFile();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}