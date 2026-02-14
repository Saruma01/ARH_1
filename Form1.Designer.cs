namespace ARH1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtStartIP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEndIP = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNetworkAddress = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBroadcastAddress = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMacAddress = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNetworkMask = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Начальный IP:";
            // 
            // txtStartIP
            // 
            this.txtStartIP.Location = new System.Drawing.Point(110, 12);
            this.txtStartIP.Name = "txtStartIP";
            this.txtStartIP.Size = new System.Drawing.Size(200, 20);
            this.txtStartIP.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Конечный IP:";
            // 
            // txtEndIP
            // 
            this.txtEndIP.Location = new System.Drawing.Point(110, 38);
            this.txtEndIP.Name = "txtEndIP";
            this.txtEndIP.Size = new System.Drawing.Size(200, 20);
            this.txtEndIP.TabIndex = 3;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(110, 64);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(200, 23);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "Рассчитать параметры сети";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Адрес сети:";
            // 
            // txtNetworkAddress
            // 
            this.txtNetworkAddress.Location = new System.Drawing.Point(110, 97);
            this.txtNetworkAddress.Name = "txtNetworkAddress";
            this.txtNetworkAddress.ReadOnly = true;
            this.txtNetworkAddress.Size = new System.Drawing.Size(200, 20);
            this.txtNetworkAddress.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Broadcast адрес:";
            // 
            // txtBroadcastAddress
            // 
            this.txtBroadcastAddress.Location = new System.Drawing.Point(110, 123);
            this.txtBroadcastAddress.Name = "txtBroadcastAddress";
            this.txtBroadcastAddress.ReadOnly = true;
            this.txtBroadcastAddress.Size = new System.Drawing.Size(200, 20);
            this.txtBroadcastAddress.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 152);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "MAC-адрес:";
            // 
            // txtMacAddress
            // 
            this.txtMacAddress.Location = new System.Drawing.Point(110, 149);
            this.txtMacAddress.Name = "txtMacAddress";
            this.txtMacAddress.ReadOnly = true;
            this.txtMacAddress.Size = new System.Drawing.Size(200, 20);
            this.txtMacAddress.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 178);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Маска сети:";
            // 
            // txtNetworkMask
            // 
            this.txtNetworkMask.Location = new System.Drawing.Point(110, 175);
            this.txtNetworkMask.Name = "txtNetworkMask";
            this.txtNetworkMask.ReadOnly = true;
            this.txtNetworkMask.Size = new System.Drawing.Size(200, 20);
            this.txtNetworkMask.TabIndex = 12;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(324, 211);
            this.Controls.Add(this.txtNetworkMask);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtMacAddress);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtBroadcastAddress);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtNetworkAddress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtEndIP);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtStartIP);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Калькулятор параметров сети";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtStartIP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEndIP;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNetworkAddress;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtBroadcastAddress;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMacAddress;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNetworkMask;
    }
}

