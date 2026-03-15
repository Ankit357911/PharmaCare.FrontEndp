namespace PharmaCare
{
    partial class customProForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(customProForm));
            this.customSearchBtn = new System.Windows.Forms.Button();
            this.customSerarchText = new System.Windows.Forms.TextBox();
            this.Earnings = new System.Windows.Forms.Label();
            this.cutomHisDGV = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cutomHisDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // customSearchBtn
            // 
            this.customSearchBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.customSearchBtn.FlatAppearance.BorderSize = 0;
            this.customSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.customSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("customSearchBtn.Image")));
            this.customSearchBtn.Location = new System.Drawing.Point(506, 38);
            this.customSearchBtn.Name = "customSearchBtn";
            this.customSearchBtn.Size = new System.Drawing.Size(46, 32);
            this.customSearchBtn.TabIndex = 11;
            this.customSearchBtn.UseVisualStyleBackColor = false;
            this.customSearchBtn.Click += new System.EventHandler(this.customSearchBtn_ClickAsync);
            // 
            // customSerarchText
            // 
            this.customSerarchText.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.customSerarchText.Location = new System.Drawing.Point(26, 44);
            this.customSerarchText.Name = "customSerarchText";
            this.customSerarchText.Size = new System.Drawing.Size(465, 20);
            this.customSerarchText.TabIndex = 10;
            this.customSerarchText.TextChanged += new System.EventHandler(this.customSerarchText_TextChangedAsync);
            // 
            // Earnings
            // 
            this.Earnings.AutoSize = true;
            this.Earnings.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Earnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.Earnings.Location = new System.Drawing.Point(10, 6);
            this.Earnings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Earnings.Name = "Earnings";
            this.Earnings.Size = new System.Drawing.Size(253, 33);
            this.Earnings.TabIndex = 16;
            this.Earnings.Text = "Recent Purchases";
            // 
            // cutomHisDGV
            // 
            this.cutomHisDGV.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.cutomHisDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.cutomHisDGV.Location = new System.Drawing.Point(26, 97);
            this.cutomHisDGV.Name = "cutomHisDGV";
            this.cutomHisDGV.Size = new System.Drawing.Size(663, 330);
            this.cutomHisDGV.TabIndex = 17;
            this.cutomHisDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.cutomHisDGV_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(161)))), ((int)(((byte)(176)))));
            this.label1.Location = new System.Drawing.Point(23, 430);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 13);
            this.label1.TabIndex = 18;
            this.label1.Text = "Note : Might Contain last Ten History of same customer";
            // 
            // customProForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(73)))));
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cutomHisDGV);
            this.Controls.Add(this.Earnings);
            this.Controls.Add(this.customSearchBtn);
            this.Controls.Add(this.customSerarchText);
            this.Name = "customProForm";
            this.Size = new System.Drawing.Size(722, 534);
            this.Load += new System.EventHandler(this.customProForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cutomHisDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button customSearchBtn;
        private System.Windows.Forms.TextBox customSerarchText;
        private System.Windows.Forms.Label Earnings;
        private System.Windows.Forms.DataGridView cutomHisDGV;
        private System.Windows.Forms.Label label1;
    }
}
