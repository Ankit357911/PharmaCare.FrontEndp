namespace PharmaCare
{
    partial class mngAcc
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button addAccAddBtn;
            this.Earnings = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.mngMedAmt = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.mngAccPass = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.mngAccEmail = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.mngAccFName = new System.Windows.Forms.TextBox();
            this.mngSelectedMed = new System.Windows.Forms.Label();
            this.mngAccMblNo = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.delAccDelBTN = new System.Windows.Forms.Button();
            this.updtAccUpdtBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.upnDelSelecPerBox = new System.Windows.Forms.Label();
            this.updtPass = new System.Windows.Forms.TextBox();
            this.updtEmail = new System.Windows.Forms.TextBox();
            this.updtmblNum = new System.Windows.Forms.TextBox();
            this.updtNDelSelecAccText = new System.Windows.Forms.TextBox();
            addAccAddBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // addAccAddBtn
            // 
            addAccAddBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            addAccAddBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            addAccAddBtn.FlatAppearance.BorderSize = 0;
            addAccAddBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            addAccAddBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            addAccAddBtn.Location = new System.Drawing.Point(306, 97);
            addAccAddBtn.Name = "addAccAddBtn";
            addAccAddBtn.Size = new System.Drawing.Size(81, 34);
            addAccAddBtn.TabIndex = 25;
            addAccAddBtn.Text = "ADD";
            addAccAddBtn.UseVisualStyleBackColor = false;
            addAccAddBtn.Click += new System.EventHandler(this.addAccAddBtn_Click);
            // 
            // Earnings
            // 
            this.Earnings.AutoSize = true;
            this.Earnings.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Earnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.Earnings.Location = new System.Drawing.Point(4, 9);
            this.Earnings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Earnings.Name = "Earnings";
            this.Earnings.Size = new System.Drawing.Size(232, 33);
            this.Earnings.TabIndex = 3;
            this.Earnings.Text = "Manage Account";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(24, 56);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(414, 244);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.panel3.Controls.Add(addAccAddBtn);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.mngMedAmt);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.mngAccPass);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.mngAccEmail);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.mngAccFName);
            this.panel3.Controls.Add(this.mngSelectedMed);
            this.panel3.Controls.Add(this.mngAccMblNo);
            this.panel3.Location = new System.Drawing.Point(0, 47);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(722, 142);
            this.panel3.TabIndex = 27;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label2.Location = new System.Drawing.Point(534, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 13);
            this.label2.TabIndex = 21;
            this.label2.Text = "Note: Phone Number will be Login ID ";
            // 
            // mngMedAmt
            // 
            this.mngMedAmt.AutoSize = true;
            this.mngMedAmt.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.mngMedAmt.Location = new System.Drawing.Point(186, 48);
            this.mngMedAmt.Name = "mngMedAmt";
            this.mngMedAmt.Size = new System.Drawing.Size(95, 13);
            this.mngMedAmt.TabIndex = 21;
            this.mngMedAmt.Text = "Mobile Number(ID)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add account";
            // 
            // mngAccPass
            // 
            this.mngAccPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.mngAccPass.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.mngAccPass.Location = new System.Drawing.Point(362, 64);
            this.mngAccPass.Name = "mngAccPass";
            this.mngAccPass.Size = new System.Drawing.Size(134, 20);
            this.mngAccPass.TabIndex = 19;
            this.mngAccPass.TextChanged += new System.EventHandler(this.mngAccPass_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label10.Location = new System.Drawing.Point(535, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Email Address";
            // 
            // mngAccEmail
            // 
            this.mngAccEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.mngAccEmail.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.mngAccEmail.Location = new System.Drawing.Point(538, 64);
            this.mngAccEmail.Name = "mngAccEmail";
            this.mngAccEmail.Size = new System.Drawing.Size(134, 20);
            this.mngAccEmail.TabIndex = 19;
            this.mngAccEmail.TextChanged += new System.EventHandler(this.mngAccEmail_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label9.Location = new System.Drawing.Point(359, 47);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 13);
            this.label9.TabIndex = 22;
            this.label9.Text = "Account\'s Password";
            // 
            // mngAccFName
            // 
            this.mngAccFName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.mngAccFName.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.mngAccFName.Location = new System.Drawing.Point(24, 64);
            this.mngAccFName.Name = "mngAccFName";
            this.mngAccFName.Size = new System.Drawing.Size(134, 20);
            this.mngAccFName.TabIndex = 18;
            this.mngAccFName.TextChanged += new System.EventHandler(this.mngAccFName_TextChanged);
            // 
            // mngSelectedMed
            // 
            this.mngSelectedMed.AutoSize = true;
            this.mngSelectedMed.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.mngSelectedMed.Location = new System.Drawing.Point(21, 48);
            this.mngSelectedMed.Name = "mngSelectedMed";
            this.mngSelectedMed.Size = new System.Drawing.Size(93, 13);
            this.mngSelectedMed.TabIndex = 24;
            this.mngSelectedMed.Text = "Person Full  Name";
            // 
            // mngAccMblNo
            // 
            this.mngAccMblNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.mngAccMblNo.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.mngAccMblNo.Location = new System.Drawing.Point(189, 64);
            this.mngAccMblNo.Name = "mngAccMblNo";
            this.mngAccMblNo.Size = new System.Drawing.Size(134, 20);
            this.mngAccMblNo.TabIndex = 17;
            this.mngAccMblNo.TextChanged += new System.EventHandler(this.mngAccMblNo_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.delAccDelBTN);
            this.panel1.Controls.Add(this.updtAccUpdtBtn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.upnDelSelecPerBox);
            this.panel1.Controls.Add(this.updtPass);
            this.panel1.Controls.Add(this.updtEmail);
            this.panel1.Controls.Add(this.updtmblNum);
            this.panel1.Controls.Add(this.updtNDelSelecAccText);
            this.panel1.Location = new System.Drawing.Point(0, 187);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(722, 344);
            this.panel1.TabIndex = 28;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // delAccDelBTN
            // 
            this.delAccDelBTN.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.delAccDelBTN.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.delAccDelBTN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.delAccDelBTN.Location = new System.Drawing.Point(528, 285);
            this.delAccDelBTN.Name = "delAccDelBTN";
            this.delAccDelBTN.Size = new System.Drawing.Size(79, 34);
            this.delAccDelBTN.TabIndex = 26;
            this.delAccDelBTN.Text = "Delete";
            this.delAccDelBTN.UseVisualStyleBackColor = false;
            this.delAccDelBTN.Click += new System.EventHandler(this.delAccDelBTN_Click);
            // 
            // updtAccUpdtBtn
            // 
            this.updtAccUpdtBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.updtAccUpdtBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.updtAccUpdtBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.updtAccUpdtBtn.Location = new System.Drawing.Point(514, 245);
            this.updtAccUpdtBtn.Name = "updtAccUpdtBtn";
            this.updtAccUpdtBtn.Size = new System.Drawing.Size(105, 34);
            this.updtAccUpdtBtn.TabIndex = 25;
            this.updtAccUpdtBtn.Text = "Update";
            this.updtAccUpdtBtn.UseVisualStyleBackColor = false;
            this.updtAccUpdtBtn.Click += new System.EventHandler(this.updtAccUpdtBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(5, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(307, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "Update And Delete Account";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label4.Location = new System.Drawing.Point(21, 40);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Select Account From Table";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label8.Location = new System.Drawing.Point(474, 203);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "Update Password";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label7.Location = new System.Drawing.Point(474, 156);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 24;
            this.label7.Text = "Update Email";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label6.Location = new System.Drawing.Point(474, 107);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 13);
            this.label6.TabIndex = 24;
            this.label6.Text = "Update Mobile Number";
            // 
            // upnDelSelecPerBox
            // 
            this.upnDelSelecPerBox.AutoSize = true;
            this.upnDelSelecPerBox.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.upnDelSelecPerBox.Location = new System.Drawing.Point(474, 56);
            this.upnDelSelecPerBox.Name = "upnDelSelecPerBox";
            this.upnDelSelecPerBox.Size = new System.Drawing.Size(92, 13);
            this.upnDelSelecPerBox.TabIndex = 24;
            this.upnDelSelecPerBox.Text = "Selected Account";
            // 
            // updtPass
            // 
            this.updtPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.updtPass.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.updtPass.Location = new System.Drawing.Point(477, 219);
            this.updtPass.Name = "updtPass";
            this.updtPass.Size = new System.Drawing.Size(178, 20);
            this.updtPass.TabIndex = 18;
            this.updtPass.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // updtEmail
            // 
            this.updtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.updtEmail.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.updtEmail.Location = new System.Drawing.Point(477, 172);
            this.updtEmail.Name = "updtEmail";
            this.updtEmail.Size = new System.Drawing.Size(178, 20);
            this.updtEmail.TabIndex = 18;
            this.updtEmail.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // updtmblNum
            // 
            this.updtmblNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.updtmblNum.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.updtmblNum.Location = new System.Drawing.Point(477, 123);
            this.updtmblNum.Name = "updtmblNum";
            this.updtmblNum.Size = new System.Drawing.Size(178, 20);
            this.updtmblNum.TabIndex = 18;
            // 
            // updtNDelSelecAccText
            // 
            this.updtNDelSelecAccText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.updtNDelSelecAccText.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.updtNDelSelecAccText.Location = new System.Drawing.Point(477, 72);
            this.updtNDelSelecAccText.Name = "updtNDelSelecAccText";
            this.updtNDelSelecAccText.Size = new System.Drawing.Size(178, 20);
            this.updtNDelSelecAccText.TabIndex = 18;
            this.updtNDelSelecAccText.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // mngAcc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.Earnings);
            this.Controls.Add(this.panel1);
            this.Name = "mngAcc";
            this.Size = new System.Drawing.Size(725, 534);
            this.Load += new System.EventHandler(this.mngAcc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Earnings;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label mngMedAmt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox mngAccPass;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox mngAccEmail;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox mngAccFName;
        private System.Windows.Forms.Label mngSelectedMed;
        private System.Windows.Forms.TextBox mngAccMblNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label upnDelSelecPerBox;
        private System.Windows.Forms.TextBox updtEmail;
        private System.Windows.Forms.TextBox updtmblNum;
        private System.Windows.Forms.TextBox updtNDelSelecAccText;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox updtPass;
        private System.Windows.Forms.Button updtAccUpdtBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button delAccDelBTN;
    }
}
