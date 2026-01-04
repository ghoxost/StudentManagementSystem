using System;
using System.Data;
using Npgsql;

namespace StudentManagementSystem
{
    /// <summary>
    /// Implements database storage using PostgreSQL
    /// </summary>
    public class DatabaseStorage : IDataStorage
    {
        private readonly string connectionString;

        /// <summary>
        /// Constructor initializes database connection
        /// </summary>
        /// <param name="connString">PostgreSQL connection string</param>
        public DatabaseStorage(string connString)
        {
            connectionString = connString;
        }

        /// <summary>
        /// Retrieves all students from database
        /// </summary>
        public DataTable GetAllStudents()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM student ORDER BY id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while retrieving students: {ex.Message}");
            }
        }

        /// <summary>
        /// Searches for students by name in database
        /// </summary>
        public DataTable SearchStudents(string searchTerm)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM student WHERE first_name ILIKE @search OR last_name ILIKE @search ORDER BY id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while searching students: {ex.Message}");
            }
        }

        /// <summary>
        /// Inserts a new student into database
        /// </summary>
        public bool InsertStudent(Student student)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO student (first_name, last_name, birthdate, email, address) 
                                   VALUES (@firstName, @lastName, @birthdate, @email, @address)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@birthdate", student.Birthdate);
                        cmd.Parameters.AddWithValue("@email", student.Email);
                        cmd.Parameters.AddWithValue("@address", student.Address ?? "");

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while inserting student: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing student's information in database
        /// </summary>
        public bool UpdateStudent(Student student)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE student 
                                   SET first_name = @firstName, 
                                       last_name = @lastName, 
                                       birthdate = @birthdate, 
                                       email = @email, 
                                       address = @address 
                                   WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", student.Id);
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@birthdate", student.Birthdate);
                        cmd.Parameters.AddWithValue("@email", student.Email);
                        cmd.Parameters.AddWithValue("@address", student.Address ?? "");

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while updating student: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a student from database
        /// </summary>
        public bool DeleteStudent(int id)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM student WHERE id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while deleting student: {ex.Message}");
            }
        }

        /// <summary>
        /// Tests database connection
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}