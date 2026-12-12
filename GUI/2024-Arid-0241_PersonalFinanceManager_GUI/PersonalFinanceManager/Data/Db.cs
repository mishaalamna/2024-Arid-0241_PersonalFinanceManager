using System;
using System.Data;
using System.Data.SqlClient;

namespace PersonalFinanceManager.Data
{
    /// <summary>Small helper around ADO.NET. All queries use parameters (no SQL injection).</summary>
    internal static class Db
    {
        // ------------------------------------------------------------------
        // CHANGE THIS if your SQL Server instance has a different name.
        // Use the "Server name" shown in the SSMS "Connect to Server" window.
        //   Default instance  : Data Source=.
        //   SQL Express       : Data Source=.\SQLEXPRESS
        //   LocalDB           : Data Source=(localdb)\MSSQLLocalDB
        //   Named PC          : Data Source=DESKTOP-ABC123
        // ------------------------------------------------------------------
        public static string ConnectionString =
            @"Data Source=.;Initial Catalog=PersonalFinanceManager;Integrated Security=True";

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter PDate(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.Date) { Value = value.Date };
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(table);
                }
                return table;
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs a stored procedure. RAISERROR in the procedure becomes a SqlException.</summary>
        public static void ExecProc(string procName, params SqlParameter[] parameters)
        {
            using (var con = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(procName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// The tables use plain INT primary keys (not IDENTITY), so the next id is MAX + 1.
        /// Table and column names here come from code only, never from user input.
        /// </summary>
        public static int NextId(string table, string idColumn)
        {
            object v = Scalar("select isnull(max(" + idColumn + "), 0) + 1 from dbo." + table);
            return Convert.ToInt32(v);
        }
    }
}
