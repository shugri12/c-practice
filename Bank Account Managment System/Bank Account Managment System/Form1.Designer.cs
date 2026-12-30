namespace Bank_Account_Managment_System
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.l = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtdatacretaed = new System.Windows.Forms.TextBox();
            this.txtaccountname = new System.Windows.Forms.TextBox();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btndeled = new System.Windows.Forms.Button();
            this.tntotal = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtaccounid = new System.Windows.Forms.TextBox();
            this.btnread = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.label1.Location = new System.Drawing.Point(180, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(903, 63);
            this.label1.TabIndex = 0;
            this.label1.Text = "banka account managment system";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(244, 40);
            this.label2.TabIndex = 1;
            this.label2.Text = "ACCOUNT ID";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(583, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(298, 40);
            this.label3.TabIndex = 2;
            this.label3.Text = "DATE CREATED";
            // 
            // l
            // 
            this.l.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.l.Location = new System.Drawing.Point(583, 76);
            this.l.Name = "l";
            this.l.Size = new System.Drawing.Size(310, 40);
            this.l.TabIndex = 3;
            this.l.Text = "ACCOUNT NAME";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(202, 40);
            this.label5.TabIndex = 4;
            this.label5.Text = "DEPOSIT";
            // 
            // txtdatacretaed
            // 
            this.txtdatacretaed.Location = new System.Drawing.Point(980, 118);
            this.txtdatacretaed.Name = "txtdatacretaed";
            this.txtdatacretaed.Size = new System.Drawing.Size(185, 26);
            this.txtdatacretaed.TabIndex = 6;
            // 
            // txtaccountname
            // 
            this.txtaccountname.Location = new System.Drawing.Point(980, 75);
            this.txtaccountname.Name = "txtaccountname";
            this.txtaccountname.Size = new System.Drawing.Size(185, 26);
            this.txtaccountname.TabIndex = 7;
            // 
            // txtdeposit
            // 
            this.txtdeposit.Location = new System.Drawing.Point(332, 132);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(185, 26);
            this.txtdeposit.TabIndex = 8;
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.SeaGreen;
            this.btnsave.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnsave.Location = new System.Drawing.Point(21, 229);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(164, 64);
            this.btnsave.TabIndex = 9;
            this.btnsave.Text = "SAVE";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnupdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnupdate.Location = new System.Drawing.Point(191, 229);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(164, 64);
            this.btnupdate.TabIndex = 10;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.DarkGray;
            this.btnclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnclear.Location = new System.Drawing.Point(531, 229);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(164, 64);
            this.btnclear.TabIndex = 11;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btndeled
            // 
            this.btndeled.BackColor = System.Drawing.Color.Crimson;
            this.btndeled.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndeled.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btndeled.Location = new System.Drawing.Point(361, 229);
            this.btndeled.Name = "btndeled";
            this.btndeled.Size = new System.Drawing.Size(164, 64);
            this.btndeled.TabIndex = 12;
            this.btndeled.Text = "DELETE";
            this.btndeled.UseVisualStyleBackColor = false;
            this.btndeled.Click += new System.EventHandler(this.btndeled_Click);
            // 
            // tntotal
            // 
            this.tntotal.BackColor = System.Drawing.Color.SeaGreen;
            this.tntotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tntotal.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.tntotal.Location = new System.Drawing.Point(701, 235);
            this.tntotal.Name = "tntotal";
            this.tntotal.Size = new System.Drawing.Size(277, 53);
            this.tntotal.TabIndex = 13;
            this.tntotal.Text = "TOTAL COUNT";
            this.tntotal.UseVisualStyleBackColor = false;
            this.tntotal.Click += new System.EventHandler(this.button5_Click);
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(572, 306);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(298, 40);
            this.label6.TabIndex = 14;
            this.label6.Text = "TOtal count";
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Location = new System.Drawing.Point(796, 306);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(182, 51);
            this.lbltotal.TabIndex = 15;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 373);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1093, 272);
            this.dataGridView1.TabIndex = 16;
            // 
            // txtaccounid
            // 
            this.txtaccounid.Location = new System.Drawing.Point(332, 86);
            this.txtaccounid.Name = "txtaccounid";
            this.txtaccounid.Size = new System.Drawing.Size(185, 26);
            this.txtaccounid.TabIndex = 17;
            // 
            // btnread
            // 
            this.btnread.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnread.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnread.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnread.Location = new System.Drawing.Point(1001, 235);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(296, 58);
            this.btnread.TabIndex = 18;
            this.btnread.Text = "load(data reader)";
            this.btnread.UseVisualStyleBackColor = false;
            this.btnread.Click += new System.EventHandler(this.btnread_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1334, 636);
            this.Controls.Add(this.btnread);
            this.Controls.Add(this.txtaccounid);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tntotal);
            this.Controls.Add(this.btndeled);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtdeposit);
            this.Controls.Add(this.txtaccountname);
            this.Controls.Add(this.txtdatacretaed);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.l);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label l;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtdatacretaed;
        private System.Windows.Forms.TextBox txtaccountname;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndeled;
        private System.Windows.Forms.Button tntotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtaccounid;
        private System.Windows.Forms.Button btnread;
    }
}

