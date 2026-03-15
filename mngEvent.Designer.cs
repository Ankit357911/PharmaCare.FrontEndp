namespace PharmaCare
{
    partial class mngEvent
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
            System.Windows.Forms.Button addEventBtn;
            System.Windows.Forms.Button delEventBtn;
            this.Earnings = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.eventExpDateBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.eventDisBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.eventSelecMedBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.eventNmeBtn = new System.Windows.Forms.TextBox();
            this.mngSelectedMed = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            addEventBtn = new System.Windows.Forms.Button();
            delEventBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // addEventBtn
            // 
            addEventBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            addEventBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            addEventBtn.FlatAppearance.BorderSize = 0;
            addEventBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            addEventBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            addEventBtn.Location = new System.Drawing.Point(89, 284);
            addEventBtn.Name = "addEventBtn";
            addEventBtn.Size = new System.Drawing.Size(81, 34);
            addEventBtn.TabIndex = 27;
            addEventBtn.Text = "Add event";
            addEventBtn.UseVisualStyleBackColor = false;
            addEventBtn.Click += new System.EventHandler(this.addEventBtn_Click);
            // 
            // delEventBtn
            // 
            delEventBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            delEventBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            delEventBtn.FlatAppearance.BorderSize = 0;
            delEventBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            delEventBtn.ForeColor = System.Drawing.Color.Red;
            delEventBtn.Location = new System.Drawing.Point(516, 388);
            delEventBtn.Name = "delEventBtn";
            delEventBtn.Size = new System.Drawing.Size(124, 34);
            delEventBtn.TabIndex = 27;
            delEventBtn.Text = "Delete Event";
            delEventBtn.UseVisualStyleBackColor = false;
            delEventBtn.Click += new System.EventHandler(this.delEventBtn_Click);
            // 
            // Earnings
            // 
            this.Earnings.AutoSize = true;
            this.Earnings.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Earnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.Earnings.Location = new System.Drawing.Point(4, 11);
            this.Earnings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Earnings.Name = "Earnings";
            this.Earnings.Size = new System.Drawing.Size(201, 33);
            this.Earnings.TabIndex = 4;
            this.Earnings.Text = "Manage Event";
            this.Earnings.Click += new System.EventHandler(this.Earnings_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(418, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(278, 232);
            this.panel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(15, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Medicine Type : All";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(26, 99);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(204, 55);
            this.label8.TabIndex = 3;
            this.label8.Text = "10% Off";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.label3.Location = new System.Drawing.Point(13, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 33);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ghatasthapna";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Nirmala UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label7.Location = new System.Drawing.Point(14, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(216, 25);
            this.label7.TabIndex = 3;
            this.label7.Text = "Ongoing Discount Event";
            // 
            // panel2
            // 
            this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.panel2.Controls.Add(delEventBtn);
            this.panel2.Controls.Add(addEventBtn);
            this.panel2.Controls.Add(this.eventExpDateBox);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.eventDisBox);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.eventSelecMedBox);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.eventNmeBtn);
            this.panel2.Controls.Add(this.mngSelectedMed);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Location = new System.Drawing.Point(10, 57);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(696, 461);
            this.panel2.TabIndex = 8;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // eventExpDateBox
            // 
            this.eventExpDateBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.eventExpDateBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventExpDateBox.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.eventExpDateBox.Location = new System.Drawing.Point(29, 241);
            this.eventExpDateBox.Name = "eventExpDateBox";
            this.eventExpDateBox.Size = new System.Drawing.Size(198, 22);
            this.eventExpDateBox.TabIndex = 25;
            this.eventExpDateBox.TextChanged += new System.EventHandler(this.eventExpDateBox_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label6.Location = new System.Drawing.Point(26, 222);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(195, 16);
            this.label6.TabIndex = 26;
            this.label6.Text = "Event Expiry Date(yyyy-mm-dd)";
            // 
            // eventDisBox
            // 
            this.eventDisBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.eventDisBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventDisBox.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.eventDisBox.Location = new System.Drawing.Point(29, 186);
            this.eventDisBox.Name = "eventDisBox";
            this.eventDisBox.Size = new System.Drawing.Size(198, 22);
            this.eventDisBox.TabIndex = 25;
            this.eventDisBox.TextChanged += new System.EventHandler(this.eventDisBox_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label5.Location = new System.Drawing.Point(26, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 16);
            this.label5.TabIndex = 26;
            this.label5.Text = "Discount Allowed";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // eventSelecMedBox
            // 
            this.eventSelecMedBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.eventSelecMedBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventSelecMedBox.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.eventSelecMedBox.Location = new System.Drawing.Point(29, 132);
            this.eventSelecMedBox.Name = "eventSelecMedBox";
            this.eventSelecMedBox.Size = new System.Drawing.Size(198, 22);
            this.eventSelecMedBox.TabIndex = 25;
            this.eventSelecMedBox.TextChanged += new System.EventHandler(this.eventSelecMedBox_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label4.Location = new System.Drawing.Point(25, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 16);
            this.label4.TabIndex = 26;
            this.label4.Text = "Select Medicine or Category";
            // 
            // eventNmeBtn
            // 
            this.eventNmeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(79)))), ((int)(((byte)(99)))));
            this.eventNmeBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eventNmeBtn.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.eventNmeBtn.Location = new System.Drawing.Point(29, 76);
            this.eventNmeBtn.Name = "eventNmeBtn";
            this.eventNmeBtn.Size = new System.Drawing.Size(198, 22);
            this.eventNmeBtn.TabIndex = 25;
            this.eventNmeBtn.TextChanged += new System.EventHandler(this.eventNmeBtn_TextChanged);
            // 
            // mngSelectedMed
            // 
            this.mngSelectedMed.AutoSize = true;
            this.mngSelectedMed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mngSelectedMed.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.mngSelectedMed.Location = new System.Drawing.Point(25, 57);
            this.mngSelectedMed.Name = "mngSelectedMed";
            this.mngSelectedMed.Size = new System.Drawing.Size(81, 16);
            this.mngSelectedMed.TabIndex = 26;
            this.mngSelectedMed.Text = "Event Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.label2.Location = new System.Drawing.Point(4, 4);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Add Event";
            this.label2.Click += new System.EventHandler(this.Earnings_Click);
            // 
            // mngEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Earnings);
            this.Name = "mngEvent";
            this.Size = new System.Drawing.Size(722, 534);
            this.Load += new System.EventHandler(this.mngEvent_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Earnings;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox eventExpDateBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox eventDisBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox eventSelecMedBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox eventNmeBtn;
        private System.Windows.Forms.Label mngSelectedMed;
    }
}
