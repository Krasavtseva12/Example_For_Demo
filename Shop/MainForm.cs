using Npgsql;
using Shop.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Shop
{
    public partial class MainForm : Form
    {
        public readonly string fio;
        public readonly string role;
        public string sort = "ASC";
        public string fillter = null;

        public MainForm(string fio, string role)
        {
            InitializeComponent();
            tovar();
            this.fio = fio;
            this.role = role;

            if ( role == "Administrator" || role == "Manager")
            {
                MessageBox.Show("Роль: " + role);
            }

            else
            {
                добавитьТоварToolStripMenuItem1.Visible = false;
                добавитьЗаказToolStripMenuItem.Visible = false;
                фильтрацияToolStripMenuItem.Visible= false;
                сортировкаToolStripMenuItem.Visible= false;
                panel2.Visible = false;
            }

            label1.Text = fio;
        }

        public MainForm()
        {
            InitializeComponent();
            tovar();
        }

        private void сортировкаToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void MainForm_Load(object sender, EventArgs e)
        {
           flowLayoutPanel1.Controls.Clear();
           tovar();
        }
        public void tovar()
        {
            flowLayoutPanel1.Controls.Clear();
            var con = new NpgsqlConnection(Resources.DB);
            con.Open();
            string select = @"SELECT tovar.tname, cat.cname, proiz.prname, postav.poname, price, ed, count, sail, op, paint
	                            FROM public.tovar
	                            JOIN public.cat ON cat.id = tovar.cat
	                            JOIN public.proiz ON proiz.id = tovar.proiz
	                            JOIN public.postav ON postav.id = tovar.postav ";
            using (NpgsqlCommand command = new NpgsqlCommand(select, con))
            {
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    
                    TovarUserControl tovar = new TovarUserControl( role );
                    tovar.cat = reader.GetString(1);
                    tovar.name = reader.GetString(0);
                    tovar.op = reader.GetString(8);
                    tovar.proiz = reader.GetString(2);
                    tovar.postav = reader.GetString(3);
                    tovar.ed = reader.GetString(5);
                    tovar.count = reader.GetInt32(6);
                    tovar.sail = reader.GetInt32(7);
                    tovar.paint = reader.GetString(9);
                    tovar.price = reader.GetInt32(4);
                    tovar.zag();
                    flowLayoutPanel1.Controls.Add(tovar);
                }
            }
        }
        private void search()
        {
            flowLayoutPanel1.Controls.Clear();
            string search=textBox1.Text.Trim();
            var con = new NpgsqlConnection(Resources.DB);
            con.Open();
            string order = sort == "DESC" ? "DESC" : "ASC";
            string select = $@"SELECT tovar.tname, cat.cname, proiz.prname, postav.poname, price, ed, count, sail, op, paint
	                            FROM public.tovar
	                            JOIN public.cat ON cat.id = tovar.cat
	                            JOIN public.proiz ON proiz.id = tovar.proiz
	                            JOIN public.postav ON postav.id = tovar.postav
                                WHERE (@search = '' OR tname ILIKE @search OR prname ILIKE @search OR poname ILIKE @search OR op ILIKE @search OR cname ILIKE @search)
                                AND (@fillter IS NULL OR poname ILIKE @fillter) ORDER BY count {order}";
            using (var command = new NpgsqlCommand(select, con))
            {
                command.Parameters.AddWithValue("@search", NpgsqlTypes.NpgsqlDbType.Text).Value = "%" + search + "%";
                command.Parameters.AddWithValue("@fillter", NpgsqlTypes.NpgsqlDbType.Text,(object) fillter ?? DBNull.Value);
                using (var reader = command.ExecuteReader()) 
                {
                    while (reader.Read())
                    {
                        TovarUserControl tovar = new TovarUserControl();
                        tovar.cat = reader.GetString(1);
                        tovar.name = reader.GetString(0);
                        tovar.op = reader.GetString(8);
                        tovar.proiz = reader.GetString(2);
                        tovar.postav = reader.GetString(3);
                        tovar.ed = reader.GetString(5);
                        tovar.count = reader.GetInt32(6);
                        tovar.sail = reader.GetInt32(7);
                        tovar.paint = reader.IsDBNull(9) ? "ТехноСервис.png" : reader.GetString(9);
                        tovar.price = reader.GetInt32(4);
                        tovar.zag();
                        flowLayoutPanel1.Controls.Add(tovar);
                    }

                }
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void назадToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            avt av = new avt();
            av.Show();   
        }

        private void повозрастаниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sort = "ASC";
            search();
        }

        private void поУбываниюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sort = "DESC";
            search();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            search();
        }

        private void всеПоставщикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tovar();
        }

        private void оООГаджетСервисToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fillter = "ООО ГаджетСервис";
            search();
        }

        private void оООТехноПоставкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fillter = "ООО ТехноПоставка";
            search();   
        }

        private void оООЭлектроникТоргToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fillter = "ООО ЭлектроникТорг";
            search();
        }

        private void заказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        public void zacaz()
        {
            flowLayoutPanel1.Controls.Clear();
            var connection = new NpgsqlConnection(Resources.DB);
            connection.Open();
            string selects = @"SELECT dataimport, data, art, status.sname, address
	                                    FROM public.import
	                                    JOIN public.status ON status.id = ""import"".status";
            using (var command = new NpgsqlCommand(selects, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ImportUserControl zac = new ImportUserControl(role);

                        zac.artic = reader.GetString(2);
                        zac.status = reader.GetString(3);
                        zac.dimport = reader.GetDateTime(0);
                        zac.data = reader.GetDateTime(1);
                        zac.address = reader.GetString(4);

                        zac.zacaz();
                        flowLayoutPanel1.Controls.Add(zac);

                    }

                }

            }


        }

        private void добавитьТоварToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void показатьЗаказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            zacaz();
        }

        private void показатьТоварыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tovar();
        }

        private void добавитьТоварToolStripMenuItem1_Click(object sender, EventArgs e)
        { 
           CreateTovarForm createTovarForm = new CreateTovarForm();
            createTovarForm.ShowDialog();
        }

        private void добавитьЗаказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreatZacForm creatZacForm = new CreatZacForm();
            creatZacForm.ShowDialog();
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"]; //Запомнить!!!!!!
            mainForm.zacaz();

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
