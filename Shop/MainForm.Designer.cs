namespace Shop
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.назадToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.фильтрацияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.всеПоставщикиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оООГаджетСервисToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оООТехноПоставкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оООЭлектроникТоргToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сортировкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.повозрастаниюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.поУбываниюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьТоварToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.показатьТоварыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьТоварToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.заказыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.показатьЗаказыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьЗаказToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1546, 54);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(1342, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.textBox1);
            this.panel2.Location = new System.Drawing.Point(1060, 9);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(263, 32);
            this.panel2.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(4, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(255, 27);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.menuStrip1.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.назадToolStripMenuItem,
            this.добавитьТоварToolStripMenuItem,
            this.заказыToolStripMenuItem,
            this.фильтрацияToolStripMenuItem,
            this.сортировкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1542, 45);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(59, 41);
            this.toolStripMenuItem1.Text = " ";
            // 
            // назадToolStripMenuItem
            // 
            this.назадToolStripMenuItem.Name = "назадToolStripMenuItem";
            this.назадToolStripMenuItem.Size = new System.Drawing.Size(115, 41);
            this.назадToolStripMenuItem.Text = "Назад";
            this.назадToolStripMenuItem.Click += new System.EventHandler(this.назадToolStripMenuItem_Click);
            // 
            // фильтрацияToolStripMenuItem
            // 
            this.фильтрацияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.всеПоставщикиToolStripMenuItem,
            this.оООГаджетСервисToolStripMenuItem,
            this.оООТехноПоставкаToolStripMenuItem,
            this.оООЭлектроникТоргToolStripMenuItem});
            this.фильтрацияToolStripMenuItem.Name = "фильтрацияToolStripMenuItem";
            this.фильтрацияToolStripMenuItem.Size = new System.Drawing.Size(201, 41);
            this.фильтрацияToolStripMenuItem.Text = "Фильтрация";
            // 
            // всеПоставщикиToolStripMenuItem
            // 
            this.всеПоставщикиToolStripMenuItem.Name = "всеПоставщикиToolStripMenuItem";
            this.всеПоставщикиToolStripMenuItem.Size = new System.Drawing.Size(419, 42);
            this.всеПоставщикиToolStripMenuItem.Text = "Все поставщики";
            this.всеПоставщикиToolStripMenuItem.Click += new System.EventHandler(this.всеПоставщикиToolStripMenuItem_Click);
            // 
            // оООГаджетСервисToolStripMenuItem
            // 
            this.оООГаджетСервисToolStripMenuItem.Name = "оООГаджетСервисToolStripMenuItem";
            this.оООГаджетСервисToolStripMenuItem.Size = new System.Drawing.Size(419, 42);
            this.оООГаджетСервисToolStripMenuItem.Text = "ООО ГаджетСервис";
            this.оООГаджетСервисToolStripMenuItem.Click += new System.EventHandler(this.оООГаджетСервисToolStripMenuItem_Click);
            // 
            // оООТехноПоставкаToolStripMenuItem
            // 
            this.оООТехноПоставкаToolStripMenuItem.Name = "оООТехноПоставкаToolStripMenuItem";
            this.оООТехноПоставкаToolStripMenuItem.Size = new System.Drawing.Size(419, 42);
            this.оООТехноПоставкаToolStripMenuItem.Text = "ООО ТехноПоставка";
            this.оООТехноПоставкаToolStripMenuItem.Click += new System.EventHandler(this.оООТехноПоставкаToolStripMenuItem_Click);
            // 
            // оООЭлектроникТоргToolStripMenuItem
            // 
            this.оООЭлектроникТоргToolStripMenuItem.Name = "оООЭлектроникТоргToolStripMenuItem";
            this.оООЭлектроникТоргToolStripMenuItem.Size = new System.Drawing.Size(419, 42);
            this.оООЭлектроникТоргToolStripMenuItem.Text = "ООО ЭлектроникТорг";
            this.оООЭлектроникТоргToolStripMenuItem.Click += new System.EventHandler(this.оООЭлектроникТоргToolStripMenuItem_Click);
            // 
            // сортировкаToolStripMenuItem
            // 
            this.сортировкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.повозрастаниюToolStripMenuItem,
            this.поУбываниюToolStripMenuItem});
            this.сортировкаToolStripMenuItem.Name = "сортировкаToolStripMenuItem";
            this.сортировкаToolStripMenuItem.Size = new System.Drawing.Size(196, 41);
            this.сортировкаToolStripMenuItem.Text = "Сортировка";
            this.сортировкаToolStripMenuItem.Click += new System.EventHandler(this.сортировкаToolStripMenuItem_Click);
            // 
            // повозрастаниюToolStripMenuItem
            // 
            this.повозрастаниюToolStripMenuItem.Name = "повозрастаниюToolStripMenuItem";
            this.повозрастаниюToolStripMenuItem.Size = new System.Drawing.Size(336, 42);
            this.повозрастаниюToolStripMenuItem.Text = "По возрастанию";
            this.повозрастаниюToolStripMenuItem.Click += new System.EventHandler(this.повозрастаниюToolStripMenuItem_Click);
            // 
            // поУбываниюToolStripMenuItem
            // 
            this.поУбываниюToolStripMenuItem.Name = "поУбываниюToolStripMenuItem";
            this.поУбываниюToolStripMenuItem.Size = new System.Drawing.Size(336, 42);
            this.поУбываниюToolStripMenuItem.Text = "По убыванию";
            this.поУбываниюToolStripMenuItem.Click += new System.EventHandler(this.поУбываниюToolStripMenuItem_Click);
            // 
            // добавитьТоварToolStripMenuItem
            // 
            this.добавитьТоварToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.показатьТоварыToolStripMenuItem,
            this.добавитьТоварToolStripMenuItem1});
            this.добавитьТоварToolStripMenuItem.Name = "добавитьТоварToolStripMenuItem";
            this.добавитьТоварToolStripMenuItem.Size = new System.Drawing.Size(113, 41);
            this.добавитьТоварToolStripMenuItem.Text = "Товар";
            this.добавитьТоварToolStripMenuItem.Click += new System.EventHandler(this.добавитьТоварToolStripMenuItem_Click);
            // 
            // показатьТоварыToolStripMenuItem
            // 
            this.показатьТоварыToolStripMenuItem.Name = "показатьТоварыToolStripMenuItem";
            this.показатьТоварыToolStripMenuItem.Size = new System.Drawing.Size(342, 42);
            this.показатьТоварыToolStripMenuItem.Text = "Показать товары";
            this.показатьТоварыToolStripMenuItem.Click += new System.EventHandler(this.показатьТоварыToolStripMenuItem_Click);
            // 
            // добавитьТоварToolStripMenuItem1
            // 
            this.добавитьТоварToolStripMenuItem1.Name = "добавитьТоварToolStripMenuItem1";
            this.добавитьТоварToolStripMenuItem1.Size = new System.Drawing.Size(342, 42);
            this.добавитьТоварToolStripMenuItem1.Text = "Добавить товар";
            this.добавитьТоварToolStripMenuItem1.Click += new System.EventHandler(this.добавитьТоварToolStripMenuItem1_Click);
            // 
            // заказыToolStripMenuItem
            // 
            this.заказыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.показатьЗаказыToolStripMenuItem,
            this.добавитьЗаказToolStripMenuItem});
            this.заказыToolStripMenuItem.Name = "заказыToolStripMenuItem";
            this.заказыToolStripMenuItem.Size = new System.Drawing.Size(129, 41);
            this.заказыToolStripMenuItem.Text = "Заказы";
            this.заказыToolStripMenuItem.Click += new System.EventHandler(this.заказыToolStripMenuItem_Click);
            // 
            // показатьЗаказыToolStripMenuItem
            // 
            this.показатьЗаказыToolStripMenuItem.Name = "показатьЗаказыToolStripMenuItem";
            this.показатьЗаказыToolStripMenuItem.Size = new System.Drawing.Size(337, 42);
            this.показатьЗаказыToolStripMenuItem.Text = "Показать заказы";
            this.показатьЗаказыToolStripMenuItem.Click += new System.EventHandler(this.показатьЗаказыToolStripMenuItem_Click);
            // 
            // добавитьЗаказToolStripMenuItem
            // 
            this.добавитьЗаказToolStripMenuItem.Name = "добавитьЗаказToolStripMenuItem";
            this.добавитьЗаказToolStripMenuItem.Size = new System.Drawing.Size(337, 42);
            this.добавитьЗаказToolStripMenuItem.Text = "Добавить заказ";
            this.добавитьЗаказToolStripMenuItem.Click += new System.EventHandler(this.добавитьЗаказToolStripMenuItem_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(41, 88);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1460, 610);
            this.flowLayoutPanel1.TabIndex = 1;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1547, 732);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "ООО «ТехноМир»";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem назадToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem фильтрацияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сортировкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьТоварToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem заказыToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.ToolStripMenuItem повозрастаниюToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem всеПоставщикиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оООГаджетСервисToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оООТехноПоставкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оООЭлектроникТоргToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem поУбываниюToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьТоварToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem добавитьЗаказToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem показатьТоварыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem показатьЗаказыToolStripMenuItem;
    }
}

