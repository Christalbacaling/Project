using System.Data;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg;
using Serverside.Data;
using Serverside.Models;

namespace Serverside.Services
{
    public class StudentServices
    {
        private readonly Dbconnection _connectionString;

        public StudentServices(Dbconnection dbconnection)
        {
            _connectionString = dbconnection;
        }

        public async Task<List<Studentclass>> GetAllStudent()
        {
            var students = new List<Studentclass>();
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                // student_id fname mname lnanme gender age address
                await connection.OpenAsync();
                var sql = @"Select student_id, fname, mname, lnanme, gender, age, address From tblstudent";
                using (var command = new MySqlCommand(sql, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        students.Add(new Studentclass
                        {
                            student_id = reader.GetInt32("student_id"),
                            fname = reader.GetString("fname"),
                            mname = reader.GetString("mname"),
                            lnanme = reader.GetString("lnanme"),
                            gender = reader.GetString("gender"),
                            age = reader.GetInt32("age"),
                            address = reader.GetString("address")
                        });
                    }


                }
                return students;



            }



        }

        public async Task<bool> AddStudent(Studentclass student)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = @"INSERT INTO tblstudent (fname,mname,lnanme,gender,age,address)
                           Values (@fname,@mname,@lnanme,@gender,@age,@address)";
                using (var command = new MySqlCommand(sql, connection))
                {

                    command.Parameters.AddWithValue("@fname", student.fname);
                    command.Parameters.AddWithValue("@mname", student.mname);
                    command.Parameters.AddWithValue("@lnanme", student.lnanme);
                    command.Parameters.AddWithValue("@gender", student.gender);
                    command.Parameters.AddWithValue("@age", student.age);
                    command.Parameters.AddWithValue("@address", student.address);

                    var result = await command.ExecuteNonQueryAsync();
                    return result > 0;


                }



            }
        }

        public async Task<bool> UpdateStudent(int id, Studentclass student)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                try
                {
                    await connection.OpenAsync();
                    var sql = @"UPDATE tblstudent SET
                            fname=@fname,
                            mname=@mname,
                            lnanme=@lnanme,
                            gender=@gender,
                            age=@age,
                            address=@address
                           where student_id = @id";
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", student.student_id);
                        command.Parameters.AddWithValue("@fname", student.fname);
                        command.Parameters.AddWithValue("@mname", student.mname);
                        command.Parameters.AddWithValue("@lnanme", student.lnanme);
                        command.Parameters.AddWithValue("@gender", student.gender);
                        command.Parameters.AddWithValue("@age", student.age);
                        command.Parameters.AddWithValue("@address", student.address);

                        var result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }

                }
                catch (Exception ex)
                {

                    throw;
                }


            }
        }
        public async Task<bool> Deletestudent(int id)
        {
            using (var connection = new MySqlConnection(_connectionString.GetConnection()))
            {
                await connection.OpenAsync();
                var sql = @"DELETE FROM tblstudenet where student_id = @id";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    var result = await command.ExecuteNonQueryAsync();
                    return result > 0;
                }
            }
        }
    }
}