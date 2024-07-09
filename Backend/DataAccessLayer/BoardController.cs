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
    internal class BoardController
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private const string TableName = "Board";
        internal BoardController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TableName;
        }
        internal bool Insert(BoardDAO boardDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                try
                {
                    connection.Open();
                    SQLiteCommand command = connection.CreateCommand();
                    string insert = $"INSERT INTO {TableName} ({boardDAO.BoardNameColumnName}, {boardDAO.BoardBacklogLimitColumnName},{boardDAO.BoardInProgressLimitColumnName}, {boardDAO.BoardDoneLimitColumnName}, {boardDAO.BoardOwnerColumnName}, {boardDAO.TasksJsonColumnName} ) VALUES (@Name, @BacklogLimit, @InProgressLimit, @DoneLimit, @Owner, @TasksJson)";
                    command.CommandText = insert;
                    command.Parameters.AddWithValue("@Name", boardDAO.Name);
                    command.Parameters.AddWithValue("@BacklogLimit", boardDAO.BacklogLimit);
                    command.Parameters.AddWithValue("@InProgressLimit", boardDAO.InProgressLimit);
                    command.Parameters.AddWithValue("@DoneLimit", boardDAO.DoneLimit);
                    command.Parameters.AddWithValue("@Owner", boardDAO.Owner);
                    command.Parameters.AddWithValue("@TasksJson", boardDAO.TasksJson);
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

        internal bool Update(int boardID, string attributeName, string attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {TableName} set [{attributeName}]=@{attributeName} where boardID=@boardID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@boardID", boardID));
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

        internal bool Update(int boardID, string attributeName, int attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {TableName} set [{attributeName}]=@{attributeName} where boardID=@boardID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    command.Parameters.Add(new SQLiteParameter("@boardID", boardID));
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

        internal bool Delete(int boardID)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"DELETE FROM {TableName} WHERE boardID=@boardID"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter("@boardID", boardID));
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


        internal List<BoardDAO> SelectAllBoards()
        {
            List<BoardDAO> result = new List<BoardDAO>();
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

        internal BoardDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new BoardDAO(reader.GetString(0), (int)reader.GetValue(1), (int)reader.GetValue(2), (int)reader.GetValue(3), (int)reader.GetValue(4), reader.GetString(5), reader.GetString(6));
        }
    }
}