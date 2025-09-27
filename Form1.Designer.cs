namespace baitap1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtN = new TextBox();
            btnTinh = new Button();
            btnThoat = new Button();
            label2 = new Label();
            txtTong = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 27);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhập n:";
            label1.Click += label1_Click;
            // 
            // txtN
            // 
            txtN.Location = new Point(92, 24);
            txtN.Name = "txtN";
            txtN.Size = new Size(319, 23);
            txtN.TabIndex = 1;
            txtN.TextChanged += textBox1_TextChanged;
            // 
            // btnTinh
            // 
            btnTinh.Location = new Point(255, 126);
            btnTinh.Name = "btnTinh";
            btnTinh.Size = new Size(75, 23);
            btnTinh.TabIndex = 4;
            btnTinh.Text = "Tính";
            btnTinh.UseVisualStyleBackColor = true;
            btnTinh.Click += btnTinh_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(336, 126);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 81);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 6;
            label2.Text = "Tổng:";
            // 
            // txtTong
            // 
            txtTong.Location = new Point(92, 78);
            txtTong.Name = "txtTong";
            txtTong.Size = new Size(319, 23);
            txtTong.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtTong);
            Controls.Add(label2);
            Controls.Add(btnThoat);
            Controls.Add(btnTinh);
            Controls.Add(txtN);
            Controls.Add(label1);
            Name = "Form1";
            Text = "BaiTap01";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtN;
        private Button btnTinh;
        private Button btnThoat;
        private Label label2;
        private TextBox txtTong;
    }
}
