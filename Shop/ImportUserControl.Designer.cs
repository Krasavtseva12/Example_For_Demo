namespace Shop
{
    partial class ImportUserControl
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
            this.Datainport = new System.Windows.Forms.Label();
            this.Address = new System.Windows.Forms.Label();
            this.Status = new System.Windows.Forms.Label();
            this.art = new System.Windows.Forms.Label();
            this.Data = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Del = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Red = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Datainport
            // 
            this.Datainport.AutoSize = true;
            this.Datainport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Datainport.Location = new System.Drawing.Point(51, 155);
            this.Datainport.Name = "Datainport";
            this.Datainport.Size = new System.Drawing.Size(108, 22);
            this.Datainport.TabIndex = 11;
            this.Datainport.Text = "Дата заказа";
            // 
            // Address
            // 
            this.Address.AutoSize = true;
            this.Address.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Address.Location = new System.Drawing.Point(51, 118);
            this.Address.Name = "Address";
            this.Address.Size = new System.Drawing.Size(192, 22);
            this.Address.TabIndex = 10;
            this.Address.Text = "Адрес пункта выдачи";
            // 
            // Status
            // 
            this.Status.AutoSize = true;
            this.Status.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Status.Location = new System.Drawing.Point(51, 77);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(125, 22);
            this.Status.TabIndex = 9;
            this.Status.Text = "Статус заказа";
            // 
            // art
            // 
            this.art.AutoSize = true;
            this.art.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.art.ForeColor = System.Drawing.Color.Black;
            this.art.Location = new System.Drawing.Point(51, 35);
            this.art.Name = "art";
            this.art.Size = new System.Drawing.Size(151, 23);
            this.art.TabIndex = 8;
            this.art.Text = "Артикул заказа";
            this.art.Click += new System.EventHandler(this.art_Click);
            // 
            // Data
            // 
            this.Data.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.Data.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Data.Location = new System.Drawing.Point(1215, 35);
            this.Data.Name = "Data";
            this.Data.Size = new System.Drawing.Size(179, 142);
            this.Data.TabIndex = 12;
            this.Data.Text = "Дата доставки";
            this.Data.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.Del);
            this.panel2.Location = new System.Drawing.Point(995, 105);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 35);
            this.panel2.TabIndex = 14;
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.Red);
            this.panel1.Location = new System.Drawing.Point(995, 146);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 35);
            this.panel1.TabIndex = 13;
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
            // ImportUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Data);
            this.Controls.Add(this.Datainport);
            this.Controls.Add(this.Address);
            this.Controls.Add(this.Status);
            this.Controls.Add(this.art);
            this.Name = "ImportUserControl";
            this.Size = new System.Drawing.Size(1422, 212);
            this.Load += new System.EventHandler(this.ImportUserControl_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Datainport;
        private System.Windows.Forms.Label Address;
        private System.Windows.Forms.Label Status;
        private System.Windows.Forms.Label art;
        private System.Windows.Forms.Label Data;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button Del;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button Red;
    }
}
