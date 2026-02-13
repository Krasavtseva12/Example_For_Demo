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
    public partial class ImportUserControl : UserControl
    {
        public string artic { get; set; }
        public string status { get; set; }
        public string address { get; set; }
        public DateTime dimport { get; set; }
        public DateTime data { get; set; }
        public string rol { get; set; }

        public ImportUserControl(string role)
        {
            InitializeComponent();
            rol = role;
            if (rol == "Manager")
            {
                panel2.Visible = false;
            }
            else if (rol == "Administrator")
            {
                
            }
            else
            {
                panel2.Visible = false;
                panel1.Visible = false;
            }

        }

        private void ImportUserControl_Load(object sender, EventArgs e)
        {

        }

        public void zacaz ()
        {
            art.Text = $" {artic}";
            Status.Text = $"Статус заказа: {status}";
            Address.Text = $"Адрес пункта выдачи: {address}";
            Datainport.Text = $"Дата заказа: {dimport:yyyy-MM-dd}";
            Data.Text = $"Дата доставки: {data:yyyy-MM-dd}";

            if (status == "Доставлен")
            {
                Status.ForeColor = Color.Lime;
            }
            else if (status == "В обработке")
            {
                Status.ForeColor = Color.Red;
            }
            else
            {
                Status.ForeColor = Color.Blue;
            }

        }
        private void art_Click(object sender, EventArgs e)
        {

        }

        private void Red_Click(object sender, EventArgs e)
        {
            CreatZacForm creatZacForm = new CreatZacForm(artic);
            creatZacForm.ShowDialog();

            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"]; //Запомнить!!!!!!
            mainForm.zacaz();
        }

        private void Del_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(Resources.DB))
            {
                connection.Open();
                string query = $@"DELETE FROM public.import WHERE art = '{artic}'; ";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                    {
                        connection.Close();
                    }
                    this.Parent.Controls.Remove(this);
                    MessageBox.Show("Заказ успешно удален.", "Удаление заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
