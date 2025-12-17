namespace WinFormsApp2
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
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            lblCount = new Label();
            lblSum = new Label();
            lblAverage = new Label();
            lblMin = new Label();
            lblMax = new Label();
            button2 = new Button();
            textBox2 = new TextBox();
            btnShow = new Button();
            txtResult = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(25, 61);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(216, 349);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 28);
            label1.Name = "label1";
            label1.Size = new Size(135, 25);
            label1.TabIndex = 1;
            label1.Text = "กรอกข้อมูลตัวเลข";
            // 
            // button1
            // 
            button1.BackColor = Color.Khaki;
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(247, 61);
            button1.Name = "button1";
            button1.Size = new Size(109, 43);
            button1.TabIndex = 2;
            button1.Text = "ประมวลผล";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(247, 123);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(109, 28);
            lblCount.TabIndex = 3;
            lblCount.Text = "จำนวนข้อมูล";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSum.Location = new Point(292, 161);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(64, 28);
            lblSum.TabIndex = 4;
            lblSum.Text = "ผลรวม";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAverage.Location = new Point(285, 199);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(71, 28);
            lblAverage.TabIndex = 5;
            lblAverage.Text = "ค่าเฉลี่ย";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMin.Location = new Point(279, 284);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(77, 28);
            lblMin.TabIndex = 7;
            lblMin.Text = "ค่าต่ำสุด";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMax.Location = new Point(281, 242);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(75, 28);
            lblMax.TabIndex = 8;
            lblMax.Text = "ค่าสูงสุด";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Location = new Point(497, 279);
            button2.Name = "button2";
            button2.Size = new Size(161, 66);
            button2.TabIndex = 9;
            button2.Text = "ทดสอบ Array 2 มิติ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.Location = new Point(384, 351);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(409, 288);
            textBox2.TabIndex = 10;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.Aquamarine;
            btnShow.Location = new Point(930, 279);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(161, 66);
            btnShow.TabIndex = 11;
            btnShow.Text = "ShowArray";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(800, 351);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(443, 288);
            txtResult.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1249, 651);
            Controls.Add(txtResult);
            Controls.Add(btnShow);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(lblMax);
            Controls.Add(lblMin);
            Controls.Add(lblAverage);
            Controls.Add(lblSum);
            Controls.Add(lblCount);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "ทดสอบการใช้งาน Arry";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button button1;
        private Label lblCount;
        private Label lblSum;
        private Label lblAverage;
        private Label label2;
        private Label lblMin;
        private Label lblMax;
        private Button button2;
        private TextBox textBox2;
        private Button btnShow;
        private TextBox txtResult;
    }
}
