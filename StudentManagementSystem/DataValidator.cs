using System;
using System.Text.RegularExpressions;

namespace StudentManagementSystem
{
    /// <summary>
    /// Provides validation methods for student data
    /// </summary>
    public static class DataValidator
    {
        /// <summary>
        /// Validates if a string is not null, empty, or whitespace
        /// </summary>
        /// <param name="value">The string to validate</param>
        /// <param name="fieldName">Name of the field for error message</param>
        /// <param name="errorMessage">Output error message if validation fails</param>
        /// <returns>True if valid, false otherwise</returns>
        public static bool IsNotEmpty(string value, string fieldName, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"{fieldName} cannot be empty.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if an email address has correct format
        /// </summary>
        /// <param name="email">Email address to validate</param>
        /// <param name="errorMessage">Output error message if validation fails</param>
        /// <returns>True if valid email format, false otherwise</returns>
        public static bool IsValidEmail(string email, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email cannot be empty.";
                return false;
            }

            // Email regex pattern for basic validation
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            if (!Regex.IsMatch(email, pattern))
            {
                errorMessage = "Invalid email format. Please enter a valid email address.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if a name contains only letters, spaces, hyphens, and apostrophes
        /// </summary>
        /// <param name="name">Name to validate</param>
        /// <param name="fieldName">Field name for error message</param>
        /// <param name="errorMessage">Output error message if validation fails</param>
        /// <returns>True if valid name, false otherwise</returns>
        public static bool IsValidName(string name, string fieldName, out string errorMessage)
        {
            if (!IsNotEmpty(name, fieldName, out errorMessage))
            {
                return false;
            }

            // Name can contain letters, spaces, hyphens, and apostrophes
            string pattern = @"^[a-zA-Z\s\-']+$";

            if (!Regex.IsMatch(name, pattern))
            {
                errorMessage = $"{fieldName} can only contain letters, spaces, hyphens, and apostrophes.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates if birthdate is reasonable (not in future, not too old)
        /// </summary>
        /// <param name="birthdate">Birthdate to validate</param>
        /// <param name="errorMessage">Output error message if validation fails</param>
        /// <returns>True if valid birthdate, false otherwise</returns>
        public static bool IsValidBirthdate(DateTime birthdate, out string errorMessage)
        {
            // Check if birthdate is not in the future
            if (birthdate > DateTime.Now)
            {
                errorMessage = "Birthdate cannot be in the future.";
                return false;
            }

            // Check if age is reasonable (less than 120 years old)
            if (birthdate < DateTime.Now.AddYears(-120))
            {
                errorMessage = "Birthdate is too far in the past.";
                return false;
            }

            // Check if student is at least 5 years old
            if (birthdate > DateTime.Now.AddYears(-5))
            {
                errorMessage = "Student must be at least 5 years old.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Validates all student data at once
        /// </summary>
        /// <param name="firstName">First name</param>
        /// <param name="lastName">Last name</param>
        /// <param name="birthdate">Birthdate</param>
        /// <param name="email">Email address</param>
        /// <param name="errorMessage">Output error message if validation fails</param>
        /// <returns>True if all data is valid, false otherwise</returns>
        public static bool ValidateStudentData(string firstName, string lastName, DateTime birthdate,
            string email, out string errorMessage)
        {
            // Validate first name
            if (!IsValidName(firstName, "First Name", out errorMessage))
            {
                return false;
            }

            // Validate last name
            if (!IsValidName(lastName, "Last Name", out errorMessage))
            {
                return false;
            }

            // Validate birthdate
            if (!IsValidBirthdate(birthdate, out errorMessage))
            {
                return false;
            }

            // Validate email
            if (!IsValidEmail(email, out errorMessage))
            {
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}