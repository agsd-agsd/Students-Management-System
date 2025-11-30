using StudentWinformApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentWinFormApp
{
    public partial class Login : Form
    {
        public static DataRow loginuser;
        public int usertype; //0表示管理员，1表示学生


        public Login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = this.textBox1.Text;
            string password = this.textBox2.Text;

            if(String.IsNullOrEmpty(username) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("用户名密码不可为空");
                return;
            }

            if (radioButton1.Checked)
            {
                String sql = String.Format("select * from tb_admin where username = '{0}' and password = '{1}'", username, password);
                DataTable dt = Sql.ExecRt(sql);
                if(dt.Rows.Count > 0)
                {
                    loginuser = dt.Rows[0];
                    usertype = 0;//表示当前是管理员登录
                    //显示登陆后的窗体

                    return;
                }
            }
            else
            {
                String sql = String.Format("select * from tb_student where sno = '{0}' and password = '{1}'", username, password);
                DataTable dt = Sql.ExecRt(sql);
                if (dt.Rows.Count > 0)
                {
                    loginuser = dt.Rows[0];
                    usertype = 1;//表示当前是学生登录
                    //显示登陆后的窗体

                    return;
                }
            }
            MessageBox.Show("账号密码错误");
        }
    }
}
