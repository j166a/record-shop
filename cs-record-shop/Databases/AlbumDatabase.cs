using Microsoft.Data.Sqlite;
using System;

namespace cs_record_shop.Databases
{
    public class AlbumDatabase
    {
        const string connectionString = "Data Source=InMemorySample;Mode=Memory;Cache=Shared";


        public void CreateAlbumTable()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var createCommand = connection.CreateCommand();
            createCommand.CommandText =
                """
                CREATE TABLE data (
                
                    value TEXT
                )
                """;

            createCommand.ExecuteNonQuery();
            
        }
    }
}
