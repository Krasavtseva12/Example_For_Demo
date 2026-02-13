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
    public partial class CreateTovarForm : Form
    {
        public TovarUserControl panel;
        private string _name;
        private string _paint;
        public CreateTovarForm(string name, string paint)
        {
            _name = name;
            _paint = paint;    
            InitializeComponent();
            red();
            btnAdd.Visible = false;
            
        }
        public CreateTovarForm()
        {
            InitializeComponent();
            btnRed.Visible = false;
            
        }
        
        private void creat()
        {
            using (var con = new NpgsqlConnection(Resources.DB))
            {
                con.Open();
                string update = @"INSERT INTO public.tovar
	                                (tname, cat, proiz, postav, price, ed, count, sail, op,paint)
	                                VALUES (
	                                @tname,
	                                (SELECT id FROM cat WHERE cname=@cname), 
                                    (SELECT id FROM proiz WHERE prname=@prname), 
                                    (SELECT id FROM postav WHERE poname=@poname),
	                                @price,
	                                @ed,
	                                @count,
	                                @sail,
	                                @op,
                                    @paint);";

                using (NpgsqlCommand cmd = new NpgsqlCommand(update, con))
                {
                    cmd.Parameters.AddWithValue("@tname", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@cname", comboBoxCat.SelectedItem);
                    cmd.Parameters.AddWithValue("@prname", comboBoxProiz.SelectedItem);
                    cmd.Parameters.AddWithValue("@poname", comboBoxPos.SelectedItem);
                    cmd.Parameters.AddWithValue("@price", numPriace.Value);
                    cmd.Parameters.AddWithValue("@ed", "шт.");
                    cmd.Parameters.AddWithValue("@count", numCount.Value);
                    cmd.Parameters.AddWithValue("@sail", numSail.Value);
                    cmd.Parameters.AddWithValue("@op", textBoxOp.Text);
                    cmd.Parameters.AddWithValue("@paint", string.IsNullOrEmpty(_paint)? (object)DBNull.Value : _paint);
                    if (pictureBox1.Image == null)
                    {
                        MessageBox.Show("Добавить картинку");
                    }
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Товар добавлен", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm mainForm = (MainForm)Application.OpenForms["MainForm"]; //Запомнить!!!!!!
                    mainForm.tovar();
                    this.Close();
                }
            }
        }
        
        private void red()
        {
            using (var con = new NpgsqlConnection(Resources.DB))
            {
                con.Open();

                string select = @"SELECT tovar.tname, cat.cname, proiz.prname, postav.poname, price, ed, count, sail, op, paint
	                            FROM public.tovar
	                            JOIN public.cat ON cat.id = tovar.cat
	                            JOIN public.proiz ON proiz.id = tovar.proiz
	                            JOIN public.postav ON postav.id = tovar.postav 
                                WHERE tname = @name";
                using (NpgsqlCommand cmd = new NpgsqlCommand(select, con))
                {
                    cmd.Parameters.AddWithValue("@name", _name);
                    var reader= cmd.ExecuteReader();
                    if (reader.Read()) 
                    {
                        textBoxName.Text = reader.GetString(0);
                        comboBoxCat.Text = reader.GetString(1);
                        comboBoxPos.Text = reader.GetString(3);
                        comboBoxProiz.Text = reader.GetString(2);
                        numPriace.Value = reader.GetInt32(4);
                        numSail.Value = reader.GetInt32(7);
                        numCount.Value = reader.GetInt32(6);
                        textBoxOp.Text = reader.GetString(8);

                        if (!string.IsNullOrWhiteSpace(_paint))
                        {
                            var path = System.IO.Path.Combine(@"C:\Users\Diana\Desktop\Учеба\Демо\Shop\import", _paint);
                            if (File.Exists(path))
                            {
                                pictureBox1.ImageLocation = path;
                            }
                        }

                    }

                }
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxOp_TextChanged(object sender, EventArgs e)
        {

        }

        private void CreateTovarForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            using (var con = new NpgsqlConnection(Resources.DB))
            {
                    con.Open();
                string update = @"UPDATE public.tovar
	                                SET cat=(SELECT id FROM cat WHERE cname=@cname), 
                                    proiz=(SELECT id FROM proiz WHERE prname=@prname), 
                                    postav=(SELECT id FROM postav WHERE poname=@poname),
                                    price=@price, 
                                    ed=@ed,
                                    count=@count,
                                    sail=@sail, 
                                    op=@op, 
                                    paint=@paint
	                                WHERE  tname=@tname";

                using (NpgsqlCommand cmd = new NpgsqlCommand (update, con) )
                {
                    cmd.Parameters.AddWithValue("@tname", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@cname", comboBoxCat.SelectedItem);
                    cmd.Parameters.AddWithValue("@prname", comboBoxProiz.SelectedItem);
                    cmd.Parameters.AddWithValue("@poname", comboBoxPos.SelectedItem);
                    cmd.Parameters.AddWithValue("@price", numPriace.Value);
                    cmd.Parameters.AddWithValue("@ed","шт.");
                    cmd.Parameters.AddWithValue("@count", numCount.Value);
                    cmd.Parameters.AddWithValue("@sail", numSail.Value);
                    cmd.Parameters.AddWithValue("@op", textBoxOp.Text);
                    cmd.Parameters.AddWithValue("@paint", _paint);
                    cmd.Parameters.AddWithValue("@name", _name);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Товар обновлён","Информация", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            creat();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var paint = new OpenFileDialog{Filter= "Image Files|*.jpg;*.png;.bmp;*.gif|All Files|*.*" };
            if (paint.ShowDialog() == DialogResult.OK)
            {
                string newPath = Path.Combine(Path.Combine(Application.StartupPath, "import"), paint.SafeFileName);
                File.Copy(paint.FileName,newPath,true);
                pictureBox1.Image = Image.FromFile(newPath);
                _paint = paint.SafeFileName;
                MessageBox.Show("Фото загружено!");
            }

        }

        private void comboBoxCat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
