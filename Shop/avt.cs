using Npgsql;
using Shop.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shop
{
    public partial class avt : Form
    {
        public avt()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            avtor();
        }

        private void avtor()
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            var connect = new NpgsqlConnection(Resources.DB); 
            connect.Open();

            string select = @"SELECT role.rname, fio from users JOIN role on role.id = users.role where login=@login and password=@password";

            using (var command = new NpgsqlCommand(select, connect))
            {
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string role = reader.GetString(0);
                        string fio = reader.GetString(1);

                        if (role == "Administrator")
                        {
                            MainForm maim = new MainForm(fio, role);
                            maim.Show();
                            this.Hide();
                        }

                        else if (role == "Manager")
                        {
                            MainForm maim = new MainForm(fio, role);
                            maim.Show();
                            this.Hide();
                        }

                        else if (role == "Авторизованный клиент")
                        {
                            MainForm maim = new MainForm(fio, role);
                            maim.Show();
                            this.Hide();
                        }

                    }
                    else
                    {
                        MessageBox.Show("Неправильный логин или пароль");

                    }

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string gostname = textBox1.Text; 
            string gostpass = textBox2.Text;
            MainForm maim = new MainForm(gostname, gostpass);
            maim.Show();
            this.Hide();
        }

        private void avt_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = ! textBox2.UseSystemPasswordChar;
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
