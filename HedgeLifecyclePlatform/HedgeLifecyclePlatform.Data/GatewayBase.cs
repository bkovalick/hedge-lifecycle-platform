using Dapper;
using log4net;
using FastMember;
using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace HedgeLifecyclePlatform.Data
{
    public abstract class GatewayBase
    {
        private readonly string _connectionString;
        private readonly ILog _systemLog = LogManager.GetLogger("GatewayBase");

        protected GatewayBase(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection ConnectionFactory()
        {
            return new SqlConnection(_connectionString);
        }

        protected int AddToDatabase(string sql, object param)
        {
            int rowCount;
            using (var connection = ConnectionFactory())
            {
                connection.Open();
                using (IDbTransaction transAction = connection.BeginTransaction())
                {
                    rowCount = connection.Execute(sql, param, transAction);
                    transAction.Commit();
                    connection.Close();
                }
            }
            return rowCount;
        }

        protected T[] GetFromDatabase<T>(string sql, object param, int? timeout = 30)
        {
            T[] data;
            using (var connection = ConnectionFactory()) 
            {
                connection.Open();
                data = connection.Query<T>(sql, param, commandTimeout: timeout).ToArray();
                connection.Close();
            }
            return data;
        }

        protected T GetSingleFromDatabase<T>(string sql, object param, int? timeout = 30)
        {
            T data;
            using (var connection = ConnectionFactory())
            {
                connection.Open();
                data = connection.QuerySingleOrDefault<T>(sql, param, commandTimeout: timeout);
                connection.Close();
            }
            return data;
        }

        protected void SaveDataBulkCopy<T>(IEnumerable<T> data, string destinationTable)
        {
            var propNames = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Select(s => s.Name)
                .ToList();

            var objectReader = ObjectReader.Create(data);
            using (var connection = ConnectionFactory()) 
            {
                connection.Open();
                using (var copy = CreateCopy(connection, destinationTable))
                {
                    propNames.ForEach(f => copy.ColumnMappings.Add(f, f));
                    _systemLog.Info("Bulk Copy in Progress");
                    try
                    {
                        copy.WriteToServer(objectReader);
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Message.Contains("Received an invalid column length from the bcp client for colid"))
                        {
                            var pattern = @"\d+";
                            var match = Regex.Match(ex.Message, pattern);
                            var index = Convert.ToInt32(match.Value) - 1;

                            var fi = typeof(SqlBulkCopy).GetField("_sortedColumnMappings",
                                BindingFlags.NonPublic | BindingFlags.Instance);
                            var sortedColumns = fi.GetValue(copy);
                            var items = (object[])sortedColumns
                                .GetType()
                                .GetField("_items", BindingFlags.NonPublic | BindingFlags.Instance)
                                .GetValue(sortedColumns);

                            var itemdata = items?[index]
                                .GetType()
                                .GetField("_metadata", BindingFlags.NonPublic | BindingFlags.Instance);
                            var metadata = itemdata?.GetValue(items?[index]);

                            var column = metadata
                                .GetType()
                                .GetField("column", BindingFlags.NonPublic | BindingFlags.Instance)
                                .GetValue(metadata);

                            var length = metadata
                                .GetType()
                                .GetField("length", BindingFlags.NonPublic | BindingFlags.Instance)
                                .GetValue(metadata);

                            throw new Exception(
                                string.Format("Column: {0} contains data with a length greater than: {1}", column,
                                length));
                        }

                        throw;
                    }
                    catch (Exception ex)
                    {
                        _systemLog.Info(ex.Message);
                        throw;
                    }
                    _systemLog.Info("Bulk Copy Complete");
                }
            }
        }

        private SqlBulkCopy CreateCopy(SqlConnection connection, string destinationTable)
        {
            return new SqlBulkCopy(connection) { DestinationTableName = destinationTable };
        }
    }
}
