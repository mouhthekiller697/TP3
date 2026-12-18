namespace TP3
{
    partial class FormInsert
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.StudentIDInsert = new System.Windows.Forms.TextBox();
            this.FirstNameInsert = new System.Windows.Forms.TextBox();
            this.LastNameInsert = new System.Windows.Forms.TextBox();
            this.BirthDateInsert = new System.Windows.Forms.DateTimePicker();
            this.AddressInsert = new System.Windows.Forms.RichTextBox();
            this.EmailInsert = new System.Windows.Forms.TextBox();
            this.SaveButtonInsert = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(180, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 43);
            this.label1.TabIndex = 0;
            this.label1.Text = "Insert a new student";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(77, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "StudentID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(77, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "First Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(77, 195);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Last Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(362, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Birth Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(362, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(362, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Email";
            // 
            // StudentIDInsert
            // 
            this.StudentIDInsert.Location = new System.Drawing.Point(150, 85);
            this.StudentIDInsert.Name = "StudentIDInsert";
            this.StudentIDInsert.Size = new System.Drawing.Size(100, 20);
            this.StudentIDInsert.TabIndex = 7;
            // 
            // FirstNameInsert
            // 
            this.FirstNameInsert.Location = new System.Drawing.Point(150, 138);
            this.FirstNameInsert.Name = "FirstNameInsert";
            this.FirstNameInsert.Size = new System.Drawing.Size(100, 20);
            this.FirstNameInsert.TabIndex = 8;
            // 
            // LastNameInsert
            // 
            this.LastNameInsert.Location = new System.Drawing.Point(150, 192);
            this.LastNameInsert.Name = "LastNameInsert";
            this.LastNameInsert.Size = new System.Drawing.Size(100, 20);
            this.LastNameInsert.TabIndex = 9;
            // 
            // BirthDateInsert
            // 
            this.BirthDateInsert.Location = new System.Drawing.Point(434, 85);
            this.BirthDateInsert.Name = "BirthDateInsert";
            this.BirthDateInsert.Size = new System.Drawing.Size(200, 20);
            this.BirthDateInsert.TabIndex = 10;
            // 
            // AddressInsert
            // 
            this.AddressInsert.Location = new System.Drawing.Point(434, 122);
            this.AddressInsert.Name = "AddressInsert";
            this.AddressInsert.Size = new System.Drawing.Size(182, 51);
            this.AddressInsert.TabIndex = 11;
            this.AddressInsert.Text = "";
            // 
            // EmailInsert
            // 
            this.EmailInsert.Location = new System.Drawing.Point(434, 192);
            this.EmailInsert.Name = "EmailInsert";
            this.EmailInsert.Size = new System.Drawing.Size(100, 20);
            this.EmailInsert.TabIndex = 12;
            // 
            // SaveButtonInsert
            // 
            this.SaveButtonInsert.Location = new System.Drawing.Point(294, 256);
            this.SaveButtonInsert.Name = "SaveButtonInsert";
            this.SaveButtonInsert.Size = new System.Drawing.Size(75, 23);
            this.SaveButtonInsert.TabIndex = 13;
            this.SaveButtonInsert.Text = "Save";
            this.SaveButtonInsert.UseVisualStyleBackColor = true;
            this.SaveButtonInsert.Click += new System.EventHandler(this.SaveButtonInsert_Click);
            // 
            // FormInsert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 302);
            this.Controls.Add(this.SaveButtonInsert);
            this.Controls.Add(this.EmailInsert);
            this.Controls.Add(this.AddressInsert);
            this.Controls.Add(this.BirthDateInsert);
            this.Controls.Add(this.LastNameInsert);
            this.Controls.Add(this.FirstNameInsert);
            this.Controls.Add(this.StudentIDInsert);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormInsert";
            this.Text = "FormInsert";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox StudentIDInsert;
        private System.Windows.Forms.TextBox FirstNameInsert;
        private System.Windows.Forms.TextBox LastNameInsert;
        private System.Windows.Forms.DateTimePicker BirthDateInsert;
        private System.Windows.Forms.RichTextBox AddressInsert;
        private System.Windows.Forms.TextBox EmailInsert;
        private System.Windows.Forms.Button SaveButtonInsert;
    }
}