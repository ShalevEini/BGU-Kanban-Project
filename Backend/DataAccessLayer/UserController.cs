using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.CodeDom.Compiler;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserController
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private const string TableName = "User";
        internal UserController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TableName;
        }
        internal bool Insert(UserDAO userDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                try
                {
                    connection.Open();
                    SQLiteCommand command = connection.CreateCommand();
                    string insert = $"INSERT INTO {TableName} ({userDAO.UserEmailColumnName}, {userDAO.UserPasswordColumnName}) VALUES (@Email, @Password)";
                    command.CommandText = insert;
                    command.Parameters.AddWithValue("@Email", userDAO.Email);
                    command.Parameters.AddWithValue("@Password", userDAO.Password);
                    res = command.ExecuteNonQuery();
                    Console.WriteLine($"Insert command executed. Rows affected: {res}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting user: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
            return res > 0;
        }

        internal bool Update(string email, string attributeName, string attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {TableName} set [{attributeName}]=@{attributeName} where Email=@Email"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@Email", email));
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        internal bool Delete(string email)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"DELETE FROM {TableName} WHERE Email=@Email"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter("@Email", email));
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        internal List<UserDAO> SelectAllUsers()
        {
            List<UserDAO> result = new List<UserDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"select * from {TableName}";
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        result.Add(ConvertReaderToObject(dataReader));
                    }
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                }
            }
            return result;

        }

        internal void DeleteData()
        {
            List<UserDAO> result = new List<UserDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"DELETE FROM {TableName}";
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        result.Add(ConvertReaderToObject(dataReader));
                    }
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                }
            }

        }

        internal UserDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new UserDAO(reader.GetString(0), reader.GetString(1));
        }
    }
}
