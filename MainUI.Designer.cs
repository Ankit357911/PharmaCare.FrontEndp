namespace PharmaCare
{
    partial class MainUI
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
            System.Windows.Forms.Button billAddBtn;
            System.Windows.Forms.Button billRstBtn;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainUI));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.greetUser = new System.Windows.Forms.Label();
            this.userButton = new System.Windows.Forms.Button();
            this.logOutBTN = new System.Windows.Forms.Button();
            this.adminBtn = new System.Windows.Forms.Button();
            this.earnBtn = new System.Windows.Forms.Button();
            this.billBtn = new System.Windows.Forms.Button();
            this.customProfileBtn = new System.Windows.Forms.Button();
            this.mngMedBtn = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.medSearchText = new System.Windows.Forms.TextBox();
            this.medSearchBtn = new System.Windows.Forms.Button();
            this.billQuant = new System.Windows.Forms.TextBox();
            this.billSelecMed = new System.Windows.Forms.TextBox();
            this.billStock = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.qtyup = new System.Windows.Forms.Button();
            this.qtydown = new System.Windows.Forms.Button();
            this.newWindPanel = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.allowedDiscountTxt = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.billPrice = new System.Windows.Forms.TextBox();
            this.totalAmountLabel = new System.Windows.Forms.Label();
            this.createBillBtn = new System.Windows.Forms.Button();
            this.mnufacDateDisplay = new System.Windows.Forms.TextBox();
            this.expiryDateDisplay = new System.Windows.Forms.TextBox();
            this.billCustMbl = new System.Windows.Forms.TextBox();
            this.billCustNme = new System.Windows.Forms.TextBox();
            this.billAmt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl67 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            billAddBtn = new System.Windows.Forms.Button();
            billRstBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // billAddBtn
            // 
            billAddBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            billAddBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            billAddBtn.FlatAppearance.BorderSize = 0;
            billAddBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            billAddBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            billAddBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            billAddBtn.Location = new System.Drawing.Point(408, 130);
            billAddBtn.Name = "billAddBtn";
            billAddBtn.Size = new System.Drawing.Size(81, 34);
            billAddBtn.TabIndex = 14;
            billAddBtn.Text = "ADD";
            billAddBtn.UseVisualStyleBackColor = false;
            billAddBtn.Click += new System.EventHandler(this.billAddBtn_Click);
            // 
            // billRstBtn
            // 
            billRstBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            billRstBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            billRstBtn.FlatAppearance.BorderSize = 0;
            billRstBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            billRstBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            billRstBtn.ForeColor = System.Drawing.Color.Red;
            billRstBtn.Location = new System.Drawing.Point(408, 185);
            billRstBtn.Name = "billRstBtn";
            billRstBtn.Size = new System.Drawing.Size(81, 34);
            billRstBtn.TabIndex = 14;
            billRstBtn.Text = "Reset";
            billRstBtn.UseVisualStyleBackColor = false;
            billRstBtn.Click += new System.EventHandler(this.billRstBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.CausesValidation = false;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.label1.Location = new System.Drawing.Point(387, -1);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(149, 34);
            this.label1.TabIndex = 8;
            this.label1.Text = "PharmaCare";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.UseCompatibleTextRendering = true;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.logOutBTN);
            this.panel1.Controls.Add(this.adminBtn);
            this.panel1.Controls.Add(this.earnBtn);
            this.panel1.Controls.Add(this.billBtn);
            this.panel1.Controls.Add(this.customProfileBtn);
            this.panel1.Controls.Add(this.mngMedBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 32);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 539);
            this.panel1.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.greetUser);
            this.panel2.Controls.Add(this.userButton);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(186, 179);
            this.panel2.TabIndex = 3;
            // 
            // greetUser
            // 
            this.greetUser.AutoSize = true;
            this.greetUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greetUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.greetUser.Location = new System.Drawing.Point(68, 105);
            this.greetUser.Name = "greetUser";
            this.greetUser.Size = new System.Drawing.Size(41, 20);
            this.greetUser.TabIndex = 4;
            this.greetUser.Text = "label1";
            this.greetUser.UseCompatibleTextRendering = true;
            this.greetUser.Click += new System.EventHandler(this.greetUser_Click);
            // 
            // userButton
            // 
            this.userButton.BackColor = System.Drawing.Color.Transparent;
            this.userButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.userButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.userButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.userButton.FlatAppearance.BorderSize = 0;
            this.userButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.userButton.ForeColor = System.Drawing.Color.Transparent;
            this.userButton.Image = ((System.Drawing.Image)(resources.GetObject("userButton.Image")));
            this.userButton.Location = new System.Drawing.Point(63, 34);
            this.userButton.Name = "userButton";
            this.userButton.Size = new System.Drawing.Size(63, 63);
            this.userButton.TabIndex = 3;
            this.userButton.UseVisualStyleBackColor = false;
            this.userButton.Click += new System.EventHandler(this.userButton_Click);
            this.userButton.MouseEnter += new System.EventHandler(this.userButton_MouseEnter);
            this.userButton.MouseLeave += new System.EventHandler(this.userButton_MouseLeave);
            // 
            // logOutBTN
            // 
            this.logOutBTN.AccessibleDescription = "";
            this.logOutBTN.AccessibleRole = System.Windows.Forms.AccessibleRole.Alert;
            this.logOutBTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.logOutBTN.FlatAppearance.BorderSize = 0;
            this.logOutBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logOutBTN.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutBTN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.logOutBTN.Image = ((System.Drawing.Image)(resources.GetObject("logOutBTN.Image")));
            this.logOutBTN.Location = new System.Drawing.Point(0, 492);
            this.logOutBTN.Name = "logOutBTN";
            this.logOutBTN.Size = new System.Drawing.Size(186, 43);
            this.logOutBTN.TabIndex = 4;
            this.logOutBTN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logOutBTN.UseCompatibleTextRendering = true;
            this.logOutBTN.UseVisualStyleBackColor = false;
            this.logOutBTN.Click += new System.EventHandler(this.logOutBTN_Click);
            // 
            // adminBtn
            // 
            this.adminBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.adminBtn.FlatAppearance.BorderSize = 0;
            this.adminBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminBtn.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.adminBtn.Image = ((System.Drawing.Image)(resources.GetObject("adminBtn.Image")));
            this.adminBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.adminBtn.Location = new System.Drawing.Point(0, 375);
            this.adminBtn.Name = "adminBtn";
            this.adminBtn.Size = new System.Drawing.Size(186, 43);
            this.adminBtn.TabIndex = 4;
            this.adminBtn.Text = "   Admin";
            this.adminBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.adminBtn.UseVisualStyleBackColor = false;
            this.adminBtn.Click += new System.EventHandler(this.adminBtn_Click);
            // 
            // earnBtn
            // 
            this.earnBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.earnBtn.FlatAppearance.BorderSize = 0;
            this.earnBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.earnBtn.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.earnBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.earnBtn.Image = ((System.Drawing.Image)(resources.GetObject("earnBtn.Image")));
            this.earnBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.earnBtn.Location = new System.Drawing.Point(-3, 326);
            this.earnBtn.Name = "earnBtn";
            this.earnBtn.Size = new System.Drawing.Size(186, 43);
            this.earnBtn.TabIndex = 4;
            this.earnBtn.Text = "    Earnings";
            this.earnBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.earnBtn.UseVisualStyleBackColor = false;
            this.earnBtn.Click += new System.EventHandler(this.earnBtn_Click);
            // 
            // billBtn
            // 
            this.billBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.billBtn.FlatAppearance.BorderSize = 0;
            this.billBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.billBtn.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.billBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.billBtn.Image = ((System.Drawing.Image)(resources.GetObject("billBtn.Image")));
            this.billBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.billBtn.Location = new System.Drawing.Point(0, 175);
            this.billBtn.Name = "billBtn";
            this.billBtn.Size = new System.Drawing.Size(186, 43);
            this.billBtn.TabIndex = 4;
            this.billBtn.Text = "   Billing";
            this.billBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.billBtn.UseVisualStyleBackColor = false;
            this.billBtn.Click += new System.EventHandler(this.billBtn_Click);
            // 
            // customProfileBtn
            // 
            this.customProfileBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.customProfileBtn.FlatAppearance.BorderSize = 0;
            this.customProfileBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.customProfileBtn.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customProfileBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.customProfileBtn.Image = ((System.Drawing.Image)(resources.GetObject("customProfileBtn.Image")));
            this.customProfileBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.customProfileBtn.Location = new System.Drawing.Point(0, 228);
            this.customProfileBtn.Name = "customProfileBtn";
            this.customProfileBtn.Size = new System.Drawing.Size(186, 43);
            this.customProfileBtn.TabIndex = 4;
            this.customProfileBtn.Text = "   Recent Purchases";
            this.customProfileBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.customProfileBtn.UseVisualStyleBackColor = false;
            this.customProfileBtn.Click += new System.EventHandler(this.customProfileBtn_Click);
            // 
            // mngMedBtn
            // 
            this.mngMedBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(54)))));
            this.mngMedBtn.FlatAppearance.BorderSize = 0;
            this.mngMedBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mngMedBtn.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mngMedBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.mngMedBtn.Image = ((System.Drawing.Image)(resources.GetObject("mngMedBtn.Image")));
            this.mngMedBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.mngMedBtn.Location = new System.Drawing.Point(0, 277);
            this.mngMedBtn.Name = "mngMedBtn";
            this.mngMedBtn.Size = new System.Drawing.Size(186, 43);
            this.mngMedBtn.TabIndex = 4;
            this.mngMedBtn.Text = "   Manage Medicine";
            this.mngMedBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.mngMedBtn.UseVisualStyleBackColor = false;
            this.mngMedBtn.Click += new System.EventHandler(this.mngMedBtn_Click);
            // 
            // exitButton
            // 
            this.exitButton.AutoEllipsis = true;
            this.exitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.exitButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("exitButton.BackgroundImage")));
            this.exitButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.exitButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.exitButton.FlatAppearance.BorderSize = 0;
            this.exitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitButton.Location = new System.Drawing.Point(873, 0);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(35, 32);
            this.exitButton.TabIndex = 7;
            this.exitButton.UseVisualStyleBackColor = false;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // medSearchText
            // 
            this.medSearchText.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.medSearchText.Location = new System.Drawing.Point(192, 46);
            this.medSearchText.Name = "medSearchText";
            this.medSearchText.Size = new System.Drawing.Size(465, 20);
            this.medSearchText.TabIndex = 8;
            this.medSearchText.TextChanged += new System.EventHandler(this.medSearchText_TextChanged);
            this.medSearchText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.medSearchText_KeyDown);
            // 
            // medSearchBtn
            // 
            this.medSearchBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.medSearchBtn.FlatAppearance.BorderSize = 0;
            this.medSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.medSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("medSearchBtn.Image")));
            this.medSearchBtn.Location = new System.Drawing.Point(663, 39);
            this.medSearchBtn.Name = "medSearchBtn";
            this.medSearchBtn.Size = new System.Drawing.Size(46, 32);
            this.medSearchBtn.TabIndex = 9;
            this.medSearchBtn.UseVisualStyleBackColor = false;
            this.medSearchBtn.Click += new System.EventHandler(this.medSearchBtn_Click);
            // 
            // billQuant
            // 
            this.billQuant.Location = new System.Drawing.Point(404, 110);
            this.billQuant.Name = "billQuant";
            this.billQuant.Size = new System.Drawing.Size(134, 20);
            this.billQuant.TabIndex = 12;
            this.billQuant.Text = "0";
            this.billQuant.TextChanged += new System.EventHandler(this.billQuant_TextChanged);
            // 
            // billSelecMed
            // 
            this.billSelecMed.Location = new System.Drawing.Point(208, 110);
            this.billSelecMed.Name = "billSelecMed";
            this.billSelecMed.Size = new System.Drawing.Size(134, 20);
            this.billSelecMed.TabIndex = 12;
            this.billSelecMed.TextChanged += new System.EventHandler(this.billSelecMed_TextChanged);
            // 
            // billStock
            // 
            this.billStock.Location = new System.Drawing.Point(219, 120);
            this.billStock.Name = "billStock";
            this.billStock.Size = new System.Drawing.Size(134, 20);
            this.billStock.TabIndex = 12;
            this.billStock.TextChanged += new System.EventHandler(this.billStock_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label2.Location = new System.Drawing.Point(205, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Selected Medicine";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label3.Location = new System.Drawing.Point(401, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Quantity";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label4.Location = new System.Drawing.Point(215, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Stock Left";
            // 
            // qtyup
            // 
            this.qtyup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.qtyup.FlatAppearance.BorderSize = 0;
            this.qtyup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.qtyup.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.qtyup.Image = ((System.Drawing.Image)(resources.GetObject("qtyup.Image")));
            this.qtyup.Location = new System.Drawing.Point(540, 105);
            this.qtyup.Name = "qtyup";
            this.qtyup.Size = new System.Drawing.Size(27, 29);
            this.qtyup.TabIndex = 14;
            this.qtyup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.qtyup.UseVisualStyleBackColor = true;
            this.qtyup.Click += new System.EventHandler(this.qtyup_Click);
            // 
            // qtydown
            // 
            this.qtydown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.qtydown.FlatAppearance.BorderSize = 0;
            this.qtydown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.qtydown.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.qtydown.Image = ((System.Drawing.Image)(resources.GetObject("qtydown.Image")));
            this.qtydown.Location = new System.Drawing.Point(569, 105);
            this.qtydown.Name = "qtydown";
            this.qtydown.Size = new System.Drawing.Size(27, 29);
            this.qtydown.TabIndex = 14;
            this.qtydown.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.qtydown.UseVisualStyleBackColor = true;
            this.qtydown.Click += new System.EventHandler(this.qtydown_Click);
            // 
            // newWindPanel
            // 
            this.newWindPanel.BackColor = System.Drawing.Color.Transparent;
            this.newWindPanel.Location = new System.Drawing.Point(186, 34);
            this.newWindPanel.Name = "newWindPanel";
            this.newWindPanel.Size = new System.Drawing.Size(722, 534);
            this.newWindPanel.TabIndex = 15;
            this.newWindPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.newWindPanel_Paint);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.Controls.Add(this.label16);
            this.panel3.Controls.Add(this.label15);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.allowedDiscountTxt);
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Controls.Add(this.billPrice);
            this.panel3.Controls.Add(this.totalAmountLabel);
            this.panel3.Controls.Add(this.createBillBtn);
            this.panel3.Controls.Add(this.mnufacDateDisplay);
            this.panel3.Controls.Add(this.expiryDateDisplay);
            this.panel3.Controls.Add(this.billCustMbl);
            this.panel3.Controls.Add(this.billCustNme);
            this.panel3.Controls.Add(this.billAmt);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.billStock);
            this.panel3.Controls.Add(billRstBtn);
            this.panel3.Controls.Add(billAddBtn);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.lbl67);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Location = new System.Drawing.Point(186, 33);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(723, 535);
            this.panel3.TabIndex = 15;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.newWindPanel_Paint);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(255)))), ((int)(((byte)(152)))));
            this.label16.Location = new System.Drawing.Point(553, 36);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(99, 29);
            this.label16.TabIndex = 1;
            this.label16.Text = "8:00 AM";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.LightCoral;
            this.label15.Location = new System.Drawing.Point(555, 7);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(91, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "2081-5-22";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(42)))), ((int)(((byte)(64)))));
            this.panel5.Controls.Add(this.label11);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.label13);
            this.panel5.Controls.Add(this.label14);
            this.panel5.Location = new System.Drawing.Point(477, 306);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(229, 152);
            this.panel5.TabIndex = 22;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label11.Location = new System.Drawing.Point(48, 116);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(139, 20);
            this.label11.TabIndex = 3;
            this.label11.Text = "Medicine Type : All";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(56, 70);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(127, 33);
            this.label12.TabIndex = 3;
            this.label12.Text = "10% Off";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.label13.Location = new System.Drawing.Point(15, 35);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(172, 29);
            this.label13.TabIndex = 3;
            this.label13.Text = "Ghatasthapna";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Nirmala UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label14.Location = new System.Drawing.Point(12, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(216, 25);
            this.label14.TabIndex = 3;
            this.label14.Text = "Ongoing Discount Event";
            // 
            // allowedDiscountTxt
            // 
            this.allowedDiscountTxt.Location = new System.Drawing.Point(219, 163);
            this.allowedDiscountTxt.Name = "allowedDiscountTxt";
            this.allowedDiscountTxt.Size = new System.Drawing.Size(134, 20);
            this.allowedDiscountTxt.TabIndex = 21;
            this.allowedDiscountTxt.TextChanged += new System.EventHandler(this.allowedDiscountTxt_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 290);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(423, 196);
            this.dataGridView1.TabIndex = 20;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // billPrice
            // 
            this.billPrice.Location = new System.Drawing.Point(22, 163);
            this.billPrice.Name = "billPrice";
            this.billPrice.Size = new System.Drawing.Size(134, 20);
            this.billPrice.TabIndex = 19;
            this.billPrice.TextChanged += new System.EventHandler(this.billPrice_TextChanged);
            // 
            // totalAmountLabel
            // 
            this.totalAmountLabel.AutoSize = true;
            this.totalAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalAmountLabel.ForeColor = System.Drawing.Color.Aqua;
            this.totalAmountLabel.Location = new System.Drawing.Point(21, 492);
            this.totalAmountLabel.Name = "totalAmountLabel";
            this.totalAmountLabel.Size = new System.Drawing.Size(44, 16);
            this.totalAmountLabel.TabIndex = 18;
            this.totalAmountLabel.Text = "Total :";
            // 
            // createBillBtn
            // 
            this.createBillBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createBillBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(126)))), ((int)(((byte)(249)))));
            this.createBillBtn.Location = new System.Drawing.Point(166, 492);
            this.createBillBtn.Name = "createBillBtn";
            this.createBillBtn.Size = new System.Drawing.Size(132, 37);
            this.createBillBtn.TabIndex = 17;
            this.createBillBtn.Text = "Create Bill";
            this.createBillBtn.UseVisualStyleBackColor = true;
            this.createBillBtn.Click += new System.EventHandler(this.createBillBtn_Click);
            // 
            // mnufacDateDisplay
            // 
            this.mnufacDateDisplay.Location = new System.Drawing.Point(219, 206);
            this.mnufacDateDisplay.Name = "mnufacDateDisplay";
            this.mnufacDateDisplay.Size = new System.Drawing.Size(134, 20);
            this.mnufacDateDisplay.TabIndex = 16;
            this.mnufacDateDisplay.TextChanged += new System.EventHandler(this.mnufacDateDisplay_TextChanged);
            // 
            // expiryDateDisplay
            // 
            this.expiryDateDisplay.Location = new System.Drawing.Point(21, 206);
            this.expiryDateDisplay.Name = "expiryDateDisplay";
            this.expiryDateDisplay.Size = new System.Drawing.Size(134, 20);
            this.expiryDateDisplay.TabIndex = 15;
            this.expiryDateDisplay.TextChanged += new System.EventHandler(this.expiryDateDisplay_TextChanged);
            // 
            // billCustMbl
            // 
            this.billCustMbl.Location = new System.Drawing.Point(219, 250);
            this.billCustMbl.Name = "billCustMbl";
            this.billCustMbl.Size = new System.Drawing.Size(135, 20);
            this.billCustMbl.TabIndex = 14;
            this.billCustMbl.TextChanged += new System.EventHandler(this.billCustMbl_TextChanged);
            // 
            // billCustNme
            // 
            this.billCustNme.Location = new System.Drawing.Point(20, 250);
            this.billCustNme.Name = "billCustNme";
            this.billCustNme.Size = new System.Drawing.Size(135, 20);
            this.billCustNme.TabIndex = 14;
            this.billCustNme.TextChanged += new System.EventHandler(this.billCustNme_TextChanged);
            // 
            // billAmt
            // 
            this.billAmt.Location = new System.Drawing.Point(22, 120);
            this.billAmt.Name = "billAmt";
            this.billAmt.Size = new System.Drawing.Size(134, 20);
            this.billAmt.TabIndex = 12;
            this.billAmt.TextChanged += new System.EventHandler(this.billAmt_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label8.Location = new System.Drawing.Point(19, 190);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Expiry Date";
            this.label8.Click += new System.EventHandler(this.label5_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label5.Location = new System.Drawing.Point(19, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Amount";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label9.Location = new System.Drawing.Point(216, 190);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(99, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Manufactured Date";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label7.Location = new System.Drawing.Point(216, 234);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Mobile Number";
            // 
            // lbl67
            // 
            this.lbl67.AutoSize = true;
            this.lbl67.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lbl67.Location = new System.Drawing.Point(216, 147);
            this.lbl67.Name = "lbl67";
            this.lbl67.Size = new System.Drawing.Size(89, 13);
            this.lbl67.TabIndex = 13;
            this.lbl67.Text = "Discount Allowed";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label6.Location = new System.Drawing.Point(18, 234);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Customer Name";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label10.Location = new System.Drawing.Point(17, 147);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(31, 13);
            this.label10.TabIndex = 13;
            this.label10.Text = "Price";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.panel4.Controls.Add(this.exitButton);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(908, 32);
            this.panel4.TabIndex = 16;
            this.panel4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel4_MouseDown_1);
            // 
            // dashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.ClientSize = new System.Drawing.Size(908, 571);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.qtydown);
            this.Controls.Add(this.qtyup);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.billSelecMed);
            this.Controls.Add(this.billQuant);
            this.Controls.Add(this.medSearchBtn);
            this.Controls.Add(this.medSearchText);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.newWindPanel);
            this.ForeColor = System.Drawing.Color.Green;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "dashBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "dashBoard";
            this.Load += new System.EventHandler(this.dashBoard_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button userButton;
        private System.Windows.Forms.Label greetUser;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.Button mngMedBtn;
        private System.Windows.Forms.Button customProfileBtn;
        private System.Windows.Forms.Button logOutBTN;
        private System.Windows.Forms.Button earnBtn;
        private System.Windows.Forms.Button adminBtn;
        private System.Windows.Forms.TextBox medSearchText;
        private System.Windows.Forms.Button medSearchBtn;
        private System.Windows.Forms.TextBox billQuant;
        private System.Windows.Forms.TextBox billSelecMed;
        private System.Windows.Forms.TextBox billStock;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button qtyup;
        private System.Windows.Forms.Button qtydown;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button billBtn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox billAmt;
        private System.Windows.Forms.TextBox billCustMbl;
        private System.Windows.Forms.TextBox billCustNme;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.Panel newWindPanel;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox mnufacDateDisplay;
        private System.Windows.Forms.TextBox expiryDateDisplay;
        private System.Windows.Forms.Button createBillBtn;
        private System.Windows.Forms.Label totalAmountLabel;
        private System.Windows.Forms.TextBox billPrice;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox allowedDiscountTxt;
        private System.Windows.Forms.Label lbl67;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
    }
}