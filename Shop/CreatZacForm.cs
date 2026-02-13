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
using System.Windows.Forms.VisualStyles;

namespace Shop
{
    public partial class CreatZacForm : Form
    {
        public string artic { get; set; }
        public string nametovar { get; set; } 
        public int count { get; set; }
        public int QuantityAdd { get; set; }
        public string listboxadd { get; set; }
        public string Stasus { get; set; }
        public string Adress { get; set; }
        public DateTime Zakaz { get; set; }
        public DateTime Vidacha { get; set; }
        public string FioClient { get; set; }

        private string _artic;


        public void SetZakazControl()
        {
            textBoxAddress.Text = Adress;
            maskedTextBox1.Text = artic;
            CBStatus.Text = Stasus;
            listBox1.Text = listboxadd;
            numericUpDown1.Value = QuantityAdd;
            CBuser.Text = FioClient;
            CBnametovar.Text = nametovar;

        }
        public CreatZacForm()
        {
            InitializeComponent();
            buttonred.Visible = false;
        }

        public CreatZacForm(string artic)
        {
            InitializeComponent ();
            _artic = artic;
            buttoncreat.Visible = false;
            SelectZakaz();
            SelectIdZakazTovar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();
        }

        private void Creat()
        {
            string zacazart = maskedTextBox1.Text;

            using (NpgsqlConnection con = new NpgsqlConnection( Resources.DB))
            {
                con.Open();
                string query = @"INSERT INTO public.import
                                (
                                ""user"",
                                dataimport, 
                                data, 
                                art,
                                status,
                                address)
                                VALUES ( 
                                @user,
                                @dataimport, 
                                @data,
                                @art,
                                (SELECT id FROM status WHERE sname=@sname),
                                @address);";
                using (NpgsqlCommand command = new NpgsqlCommand(query, con))
                {
                    command.Parameters.AddWithValue("@art", maskedTextBox1.Text);
                    command.Parameters.AddWithValue("@dataimport", Convert.ToDateTime(TPZacaz.Value));
                    command.Parameters.AddWithValue("@data", Convert.ToDateTime(TPData.Value));
                    command.Parameters.AddWithValue("@address", textBoxAddress.Text);
                    command.Parameters.AddWithValue("@user", CBuser.SelectedItem);
                    command.Parameters.AddWithValue("@sname", CBStatus.SelectedItem);
                    zacazart = Convert.ToString(command.ExecuteScalar());

                }
                con.Close();
                con.Open();

                string query1 = @"INSERT INTO public.coctav(art, tname, count)
                        VALUES ((SELECT art 
                        FROM import WHERE art = @art), 
                        @tname, 
                        @count); ";
                using (NpgsqlCommand command1 = new NpgsqlCommand(query1, con))
                {
                    foreach (var item in listBox1.Items)
                    {
                        foreach (var item1 in listBox2.Items)
                        {
                            command1.Parameters.AddWithValue("@tname", item.ToString());
                            command1.Parameters.AddWithValue("@count", Convert.ToInt32(item1.ToString()));
                            command1.Parameters.AddWithValue("@art", maskedTextBox1.Text);
                            command1.ExecuteNonQuery();
                            this.Close();
                            MessageBox.Show("Заказ успешно создан!");
                        }
                    }
                }
                con.Close();
            }
        }

        public List<string> SelectIdZakazTovar()
        {
            List<string> list = new List<string>();
            using (NpgsqlConnection connection = new NpgsqlConnection(Resources.DB))
            {
                connection.Open();
                string query = $@"SELECT id
	                            FROM public.coctav
                                WHERE art = @art; ";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@art", _artic);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(nametovar);
                        }
                    }
                }
                connection.Close();
            }
            return list;
        }

        public void SelectZakaz()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(Resources.DB))
            {
                connection.Open();
                string query = $@"SELECT 
                                ""user"",
                                dataimport, 
                                data, 
                                art,
                                status,
                                address
                                FROM public.import
                                WHERE art = @art; ";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@art", (_artic));
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            maskedTextBox1.Text = reader.GetString(3);
                            TPZacaz.Value = reader.GetDateTime(1);
                            TPData.Value = reader.GetDateTime(2);
                            textBoxAddress.Text = reader.GetString(5);
                            CBuser.SelectedItem = reader.GetString(0);
                            CBStatus.SelectedIndex = reader.GetInt32(4) - 1;
                        }
                    }
                }
                connection.Close();
                connection.Open();
                string query1 = $@"SELECT tname, count
	                            FROM public.coctav
                                WHERE art = @art; ";
                using (NpgsqlCommand command1 = new NpgsqlCommand(query1, connection))
                {
                    command1.Parameters.AddWithValue("@art", _artic);
                    using (NpgsqlDataReader reader = command1.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listBox1.Items.Add(reader.GetString(0));
                            listBox2.Items.Add(reader.GetInt32(1).ToString());
                        }
                    }
                }
                connection.Close();
            }
        }

        public void UpdateZakaz()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(Resources.DB))
            {
                connection.Open();
                string query = $@"UPDATE public.import
	                            SET ""user""=@user, 
                                dataimport=@dataimport, 
                                data=@data, 
                                status=@status, 
                                address=@address
	                            WHERE art=@art; ";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@dataimport", TPZacaz.Value);
                    command.Parameters.AddWithValue("@data", TPData.Value);
                    command.Parameters.AddWithValue("@address", textBoxAddress.Text);
                    command.Parameters.AddWithValue("@user", CBuser.SelectedIndex + 1);
                    command.Parameters.AddWithValue("@status", CBStatus.SelectedIndex + 1);
                    command.Parameters.AddWithValue("@art", _artic);
                    command.ExecuteNonQuery();
                }
                connection.Close();

                int rowCount = SelectIdZakazTovar().Count;
                
                if (rowCount < listBox1.Items.Count)
                {
                    connection.Open();
                    for (int i = rowCount; i < listBox1.Items.Count && i < listBox2.Items.Count; i++)
                    {
                        string queryInsert = $@"INSERT INTO public.zakaz_tovar(
                                            id_zakaz_fk, article_fk, quantity)
                                            VALUES ({_artic},'{listBox1.Items[i]}',{Convert.ToInt32(listBox2.Items[i].ToString())});";
                        using (NpgsqlCommand commandInsert = new NpgsqlCommand(queryInsert, connection))
                        {
                            commandInsert.ExecuteNonQuery();
                        }
                    }
                    connection.Close();
                }
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonred_Click(object sender, EventArgs e)
        {
            UpdateZakaz();
        }

        private void buttoncreat_Click(object sender, EventArgs e)
        {
            Creat();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (CBnametovar.Text != null && numericUpDown1.Value > 0)
            {
                listBox1.Items.Add(CBnametovar.Text);
                listBox2.Items.Add(numericUpDown1.Value.ToString());
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void CreatZacForm_Load(object sender, EventArgs e)
        {

        }

        private void CBnametovar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
