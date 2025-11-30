using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentWinformApp
{
    class Sql
    {
        private static string urlSql = "Data Source=localhost;Initial Catalog=student_manage;Integrated Security=True";
        private static SqlConnection con;
        private static SqlCommand cmd;
        //构造函数
        static Sql()
        {
            con = new SqlConnection(urlSql);
            cmd = con.CreateCommand();//数据库查询
        }

        //执行没有返回数据的语句
        public static int Exec(string sqlText)
        {
            Console.WriteLine(sqlText);
            int res = 0;
            try
            {
                con.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sqlText;
                res = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
            }
            return res;
        }

        //执行有返回数据的语句
        public static DataTable ExecRt(string sqlText)
        {
            Console.WriteLine(sqlText);
            DataTable myTable = null;
            try
            {
                DataSet dt = new DataSet();
                con.Open();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sqlText;
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);//填充数据
                //如果dt中表数目不为空
                if (dt.Tables.Count != 0)
                {
                    myTable = dt.Tables[0];//返回第一个表格数据
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
            }
            return myTable;
        }

    }
}
