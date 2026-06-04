using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ClothShop_ManagementSys
{
    
    public static class DataAccess
    {
        private static readonly string _connString =
            ConfigurationManager.ConnectionStrings["ClothShopDB"]?.ConnectionString
            ?? throw new InvalidOperationException(
                "Connection string 'ClothShopDB' is missing in App.config.");

        // Run a SELECT and return results as a DataTable
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var conn    = new SqlConnection(_connString))
            using (var cmd     = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (parameters?.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // Run INSERT / UPDATE / DELETE — returns rows affected
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                if (parameters?.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Run a scalar query (COUNT, MAX, SCOPE_IDENTITY, etc.)
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd  = new SqlCommand(sql, conn))
            {
                if (parameters?.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static SqlCommand StoredProcedure(string procName, params SqlParameter[] parameters)
        {
            var conn = new SqlConnection(_connString);
            var cmd  = new SqlCommand(procName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters?.Length > 0)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            cmd.ExecuteNonQuery();
            // Caller is responsible for reading output params; conn/cmd disposed by caller.
            return cmd;
        }

        // Returns an open connection for use in transactions (OrderManagement, etc.)
        public static SqlConnection NewConnection()
        {
            return new SqlConnection(_connString);
        }
    }
}
