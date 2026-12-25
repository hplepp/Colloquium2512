namespace Colloquium
{
    partial class Main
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
            menuStrip1 = new MenuStrip();
            стоянкаToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            labelCarNum = new Label();
            textBoxCarNum = new TextBox();
            textBoxEnterH = new TextBox();
            textBoxEnterM = new TextBox();
            buttonEnter = new Button();
            label1 = new Label();
            label2 = new Label();
            buttonExit = new Button();
            textBoxExitM = new TextBox();
            textBoxExitH = new TextBox();
            label3 = new Label();
            label4 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            listBox1 = new ListBox();
            label5 = new Label();
            label6 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { стоянкаToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // стоянкаToolStripMenuItem
            // 
            стоянкаToolStripMenuItem.Name = "стоянкаToolStripMenuItem";
            стоянкаToolStripMenuItem.Size = new Size(79, 24);
            стоянкаToolStripMenuItem.Text = "Стоянка";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // labelCarNum
            // 
            labelCarNum.AutoSize = true;
            labelCarNum.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelCarNum.Location = new Point(12, 28);
            labelCarNum.Name = "labelCarNum";
            labelCarNum.Size = new Size(124, 20);
            labelCarNum.TabIndex = 1;
            labelCarNum.Text = "Номер машины:";
            // 
            // textBoxCarNum
            // 
            textBoxCarNum.Location = new Point(12, 51);
            textBoxCarNum.Name = "textBoxCarNum";
            textBoxCarNum.Size = new Size(125, 27);
            textBoxCarNum.TabIndex = 2;
            // 
            // textBoxEnterH
            // 
            textBoxEnterH.Location = new Point(185, 51);
            textBoxEnterH.Name = "textBoxEnterH";
            textBoxEnterH.Size = new Size(27, 27);
            textBoxEnterH.TabIndex = 3;
            // 
            // textBoxEnterM
            // 
            textBoxEnterM.Location = new Point(236, 51);
            textBoxEnterM.Name = "textBoxEnterM";
            textBoxEnterM.Size = new Size(27, 27);
            textBoxEnterM.TabIndex = 4;
            // 
            // buttonEnter
            // 
            buttonEnter.Location = new Point(269, 51);
            buttonEnter.Name = "buttonEnter";
            buttonEnter.Size = new Size(94, 30);
            buttonEnter.TabIndex = 5;
            buttonEnter.Text = "Въезд";
            buttonEnter.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(218, 54);
            label1.Name = "label1";
            label1.Size = new Size(12, 20);
            label1.TabIndex = 6;
            label1.Text = ":";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(451, 54);
            label2.Name = "label2";
            label2.Size = new Size(12, 20);
            label2.TabIndex = 10;
            label2.Text = ":";
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(502, 47);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(94, 34);
            buttonExit.TabIndex = 9;
            buttonExit.Text = "Выезд";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += button1_Click;
            // 
            // textBoxExitM
            // 
            textBoxExitM.Location = new Point(469, 51);
            textBoxExitM.Name = "textBoxExitM";
            textBoxExitM.Size = new Size(27, 27);
            textBoxExitM.TabIndex = 8;
            textBoxExitM.TextChanged += textBox4_TextChanged;
            // 
            // textBoxExitH
            // 
            textBoxExitH.Location = new Point(418, 51);
            textBoxExitH.Name = "textBoxExitH";
            textBoxExitH.Size = new Size(27, 27);
            textBoxExitH.TabIndex = 7;
            textBoxExitH.TextChanged += textBox5_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(185, 28);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 11;
            label3.Text = "Въезд (чч:мм):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(418, 28);
            label4.Name = "label4";
            label4.Size = new Size(110, 20);
            label4.TabIndex = 12;
            label4.Text = "Выезд (чч:мм):";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(13, 98);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(107, 24);
            radioButton1.TabIndex = 13;
            radioButton1.TabStop = true;
            radioButton1.Text = "По номеру";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(126, 98);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(116, 24);
            radioButton2.TabIndex = 14;
            radioButton2.TabStop = true;
            radioButton2.Text = "По времени";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(247, 98);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(116, 24);
            radioButton3.TabIndex = 15;
            radioButton3.TabStop = true;
            radioButton3.Text = "По времени";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(369, 98);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(54, 24);
            radioButton4.TabIndex = 16;
            radioButton4.TabStop = true;
            radioButton4.Text = "Все";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(429, 98);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(107, 24);
            radioButton5.TabIndex = 17;
            radioButton5.TabStop = true;
            radioButton5.Text = "На стоянке";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Location = new Point(542, 98);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(79, 24);
            radioButton6.TabIndex = 18;
            radioButton6.TabStop = true;
            radioButton6.Text = "Уехали";
            radioButton6.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 128);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(776, 364);
            listBox1.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(13, 508);
            label5.Name = "label5";
            label5.Size = new Size(106, 20);
            label5.TabIndex = 20;
            label5.Text = "На стоянке: 0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            label6.Location = new Point(162, 508);
            label6.Name = "label6";
            label6.Size = new Size(94, 18);
            label6.TabIndex = 21;
            label6.Text = "Выручка: 0";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(listBox1);
            Controls.Add(radioButton6);
            Controls.Add(radioButton5);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonExit);
            Controls.Add(textBoxExitM);
            Controls.Add(textBoxExitH);
            Controls.Add(label1);
            Controls.Add(buttonEnter);
            Controls.Add(textBoxEnterM);
            Controls.Add(textBoxEnterH);
            Controls.Add(textBoxCarNum);
            Controls.Add(labelCarNum);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Main";
            Text = "Автостоянка";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem стоянкаToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private Label labelCarNum;
        private TextBox textBoxCarNum;
        private TextBox textBoxEnterH;
        private TextBox textBoxEnterM;
        private Button buttonEnter;
        private Label label1;
        private Label label2;
        private Button buttonExit;
        private TextBox textBoxExitM;
        private TextBox textBoxExitH;
        private Label label3;
        private Label label4;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private ListBox listBox1;
        private Label label5;
        private Label label6;
    }
}
