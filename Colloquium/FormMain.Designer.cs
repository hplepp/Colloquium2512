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
            panelSort = new Panel();
            panelFilter = new Panel();
            radioButtonNum = new RadioButton();
            radioButtonTime = new RadioButton();
            radioButtonAll = new RadioButton();
            radioButtonPark = new RadioButton();
            radioButtonQuit = new RadioButton();
            listBoxCars = new ListBox();
            labelCarsCount = new Label();
            labelProfit = new Label();
            menuStrip1.SuspendLayout();
            panelSort.SuspendLayout();
            panelFilter.SuspendLayout();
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
            labelCarNum.Location = new Point(13, 28);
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
            buttonEnter.Click += buttonEnter_Click;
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
            buttonExit.Click += buttonExit_Click;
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
            // panelSort
            // 
            panelSort.Location = new Point(5, 92);
            panelSort.Name = "panelSort";
            panelSort.Size = new Size(240, 34);
            panelSort.TabIndex = 13;
            // 
            // panelFilter
            // 
            panelFilter.Location = new Point(245, 92);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(265, 34);
            panelFilter.TabIndex = 14;
            // 
            // radioButtonNum
            // 
            radioButtonNum.AutoSize = true;
            radioButtonNum.Location = new Point(8, 6);
            radioButtonNum.Name = "radioButtonNum";
            radioButtonNum.Size = new Size(107, 24);
            radioButtonNum.TabIndex = 13;
            radioButtonNum.TabStop = true;
            radioButtonNum.Text = "По номеру";
            radioButtonNum.UseVisualStyleBackColor = true;
            // 
            // radioButtonTime
            // 
            radioButtonTime.AutoSize = true;
            radioButtonTime.Location = new Point(121, 6);
            radioButtonTime.Name = "radioButtonTime";
            radioButtonTime.Size = new Size(116, 24);
            radioButtonTime.TabIndex = 14;
            radioButtonTime.TabStop = true;
            radioButtonTime.Text = "По времени";
            radioButtonTime.UseVisualStyleBackColor = true;
            // 
            // radioButtonAll
            // 
            radioButtonAll.AutoSize = true;
            radioButtonAll.Location = new Point(4, 6);
            radioButtonAll.Name = "radioButtonAll";
            radioButtonAll.Size = new Size(54, 24);
            radioButtonAll.TabIndex = 16;
            radioButtonAll.TabStop = true;
            radioButtonAll.Text = "Все";
            radioButtonAll.UseVisualStyleBackColor = true;
            // 
            // radioButtonPark
            // 
            radioButtonPark.AutoSize = true;
            radioButtonPark.Location = new Point(64, 6);
            radioButtonPark.Name = "radioButtonPark";
            radioButtonPark.Size = new Size(107, 24);
            radioButtonPark.TabIndex = 17;
            radioButtonPark.TabStop = true;
            radioButtonPark.Text = "На стоянке";
            radioButtonPark.UseVisualStyleBackColor = true;
            // 
            // radioButtonQuit
            // 
            radioButtonQuit.AutoSize = true;
            radioButtonQuit.Location = new Point(177, 6);
            radioButtonQuit.Name = "radioButtonQuit";
            radioButtonQuit.Size = new Size(79, 24);
            radioButtonQuit.TabIndex = 18;
            radioButtonQuit.TabStop = true;
            radioButtonQuit.Text = "Уехали";
            radioButtonQuit.UseVisualStyleBackColor = true;
            // 
            // listBoxCars
            // 
            listBoxCars.FormattingEnabled = true;
            listBoxCars.Location = new Point(12, 128);
            listBoxCars.Name = "listBoxCars";
            listBoxCars.Size = new Size(776, 364);
            listBoxCars.TabIndex = 19;
            // 
            // labelCarsCount
            // 
            labelCarsCount.AutoSize = true;
            labelCarsCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelCarsCount.Location = new Point(13, 508);
            labelCarsCount.Name = "labelCarsCount";
            labelCarsCount.Size = new Size(106, 20);
            labelCarsCount.TabIndex = 20;
            labelCarsCount.Text = "На стоянке: 0";
            // 
            // labelProfit
            // 
            labelProfit.AutoSize = true;
            labelProfit.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            labelProfit.Location = new Point(162, 508);
            labelProfit.Name = "labelProfit";
            labelProfit.Size = new Size(94, 18);
            labelProfit.TabIndex = 21;
            labelProfit.Text = "Выручка: 0";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            panelSort.Controls.Add(radioButtonNum);
            panelSort.Controls.Add(radioButtonTime);
            panelFilter.Controls.Add(radioButtonAll);
            panelFilter.Controls.Add(radioButtonPark);
            panelFilter.Controls.Add(radioButtonQuit);
            Controls.Add(labelProfit);
            Controls.Add(labelCarsCount);
            Controls.Add(listBoxCars);
            Controls.Add(panelFilter);
            Controls.Add(panelSort);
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
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Main";
            Text = "Автостоянка";
            Load += Main_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelSort.ResumeLayout(false);
            panelSort.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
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
        private Panel panelSort;
        private Panel panelFilter;
        private RadioButton radioButtonNum;
        private RadioButton radioButtonTime;
        private RadioButton radioButtonAll;
        private RadioButton radioButtonPark;
        private RadioButton radioButtonQuit;
        private ListBox listBoxCars;
        private Label labelCarsCount;
        private Label labelProfit;
    }
}
