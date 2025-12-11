using Enggat_Crud.Datacon;
using Enggat_Crud.Interface;
using Enggat_Crud.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Enggat_Crud.Repository
{
    public class StudentRepository : IStudentRepository
    {
        public DataTable GetAll(string search = "")
        {
            DataTable dt = new DataTable();

            using (var con = Database.GetConnection())
            {
                con.Open();
                string query = @"SELECT * FROM students
                                 WHERE name LIKE @search
                                 OR program LIKE @search
                                 ORDER BY id ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public bool Add(Student s)
        {
            using (var con = Database.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO students (name, program, year_level, date_login)
                         VALUES (@name, @program, @year, @date)";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", s.Name);
                    cmd.Parameters.AddWithValue("@program", s.Program);
                    cmd.Parameters.AddWithValue("@year", s.YearLevel);
                    cmd.Parameters.AddWithValue("@date", s.DateLogin);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(Student s)
        {
            using (var con = Database.GetConnection())
            {
                con.Open();

                string query = @"UPDATE students 
                                 SET name=@name, program=@program, year_level=@year, date_login=@date
                                 WHERE id=@id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.Parameters.AddWithValue("@name", s.Name);
                    cmd.Parameters.AddWithValue("@program", s.Program);
                    cmd.Parameters.AddWithValue("@year", s.YearLevel);
                    cmd.Parameters.AddWithValue("@date", s.DateLogin);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int id)
        {
            using (var con = Database.GetConnection())
            {
                con.Open();

                string query = @"DELETE FROM students WHERE id=@id";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
