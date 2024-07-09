using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class MemberController
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private const string TableName = "Member";

        internal MemberController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TableName;
        }

        internal bool Insert(MemberDAO memberDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                try
                {
                    connection.Open();
                    SQLiteCommand command = connection.CreateCommand();
                    string insert = $"INSERT INTO {TableName} ({memberDAO.EmailColumnName}, {memberDAO.BoardIDColumnName}) VALUES (@Email, @BoardID)";
                    command.CommandText = insert;
                    command.Parameters.AddWithValue("@Email", memberDAO.Email);
                    command.Parameters.AddWithValue("@BoardID", memberDAO.BoardID);
                    res = command.ExecuteNonQuery();
                    Console.WriteLine($"Insert command executed. Rows affected: {res}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting member: {ex.Message}");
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
                    CommandText = $"UPDATE {TableName} SET [{attributeName}]=@{attributeName} WHERE email=@Email"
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

        internal void Delete(string email, int boardID)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(null, connection))
                {
                    command.CommandText = $"DELETE FROM {TableName} WHERE Email=@Email AND BoardID=@BoardID;";

                    SQLiteParameter emailParam = new SQLiteParameter(@"Email", email);
                    SQLiteParameter boardIDParam = new SQLiteParameter(@"BoardID", boardID);

                    command.Parameters.Add(emailParam);
                    command.Parameters.Add(boardIDParam);
                    command.Prepare();

                    command.ExecuteNonQuery();
                }
            }
        }

        internal List<MemberDAO> SelectAllMembers()
        {
            List<MemberDAO> result = new List<MemberDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"SELECT * FROM {TableName}";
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
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"DELETE FROM {TableName}"
                };
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        internal MemberDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new MemberDAO(reader.GetString(0), (int)reader.GetValue(1));
        }
    }
}
