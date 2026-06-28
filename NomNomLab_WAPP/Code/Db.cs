using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace NomNomLab_WAPP
{
    // A little helper so we don't have to write the same connection code on
    // every single page. Everything goes through here to talk to the database.
    public static class Db
    {
        public static string ConnString
        {
            get { return ConfigurationManager.ConnectionStrings["NomNomLab"].ConnectionString; }
        }

        // makes a parameter quickly (and turns null into DBNull for us)
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? System.DBNull.Value);
        }

        // run a SELECT and give back the rows in a table
        public static DataTable GetTable(string sql, params SqlParameter[] pars)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // run a SELECT that only returns one value (like a count)
        public static object GetValue(string sql, params SqlParameter[] pars)
        {
            using (SqlConnection con = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        // run an INSERT / UPDATE / DELETE, gives back how many rows changed
        public static int Run(string sql, params SqlParameter[] pars)
        {
            using (SqlConnection con = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (pars != null) cmd.Parameters.AddRange(pars);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
