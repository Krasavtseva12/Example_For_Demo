namespace Shop
{
    partial class TovarUserControl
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TovarUserControl));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Nametovar = new System.Windows.Forms.Label();
            this.Cat = new System.Windows.Forms.Label();
            this.Op = new System.Windows.Forms.Label();
            this.Proiz = new System.Windows.Forms.Label();
            this.Postav = new System.Windows.Forms.Label();
            this.Price = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Count = new System.Windows.Forms.Label();
            this.Red = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Del = new System.Windows.Forms.Button();
            this.Sail = new System.Windows.Forms.Label();
            this.newprice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Location = new System.Drawing.Point(15, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(217, 258);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Nametovar
            // 
            this.Nametovar.AutoSize = true;
            this.Nametovar.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Nametovar.ForeColor = System.Drawing.Color.Black;
            this.Nametovar.Location = new System.Drawing.Point(396, 15);
            this.Nametovar.Name = "Nametovar";
            this.Nametovar.Size = new System.Drawing.Size(90, 22);
            this.Nametovar.TabIndex = 1;
            this.Nametovar.Text = "Название";
            this.Nametovar.Click += new System.EventHandler(this.Nametovar_Click);
            // 
            // Cat
            // 
            this.Cat.AutoSize = true;
            this.Cat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Cat.ForeColor = System.Drawing.Color.Black;
            this.Cat.Location = new System.Drawing.Point(253, 15);
            this.Cat.Name = "Cat";
            this.Cat.Size = new System.Drawing.Size(137, 22);
            this.Cat.TabIndex = 2;
            this.Cat.Text = "Категории    |   ";
            // 
            // Op
            // 
            this.Op.AutoSize = true;
            this.Op.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Op.Location = new System.Drawing.Point(253, 57);
            this.Op.Name = "Op";
            this.Op.Size = new System.Drawing.Size(95, 22);
            this.Op.TabIndex = 3;
            this.Op.Text = "Описание";
            // 
            // Proiz
            // 
            this.Proiz.AutoSize = true;
            this.Proiz.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Proiz.Location = new System.Drawing.Point(253, 98);
            this.Proiz.Name = "Proiz";
            this.Proiz.Size = new System.Drawing.Size(139, 22);
            this.Proiz.TabIndex = 4;
            this.Proiz.Text = "Производитель";
            // 
            // Postav
            // 
            this.Postav.AutoSize = true;
            this.Postav.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Postav.Location = new System.Drawing.Point(253, 135);
            this.Postav.Name = "Postav";
            this.Postav.Size = new System.Drawing.Size(116, 22);
            this.Postav.TabIndex = 5;
            this.Postav.Text = "Поставщики";
            // 
            // Price
            // 
            this.Price.AutoSize = true;
            this.Price.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Price.Location = new System.Drawing.Point(253, 173);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(53, 22);
            this.Price.TabIndex = 6;
            this.Price.Text = "Цена";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(253, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 22);
            this.label1.TabIndex = 7;
            this.label1.Text = "Единица измерения";
            // 
            // Count
            // 
            this.Count.AutoSize = true;
            this.Count.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Count.Location = new System.Drawing.Point(253, 249);
            this.Count.Name = "Count";
            this.Count.Size = new System.Drawing.Size(196, 22);
            this.Count.TabIndex = 8;
            this.Count.Text = "Количество на складе";
            // 
            // Red
            // 
            this.Red.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Red.Location = new System.Drawing.Point(1, 0);
            this.Red.Name = "Red";
            this.Red.Size = new System.Drawing.Size(194, 30);
            this.Red.TabIndex = 9;
            this.Red.Text = "Редактировать";
            this.Red.UseVisualStyleBackColor = true;
            this.Red.Click += new System.EventHandler(this.Red_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.Red);
            this.panel1.Location = new System.Drawing.Point(962, 238);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 35);
            this.panel1.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.Del);
            this.panel2.Location = new System.Drawing.Point(962, 197);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 35);
            this.panel2.TabIndex = 11;
            // 
            // Del
            // 
            this.Del.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Del.Location = new System.Drawing.Point(1, 0);
            this.Del.Name = "Del";
            this.Del.Size = new System.Drawing.Size(194, 30);
            this.Del.TabIndex = 9;
            this.Del.Text = "Удалить";
            this.Del.UseVisualStyleBackColor = true;
            this.Del.Click += new System.EventHandler(this.Del_Click);
            // 
            // Sail
            // 
            this.Sail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Sail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.Sail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Sail.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Sail.Location = new System.Drawing.Point(1189, 15);
            this.Sail.Name = "Sail";
            this.Sail.Size = new System.Drawing.Size(217, 254);
            this.Sail.TabIndex = 12;
            this.Sail.Text = "Скидка";
            this.Sail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // newprice
            // 
            this.newprice.AutoSize = true;
            this.newprice.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newprice.Location = new System.Drawing.Point(356, 176);
            this.newprice.Name = "newprice";
            this.newprice.Size = new System.Drawing.Size(13, 19);
            this.newprice.TabIndex = 13;
            this.newprice.Text = " ";
            // 
            // TovarUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.newprice);
            this.Controls.Add(this.Sail);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Count);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Price);
            this.Controls.Add(this.Postav);
            this.Controls.Add(this.Proiz);
            this.Controls.Add(this.Op);
            this.Controls.Add(this.Cat);
            this.Controls.Add(this.Nametovar);
            this.Controls.Add(this.pictureBox1);
            this.Name = "TovarUserControl";
            this.Size = new System.Drawing.Size(1424, 285);
            this.Load += new System.EventHandler(this.TovarUserControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Nametovar;
        private System.Windows.Forms.Label Cat;
        private System.Windows.Forms.Label Op;
        private System.Windows.Forms.Label Proiz;
        private System.Windows.Forms.Label Postav;
        private System.Windows.Forms.Label Price;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Count;
        private System.Windows.Forms.Button Red;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button Del;
        private System.Windows.Forms.Label Sail;
        private System.Windows.Forms.Label newprice;
    }
}
