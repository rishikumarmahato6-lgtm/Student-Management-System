using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace StudentManagementSystem.Models
{
    public class StudentRepository
    {
        // Get connection string from Web.config
        private string connectionString = ConfigurationManager
                          .ConnectionStrings["StudentDB"].ConnectionString;

        // ─────────────────────────────────────────
        // 1. GET ALL STUDENTS
        // ─────────────────────────────────────────
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Students", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Course = reader["Course"].ToString(),
                        EnrollmentDate = Convert.ToDateTime(reader["EnrollmentDate"])
                    });
                }
            }
            return students;
        }

        // ─────────────────────────────────────────
        // 2. GET ONE STUDENT BY ID
        // ─────────────────────────────────────────
        public Student GetStudentById(int id)
        {
            Student student = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Students WHERE StudentId = @StudentId", con);

                // @StudentId is a parameter — prevents SQL Injection
                cmd.Parameters.AddWithValue("@StudentId", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student = new Student
                    {
                        StudentId = Convert.ToInt32(reader["StudentId"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Course = reader["Course"].ToString(),
                        EnrollmentDate = Convert.ToDateTime(reader["EnrollmentDate"])
                    };
                }
            }
            return student;
        }

        // ─────────────────────────────────────────
        // 3. ADD A NEW STUDENT
        // ─────────────────────────────────────────
        public void AddStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Students (Name, Email, Phone, Course, EnrollmentDate)
                      VALUES (@Name, @Email, @Phone, @Course, @EnrollmentDate)", con);

                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone ?? "");
                cmd.Parameters.AddWithValue("@Course", student.Course);
                cmd.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);

                con.Open();
                cmd.ExecuteNonQuery(); // No data to return — just run the query
            }
        }

        // ─────────────────────────────────────────
        // 4. UPDATE AN EXISTING STUDENT
        // ─────────────────────────────────────────
        public void UpdateStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Students
                      SET Name           = @Name,
                          Email          = @Email,
                          Phone          = @Phone,
                          Course         = @Course,
                          EnrollmentDate = @EnrollmentDate
                      WHERE StudentId = @StudentId", con);

                cmd.Parameters.AddWithValue("@StudentId", student.StudentId);
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone ?? "");
                cmd.Parameters.AddWithValue("@Course", student.Course);
                cmd.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ─────────────────────────────────────────
        // 5. DELETE A STUDENT
        // ─────────────────────────────────────────
        public void DeleteStudent(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Students WHERE StudentId = @StudentId", con);

                cmd.Parameters.AddWithValue("@StudentId", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}