namespace dz2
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
            TextBox_bottom = new TextBox();
            label1 = new Label();
            label2 = new Label();
            TextBox_top = new TextBox();
            listBox_Prime = new ListBox();
            btn_Start = new Button();
            btn_Stop = new Button();
            listBox_Finabochi = new ListBox();
            btn_Start2 = new Button();
            label3 = new Label();
            label4 = new Label();
            btn_Stop2 = new Button();
            SuspendLayout();
            // 
            // TextBox_bottom
            // 
            TextBox_bottom.Location = new Point(192, 43);
            TextBox_bottom.Name = "TextBox_bottom";
            TextBox_bottom.Size = new Size(154, 27);
            TextBox_bottom.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 44);
            label1.Name = "label1";
            label1.Size = new Size(144, 26);
            label1.TabIndex = 1;
            label1.Text = "Нижня межа";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 132);
            label2.Name = "label2";
            label2.Size = new Size(148, 26);
            label2.TabIndex = 2;
            label2.Text = "Верхня межа";
            // 
            // TextBox_top
            // 
            TextBox_top.Location = new Point(192, 135);
            TextBox_top.Name = "TextBox_top";
            TextBox_top.Size = new Size(154, 27);
            TextBox_top.TabIndex = 3;
            // 
            // listBox_Prime
            // 
            listBox_Prime.Font = new Font("Segoe UI Variable Display", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox_Prime.FormattingEnabled = true;
            listBox_Prime.Location = new Point(406, 99);
            listBox_Prime.Name = "listBox_Prime";
            listBox_Prime.Size = new Size(198, 221);
            listBox_Prime.TabIndex = 4;
            // 
            // btn_Start
            // 
            btn_Start.Location = new Point(406, 340);
            btn_Start.Name = "btn_Start";
            btn_Start.Size = new Size(157, 54);
            btn_Start.TabIndex = 5;
            btn_Start.Text = "Почати";
            btn_Start.UseVisualStyleBackColor = true;
            btn_Start.Click += btn_Start_Click;
            // 
            // btn_Stop
            // 
            btn_Stop.Location = new Point(406, 400);
            btn_Stop.Name = "btn_Stop";
            btn_Stop.Size = new Size(157, 54);
            btn_Stop.TabIndex = 6;
            btn_Stop.Text = "Зупинити";
            btn_Stop.UseVisualStyleBackColor = true;
            btn_Stop.Click += btn_Stop_Click;
            // 
            // listBox_Finabochi
            // 
            listBox_Finabochi.Font = new Font("Segoe UI Variable Display", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox_Finabochi.FormattingEnabled = true;
            listBox_Finabochi.Location = new Point(640, 99);
            listBox_Finabochi.Name = "listBox_Finabochi";
            listBox_Finabochi.Size = new Size(198, 221);
            listBox_Finabochi.TabIndex = 7;
            // 
            // btn_Start2
            // 
            btn_Start2.Location = new Point(640, 340);
            btn_Start2.Name = "btn_Start2";
            btn_Start2.Size = new Size(157, 54);
            btn_Start2.TabIndex = 8;
            btn_Start2.Text = "Почати";
            btn_Start2.UseVisualStyleBackColor = true;
            btn_Start2.Click += btn_Start2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(406, 44);
            label3.Name = "label3";
            label3.Size = new Size(148, 26);
            label3.TabIndex = 9;
            label3.Text = "Прост1 числа";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(640, 44);
            label4.Name = "label4";
            label4.Size = new Size(121, 26);
            label4.TabIndex = 10;
            label4.Text = "Ф1набочч1";
            // 
            // btn_Stop2
            // 
            btn_Stop2.Location = new Point(640, 400);
            btn_Stop2.Name = "btn_Stop2";
            btn_Stop2.Size = new Size(157, 54);
            btn_Stop2.TabIndex = 11;
            btn_Stop2.Text = "Зупинити";
            btn_Stop2.UseVisualStyleBackColor = true;
            btn_Stop2.Click += btn_Stop2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 533);
            Controls.Add(btn_Stop2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btn_Start2);
            Controls.Add(listBox_Finabochi);
            Controls.Add(btn_Stop);
            Controls.Add(btn_Start);
            Controls.Add(listBox_Prime);
            Controls.Add(TextBox_top);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(TextBox_bottom);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBox_bottom;
        private Label label1;
        private Label label2;
        private TextBox TextBox_top;
        private ListBox listBox_Prime;
        private Button btn_Start;
        private Button btn_Stop;
        private ListBox listBox_Finabochi;
        private Button btn_Start2;
        private Label label3;
        private Label label4;
        private Button btn_Stop2;
    }
}
