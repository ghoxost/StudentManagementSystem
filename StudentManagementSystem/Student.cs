using System;

namespace StudentManagementSystem
{
    /// <summary>
    /// Represents a student entity with all relevant information
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Unique identifier for the student
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Student's first name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Student's last name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Student's date of birth
        /// </summary>
        public DateTime Birthdate { get; set; }

        /// <summary>
        /// Student's email address
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Student's residential address
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Student()
        {
        }

        /// <summary>
        /// Constructor with parameters
        /// </summary>
        public Student(int id, string firstName, string lastName, DateTime birthdate, string email, string address)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Birthdate = birthdate;
            Email = email;
            Address = address;
        }
    }
}