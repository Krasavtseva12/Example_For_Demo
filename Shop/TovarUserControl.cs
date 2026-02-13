using Npgsql;
using Shop.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shop
{
    public partial class TovarUserControl : UserControl
    {
        public  string cat {  get; set; }
        public string name { get; set; }
        public string op { get; set; }
        public string proiz {  get; set; }
        public string postav { get; set;  }
        public int price { get; set; }
        public string ed {  get; set; }
        public int count { get; set; }
        public int sail {  get; set; }
        public string paint { get; set; }

        public string rol { get; set; }

       
        public TovarUserControl(string role)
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

        public TovarUserControl()
        {
            InitializeComponent();
        }
        public void zag()
        {
            Cat.Text = $"{cat} |";
            Nametovar.Text = name;
            Op.Text = $"Описание:{op}";
            Proiz.Text = proiz;
            Postav.Text = postav;
            Price.Text = $"Цена: {price} руб";
            label1.Text = $"Единица измерения: {ed}";
            Count.Text = $"Количество на складе: {count}";
            Sail.Text = $"{sail}";
            if (string.IsNullOrWhiteSpace(paint))
            {
                pictureBox1.ImageLocation = @"C:\Users\Diana\Downloads\NOVOE_ZADANIE_DE_PO_OBRAZTsU_2026\НОВОЕ ЗАДАНИЕ ДЭ ПО ОБРАЗЦУ 2026\ПРИЛ_2БЕТА ВСЕ ФАЙЛИКИ ИМПОРТ И  ИКОНКИ И Т.П\import\ТехноСервис.png";
            }
            else {
                pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, "import") + "\\" + paint;
            }
            
            if (count == 0)
            {
                Count.ForeColor= Color.LightBlue;
            }

            if (sail > 15)
            {
                Sail.BackColor= Color.Green;
            }

            if  (sail>0)
            {
                double newpr = price*(100-sail)/100;
                Price.Font=new Font("Times New Roman",10,FontStyle.Strikeout);
                newprice.Text= $"{ newpr}";

            }
        }
        private void Nametovar_Click(object sender, EventArgs e)
        {

        }

        private void Del_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void delete ()
        {
            using (var con = new  NpgsqlConnection (Resources.DB))
            {
                con.Open ();
                string sel = $@"SELECT tname FROM public.coctav WHERE tname= @tnmae ";
                using (NpgsqlCommand cnd = new NpgsqlCommand(sel, con))
                {
                    cnd.Parameters.AddWithValue("tnmae", name);
                    using (var reader = cnd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            MessageBox.Show("Товар нельзя удалить, он есть в заказе");
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Можете удалить товар");
                        }
                    }
                }
                con.Close();
                con.Open();
                string delete_script = $@"DELETE FROM public.tovar
	                            WHERE tname = @tname ";
                using (NpgsqlCommand cmd = new NpgsqlCommand(delete_script, con))
                {
                    cmd.Parameters.AddWithValue("@tname", name);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Товар удален");
                    MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
                    mainForm.tovar();
                }
            }
        }
        private void Red_Click(object sender, EventArgs e)
        {
            CreateTovarForm createTovarForm = new CreateTovarForm(name, paint);       
            createTovarForm.ShowDialog();
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"]; //Запомнить!!!!!!
            mainForm.tovar();
      
        }

        private void TovarUserControl_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
