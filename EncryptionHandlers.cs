using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace EncryptionHandlers
{
    public class EncryptionHandlers
    {
        public static Int32 SaveKeyRecord(string p_inkey, string p_inpassword, string p_username, string debug, string connection_string)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                Int32 p_id;
                conn.ConnectionString = connection_string;
                conn.Open();
                try
                {
                    string sqlStr = "";
                    using (SqlCommand command = new SqlCommand(sqlStr, conn))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "reports.dbo.SaveKeyRecord";
                        command.Parameters.Add("@p_inkey", System.Data.SqlDbType.VarChar, 128).Value = p_inkey;
                        command.Parameters.Add("@p_inpassword", System.Data.SqlDbType.VarChar, 128).Value = p_inpassword;
                        command.Parameters.Add("@p_username", System.Data.SqlDbType.VarChar, 128).Value = p_username;
                        p_id = Convert.ToInt32(command.ExecuteScalar());
                        if (p_id == 0)
                        {
                            throw new Exception(@"Failed to save new key. ");
                        }

                    }
                    return p_id;
                }
                catch (Exception ex)
                {
                    throw new Exception("error: " + ex.Message);
                }
            }
        }

        public static string UpdateKeyRecord(Int32 p_id, string p_inkey, string p_inpassword, string debug, string connection_string)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                string results;
                string sqlStr = "";
                conn.ConnectionString = connection_string;
                conn.Open();
                try
                {
                    using (SqlCommand command = new SqlCommand(sqlStr, conn))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "reports.dbo.UpdateKeyRecord";
                        command.Parameters.Add("@p_id", System.Data.SqlDbType.Int).Value = p_id;
                        command.Parameters.Add("@p_inkey", System.Data.SqlDbType.VarChar, 128).Value = p_inkey;
                        command.Parameters.Add("@p_inpassword", System.Data.SqlDbType.VarChar, 128).Value = p_inpassword;
                        results = command.ExecuteScalar().ToString();
                    }
                    return results;
                }
                catch (Exception ex)
                {
                    throw new Exception("error: " + ex.Message);
                }
            }
        }

        public static int GetKeyRecord(Int32 p_id, out string p_key, out string p_pwd, string debug, string connection_string)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                Int32 results;
                string sqlStr = "";
                //byte[] t_key = new byte[256];
                //byte[] t_pwd = new byte[256];
                p_key = "";
                p_pwd = "";
                conn.ConnectionString = connection_string;
                conn.Open();
                try
                {
                    using (SqlCommand command = new SqlCommand(sqlStr, conn))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandText = "reports.dbo.GetKeyRecord";
                        command.Parameters.Add("@p_id", System.Data.SqlDbType.Int).Value = p_id;
                        command.Parameters.Add("@p_key", System.Data.SqlDbType.VarChar, -1);
                        command.Parameters["@p_key"].Direction = System.Data.ParameterDirection.Output;
                        command.Parameters.Add("@p_pwd", System.Data.SqlDbType.VarChar, -1);
                        command.Parameters["@p_pwd"].Direction = System.Data.ParameterDirection.Output;
                        //results = Convert.ToInt32(command.ExecuteNonQuery());
                        command.ExecuteNonQuery();
                        p_key = (string)command.Parameters["@p_key"].Value;
                        p_pwd = (string)command.Parameters["@p_pwd"].Value;
                        //t_key = (byte[])command.Parameters["@p_key"].Value;
                        //t_pwd = (byte[])command.Parameters["@p_pwd"].Value;
                        //p_key = Encoding.UTF8.GetString(t_key, 0, t_key.Length);
                        //p_pwd = Encoding.UTF8.GetString(t_pwd, 0, t_pwd.Length);
                        results = p_key.Length;
                    }
                    return results;
                }
                catch (Exception ex)
                {
                    throw new Exception("error: " + ex.Message);
                }
            }
        }
    }
}