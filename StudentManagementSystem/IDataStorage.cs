using System;
using System.Collections.Generic;
using System.Data;

namespace StudentManagementSystem
{
    /// <summary>
    /// Interface defining data storage operations for student management
    /// Both file-based and database storage classes will implement this interface
    /// </summary>
    public interface IDataStorage
    {
        /// <summary>
        /// Retrieves all students from storage
        /// </summary>
        /// <returns>DataTable containing all student records</returns>
        DataTable GetAllStudents();

        /// <summary>
        /// Searches for students by name (first or last name)
        /// </summary>
        /// <param name="searchTerm">Search term to match against names</param>
        /// <returns>DataTable containing matching student records</returns>
        DataTable SearchStudents(string searchTerm);

        /// <summary>
        /// Inserts a new student into storage
        /// </summary>
        /// <param name="student">Student object to insert</param>
        /// <returns>True if insertion successful, false otherwise</returns>
        bool InsertStudent(Student student);

        /// <summary>
        /// Updates an existing student's information
        /// </summary>
        /// <param name="student">Student object with updated information</param>
        /// <returns>True if update successful, false otherwise</returns>
        bool UpdateStudent(Student student);

        /// <summary>
        /// Deletes a student from storage
        /// </summary>
        /// <param name="id">ID of the student to delete</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        bool DeleteStudent(int id);

        /// <summary>
        /// Tests if the storage connection is working
        /// </summary>
        /// <returns>True if connection successful, false otherwise</returns>
        bool TestConnection();
    }
}