namespace StudentRegistrationApplication
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.fnamebox = new System.Windows.Forms.TextBox();
            this.mnamebox = new System.Windows.Forms.TextBox();
            this.lnamebox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbmonth = new System.Windows.Forms.ComboBox();
            this.cmbday = new System.Windows.Forms.ComboBox();
            this.cmbyear = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.RegisterClick = new System.Windows.Forms.Button();
            this.rbmale = new System.Windows.Forms.RadioButton();
            this.rbfemale = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(66, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "FIRST NAME:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(66, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "MIDDLE NAME:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(66, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "LAST NAME:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(100, 253);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "GENDER:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(66, 295);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "DATE OF BIRTH:";
            // 
            // fnamebox
            // 
            this.fnamebox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fnamebox.Location = new System.Drawing.Point(219, 170);
            this.fnamebox.Name = "fnamebox";
            this.fnamebox.Size = new System.Drawing.Size(319, 20);
            this.fnamebox.TabIndex = 5;
            // 
            // mnamebox
            // 
            this.mnamebox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mnamebox.Location = new System.Drawing.Point(219, 213);
            this.mnamebox.Name = "mnamebox";
            this.mnamebox.Size = new System.Drawing.Size(319, 20);
            this.mnamebox.TabIndex = 6;
            // 
            // lnamebox
            // 
            this.lnamebox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lnamebox.Location = new System.Drawing.Point(219, 128);
            this.lnamebox.Name = "lnamebox";
            this.lnamebox.Size = new System.Drawing.Size(319, 20);
            this.lnamebox.TabIndex = 7;
            this.lnamebox.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(220, 256);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 19);
            this.label6.TabIndex = 8;
            this.label6.Text = "MALE";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(386, 256);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 19);
            this.label7.TabIndex = 9;
            this.label7.Text = "FEMALE";
            // 
            // cmbmonth
            // 
            this.cmbmonth.FormattingEnabled = true;
            this.cmbmonth.Location = new System.Drawing.Point(219, 293);
            this.cmbmonth.Name = "cmbmonth";
            this.cmbmonth.Size = new System.Drawing.Size(67, 21);
            this.cmbmonth.TabIndex = 12;
            this.cmbmonth.Text = "MONTH";
            // 
            // cmbday
            // 
            this.cmbday.FormattingEnabled = true;
            this.cmbday.Location = new System.Drawing.Point(304, 293);
            this.cmbday.Name = "cmbday";
            this.cmbday.Size = new System.Drawing.Size(67, 21);
            this.cmbday.TabIndex = 13;
            this.cmbday.Text = "DAY";
            // 
            // cmbyear
            // 
            this.cmbyear.FormattingEnabled = true;
            this.cmbyear.Location = new System.Drawing.Point(390, 293);
            this.cmbyear.Name = "cmbyear";
            this.cmbyear.Size = new System.Drawing.Size(66, 21);
            this.cmbyear.TabIndex = 14;
            this.cmbyear.Text = "YEAR";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(183, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(390, 29);
            this.label8.TabIndex = 15;
            this.label8.Text = "STUDENT REGISTRATION FORM";
            // 
            // RegisterClick
            // 
            this.RegisterClick.BackColor = System.Drawing.Color.Crimson;
            this.RegisterClick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RegisterClick.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegisterClick.ForeColor = System.Drawing.Color.White;
            this.RegisterClick.Location = new System.Drawing.Point(280, 348);
            this.RegisterClick.Name = "RegisterClick";
            this.RegisterClick.Size = new System.Drawing.Size(185, 43);
            this.RegisterClick.TabIndex = 16;
            this.RegisterClick.Text = "Register Student";
            this.RegisterClick.UseVisualStyleBackColor = false;
            this.RegisterClick.Click += new System.EventHandler(this.Register_Click);
            // 
            // rbmale
            // 
            this.rbmale.AutoSize = true;
            this.rbmale.BackColor = System.Drawing.Color.Transparent;
            this.rbmale.Location = new System.Drawing.Point(280, 258);
            this.rbmale.Name = "rbmale";
            this.rbmale.Size = new System.Drawing.Size(14, 13);
            this.rbmale.TabIndex = 17;
            this.rbmale.TabStop = true;
            this.rbmale.UseVisualStyleBackColor = false;
            // 
            // rbfemale
            // 
            this.rbfemale.AutoSize = true;
            this.rbfemale.BackColor = System.Drawing.Color.Transparent;
            this.rbfemale.Location = new System.Drawing.Point(467, 259);
            this.rbfemale.Name = "rbfemale";
            this.rbfemale.Size = new System.Drawing.Size(14, 13);
            this.rbfemale.TabIndex = 18;
            this.rbfemale.TabStop = true;
            this.rbfemale.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(761, 449);
            this.Controls.Add(this.rbfemale);
            this.Controls.Add(this.rbmale);
            this.Controls.Add(this.RegisterClick);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmbyear);
            this.Controls.Add(this.cmbday);
            this.Controls.Add(this.cmbmonth);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lnamebox);
            this.Controls.Add(this.mnamebox);
            this.Controls.Add(this.fnamebox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Student Registration Application";
            this.Load += new System.EventHandler(this.cmbmonth_SelectedIndexChanged);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox fnamebox;
        private System.Windows.Forms.TextBox mnamebox;
        private System.Windows.Forms.TextBox lnamebox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbday;
        private System.Windows.Forms.ComboBox cmbyear;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button RegisterClick;
        private System.Windows.Forms.RadioButton rbmale;
        private System.Windows.Forms.RadioButton rbfemale;
        public System.Windows.Forms.ComboBox cmbmonth;
    }
}

