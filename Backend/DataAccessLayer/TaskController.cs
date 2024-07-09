using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskController
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private const string TableName = "Task";

        internal TaskController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TableName;
        }

        internal bool Insert(TaskDAO taskDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                try
                {
                    connection.Open();
                    SQLiteCommand command = connection.CreateCommand();
                    string insert = $"INSERT INTO {TableName} ({taskDAO.TitleColumnName}, {taskDAO.DescriptionColumnName}, {taskDAO.DueDateColumnName}, {taskDAO.UserEmailAssigneeColumnName}, {taskDAO.BoardIDColumnName}, {taskDAO.CreationTimeColumnName}, {taskDAO.TaskColumnColumnName}) VALUES (@Title, @Description, @DueDate, @EmailAssignee, @BoardID, @CreationTime, @Column)";
                    command.CommandText = insert;
                    command.Parameters.AddWithValue("@Title", taskDAO.Title);
                    command.Parameters.AddWithValue("@Description", taskDAO.Description);
                    command.Parameters.AddWithValue("@DueDate", taskDAO.DueDate);
                    command.Parameters.AddWithValue("@EmailAssignee", taskDAO.EmailAssignee);
                    command.Parameters.AddWithValue("@BoardID", taskDAO.BoardID);
                    command.Parameters.AddWithValue("@CreationTime", taskDAO.CreationTime);
                    command.Parameters.AddWithValue("@Column", taskDAO.Column);
                    res = command.ExecuteNonQuery();
                    Console.WriteLine($"Insert command executed. Rows affected: {res}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting task: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
            return res > 0;
        }

        internal bool Update(int taskID, string attributeName, string attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"UPDATE {TableName} SET [{attributeName}]=@{attributeName} WHERE taskID=@taskID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@taskID", taskID));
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

        internal bool Update(int taskID, string attributeName, int attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"UPDATE {TableName} SET [{attributeName}]=@{attributeName} WHERE taskID=@taskID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@taskID", taskID));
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

        internal bool Update(int taskID, string attributeName, DateTime attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"UPDATE {TableName} SET [{attributeName}]=@{attributeName} WHERE taskID=@taskID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@taskID", taskID));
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

        internal bool Delete(int taskID)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"DELETE FROM {TableName} WHERE taskID=@taskID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter("@taskID", taskID));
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

        internal List<TaskDAO> SelectAllTasks()
        {
            List<TaskDAO> result = new List<TaskDAO>();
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

        internal TaskDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new TaskDAO((int)reader.GetValue(0), reader.GetString(1), reader.GetString(2), reader.GetDateTime(3), reader.GetString(4), (int)reader.GetValue(5), (int)reader.GetValue(6), reader.GetDateTime(7));
        }
    }
}
