namespace Calculator
{
    partial class Calculator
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
            this.allAnswerBox = new System.Windows.Forms.TextBox();
            this.answerBox = new System.Windows.Forms.TextBox();
            this.acBtn = new System.Windows.Forms.Button();
            this.percentageBtn = new System.Windows.Forms.Button();
            this.divideBtn = new System.Windows.Forms.Button();
            this.multiBtn = new System.Windows.Forms.Button();
            this.subBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            this.solutionBtn = new System.Windows.Forms.Button();
            this.dotBtn = new System.Windows.Forms.Button();
            this.nineBtn = new System.Windows.Forms.Button();
            this.sixBtn = new System.Windows.Forms.Button();
            this.threeBtn = new System.Windows.Forms.Button();
            this.doubleZeroBtn = new System.Windows.Forms.Button();
            this.eightBtn = new System.Windows.Forms.Button();
            this.fiveBtn = new System.Windows.Forms.Button();
            this.twoBtn = new System.Windows.Forms.Button();
            this.zeroBtn = new System.Windows.Forms.Button();
            this.sevenBtn = new System.Windows.Forms.Button();
            this.fourBtn = new System.Windows.Forms.Button();
            this.oneBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // allAnswerBox
            // 
            this.allAnswerBox.BackColor = System.Drawing.SystemColors.Info;
            this.allAnswerBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.allAnswerBox.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.allAnswerBox.Location = new System.Drawing.Point(13, 17);
            this.allAnswerBox.Name = "allAnswerBox";
            this.allAnswerBox.ReadOnly = true;
            this.allAnswerBox.Size = new System.Drawing.Size(218, 13);
            this.allAnswerBox.TabIndex = 0;
            this.allAnswerBox.Text = "0";
            this.allAnswerBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // answerBox
            // 
            this.answerBox.BackColor = System.Drawing.SystemColors.Info;
            this.answerBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.answerBox.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answerBox.Location = new System.Drawing.Point(13, 42);
            this.answerBox.Name = "answerBox";
            this.answerBox.ReadOnly = true;
            this.answerBox.Size = new System.Drawing.Size(218, 19);
            this.answerBox.TabIndex = 1;
            this.answerBox.Text = "0";
            this.answerBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // acBtn
            // 
            this.acBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.acBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.acBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.acBtn.Location = new System.Drawing.Point(69, 85);
            this.acBtn.Name = "acBtn";
            this.acBtn.Size = new System.Drawing.Size(52, 50);
            this.acBtn.TabIndex = 2;
            this.acBtn.Text = "AC";
            this.acBtn.UseVisualStyleBackColor = false;
            this.acBtn.Click += new System.EventHandler(this.AcBtn_Click);
            // 
            // percentageBtn
            // 
            this.percentageBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.percentageBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.percentageBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.percentageBtn.Location = new System.Drawing.Point(126, 85);
            this.percentageBtn.Name = "percentageBtn";
            this.percentageBtn.Size = new System.Drawing.Size(50, 50);
            this.percentageBtn.TabIndex = 3;
            this.percentageBtn.Text = "%";
            this.percentageBtn.UseVisualStyleBackColor = false;
            this.percentageBtn.Click += new System.EventHandler(this.PercentageBtn_Click);
            // 
            // divideBtn
            // 
            this.divideBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.divideBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.divideBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.divideBtn.Location = new System.Drawing.Point(181, 85);
            this.divideBtn.Name = "divideBtn";
            this.divideBtn.Size = new System.Drawing.Size(50, 50);
            this.divideBtn.TabIndex = 4;
            this.divideBtn.Text = "/";
            this.divideBtn.UseVisualStyleBackColor = false;
            this.divideBtn.Click += new System.EventHandler(this.DivideBtn_Click);
            // 
            // multiBtn
            // 
            this.multiBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.multiBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.multiBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.multiBtn.Location = new System.Drawing.Point(180, 141);
            this.multiBtn.Name = "multiBtn";
            this.multiBtn.Size = new System.Drawing.Size(51, 50);
            this.multiBtn.TabIndex = 5;
            this.multiBtn.Text = "*";
            this.multiBtn.UseVisualStyleBackColor = false;
            this.multiBtn.Click += new System.EventHandler(this.MultiBtn_Click);
            // 
            // subBtn
            // 
            this.subBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.subBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.subBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subBtn.Location = new System.Drawing.Point(181, 197);
            this.subBtn.Name = "subBtn";
            this.subBtn.Size = new System.Drawing.Size(51, 50);
            this.subBtn.TabIndex = 6;
            this.subBtn.Text = "-";
            this.subBtn.UseVisualStyleBackColor = false;
            this.subBtn.Click += new System.EventHandler(this.SubBtn_Click);
            // 
            // addBtn
            // 
            this.addBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.addBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addBtn.Location = new System.Drawing.Point(181, 253);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(51, 50);
            this.addBtn.TabIndex = 7;
            this.addBtn.Text = "+";
            this.addBtn.UseVisualStyleBackColor = false;
            this.addBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // solutionBtn
            // 
            this.solutionBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.solutionBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.solutionBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.solutionBtn.Location = new System.Drawing.Point(181, 309);
            this.solutionBtn.Name = "solutionBtn";
            this.solutionBtn.Size = new System.Drawing.Size(51, 50);
            this.solutionBtn.TabIndex = 8;
            this.solutionBtn.Text = "=";
            this.solutionBtn.UseVisualStyleBackColor = false;
            this.solutionBtn.Click += new System.EventHandler(this.SolutionBtn_Click);
            // 
            // dotBtn
            // 
            this.dotBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.dotBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dotBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dotBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dotBtn.Location = new System.Drawing.Point(125, 309);
            this.dotBtn.Name = "dotBtn";
            this.dotBtn.Size = new System.Drawing.Size(51, 50);
            this.dotBtn.TabIndex = 12;
            this.dotBtn.Text = ".";
            this.dotBtn.UseVisualStyleBackColor = false;
            this.dotBtn.Click += new System.EventHandler(this.DotBtn_Click);
            // 
            // nineBtn
            // 
            this.nineBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.nineBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nineBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nineBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.nineBtn.Location = new System.Drawing.Point(125, 253);
            this.nineBtn.Name = "nineBtn";
            this.nineBtn.Size = new System.Drawing.Size(51, 50);
            this.nineBtn.TabIndex = 11;
            this.nineBtn.Text = "9";
            this.nineBtn.UseVisualStyleBackColor = false;
            this.nineBtn.Click += new System.EventHandler(this.NineBtn_Click);
            // 
            // sixBtn
            // 
            this.sixBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.sixBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sixBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sixBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sixBtn.Location = new System.Drawing.Point(125, 197);
            this.sixBtn.Name = "sixBtn";
            this.sixBtn.Size = new System.Drawing.Size(51, 50);
            this.sixBtn.TabIndex = 10;
            this.sixBtn.Text = "6";
            this.sixBtn.UseVisualStyleBackColor = false;
            this.sixBtn.Click += new System.EventHandler(this.SixBtn_Click);
            // 
            // threeBtn
            // 
            this.threeBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.threeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.threeBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.threeBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.threeBtn.Location = new System.Drawing.Point(125, 141);
            this.threeBtn.Name = "threeBtn";
            this.threeBtn.Size = new System.Drawing.Size(51, 50);
            this.threeBtn.TabIndex = 9;
            this.threeBtn.Text = "3";
            this.threeBtn.UseVisualStyleBackColor = false;
            this.threeBtn.Click += new System.EventHandler(this.ThreeBtn_Click);
            // 
            // doubleZeroBtn
            // 
            this.doubleZeroBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.doubleZeroBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.doubleZeroBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.doubleZeroBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.doubleZeroBtn.Location = new System.Drawing.Point(69, 309);
            this.doubleZeroBtn.Name = "doubleZeroBtn";
            this.doubleZeroBtn.Size = new System.Drawing.Size(51, 50);
            this.doubleZeroBtn.TabIndex = 16;
            this.doubleZeroBtn.Text = "00";
            this.doubleZeroBtn.UseVisualStyleBackColor = false;
            this.doubleZeroBtn.Click += new System.EventHandler(this.DoubleZeroBtn_Click);
            // 
            // eightBtn
            // 
            this.eightBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.eightBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eightBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eightBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.eightBtn.Location = new System.Drawing.Point(69, 253);
            this.eightBtn.Name = "eightBtn";
            this.eightBtn.Size = new System.Drawing.Size(51, 50);
            this.eightBtn.TabIndex = 15;
            this.eightBtn.Text = "8";
            this.eightBtn.UseVisualStyleBackColor = false;
            this.eightBtn.Click += new System.EventHandler(this.EightBtn_Click);
            // 
            // fiveBtn
            // 
            this.fiveBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.fiveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fiveBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fiveBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.fiveBtn.Location = new System.Drawing.Point(69, 197);
            this.fiveBtn.Name = "fiveBtn";
            this.fiveBtn.Size = new System.Drawing.Size(51, 50);
            this.fiveBtn.TabIndex = 14;
            this.fiveBtn.Text = "5";
            this.fiveBtn.UseVisualStyleBackColor = false;
            this.fiveBtn.Click += new System.EventHandler(this.FiveBtn_Click);
            // 
            // twoBtn
            // 
            this.twoBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.twoBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.twoBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.twoBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.twoBtn.Location = new System.Drawing.Point(70, 141);
            this.twoBtn.Name = "twoBtn";
            this.twoBtn.Size = new System.Drawing.Size(51, 50);
            this.twoBtn.TabIndex = 13;
            this.twoBtn.Text = "2";
            this.twoBtn.UseVisualStyleBackColor = false;
            this.twoBtn.Click += new System.EventHandler(this.TwoBtn_Click);
            // 
            // zeroBtn
            // 
            this.zeroBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.zeroBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.zeroBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zeroBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.zeroBtn.Location = new System.Drawing.Point(13, 309);
            this.zeroBtn.Name = "zeroBtn";
            this.zeroBtn.Size = new System.Drawing.Size(51, 50);
            this.zeroBtn.TabIndex = 20;
            this.zeroBtn.Text = "0";
            this.zeroBtn.UseVisualStyleBackColor = false;
            this.zeroBtn.Click += new System.EventHandler(this.ZeroBtn_Click);
            // 
            // sevenBtn
            // 
            this.sevenBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.sevenBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sevenBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sevenBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sevenBtn.Location = new System.Drawing.Point(13, 253);
            this.sevenBtn.Name = "sevenBtn";
            this.sevenBtn.Size = new System.Drawing.Size(51, 50);
            this.sevenBtn.TabIndex = 19;
            this.sevenBtn.Text = "7";
            this.sevenBtn.UseVisualStyleBackColor = false;
            this.sevenBtn.Click += new System.EventHandler(this.SevenBtn_Click);
            // 
            // fourBtn
            // 
            this.fourBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.fourBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fourBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fourBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.fourBtn.Location = new System.Drawing.Point(13, 197);
            this.fourBtn.Name = "fourBtn";
            this.fourBtn.Size = new System.Drawing.Size(51, 50);
            this.fourBtn.TabIndex = 18;
            this.fourBtn.Text = "4";
            this.fourBtn.UseVisualStyleBackColor = false;
            this.fourBtn.Click += new System.EventHandler(this.FourBtn_Click);
            // 
            // oneBtn
            // 
            this.oneBtn.BackColor = System.Drawing.SystemColors.HotTrack;
            this.oneBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.oneBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.oneBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.oneBtn.Location = new System.Drawing.Point(13, 141);
            this.oneBtn.Name = "oneBtn";
            this.oneBtn.Size = new System.Drawing.Size(51, 50);
            this.oneBtn.TabIndex = 17;
            this.oneBtn.Text = "1";
            this.oneBtn.UseVisualStyleBackColor = false;
            this.oneBtn.Click += new System.EventHandler(this.OneBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.Gainsboro;
            this.deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.Location = new System.Drawing.Point(13, 85);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(52, 50);
            this.deleteBtn.TabIndex = 21;
            this.deleteBtn.Text = "DEL";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.Location = new System.Drawing.Point(13, 17);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(218, 51);
            this.panel1.TabIndex = 22;
            // 
            // Calculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(244, 371);
            this.Controls.Add(this.answerBox);
            this.Controls.Add(this.allAnswerBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.zeroBtn);
            this.Controls.Add(this.sevenBtn);
            this.Controls.Add(this.fourBtn);
            this.Controls.Add(this.oneBtn);
            this.Controls.Add(this.doubleZeroBtn);
            this.Controls.Add(this.eightBtn);
            this.Controls.Add(this.fiveBtn);
            this.Controls.Add(this.twoBtn);
            this.Controls.Add(this.dotBtn);
            this.Controls.Add(this.nineBtn);
            this.Controls.Add(this.sixBtn);
            this.Controls.Add(this.threeBtn);
            this.Controls.Add(this.solutionBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.subBtn);
            this.Controls.Add(this.multiBtn);
            this.Controls.Add(this.divideBtn);
            this.Controls.Add(this.percentageBtn);
            this.Controls.Add(this.acBtn);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Calculator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox allAnswerBox;
        private System.Windows.Forms.TextBox answerBox;
        private System.Windows.Forms.Button acBtn;
        private System.Windows.Forms.Button percentageBtn;
        private System.Windows.Forms.Button divideBtn;
        private System.Windows.Forms.Button multiBtn;
        private System.Windows.Forms.Button subBtn;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Button solutionBtn;
        private System.Windows.Forms.Button dotBtn;
        private System.Windows.Forms.Button nineBtn;
        private System.Windows.Forms.Button sixBtn;
        private System.Windows.Forms.Button threeBtn;
        private System.Windows.Forms.Button doubleZeroBtn;
        private System.Windows.Forms.Button eightBtn;
        private System.Windows.Forms.Button fiveBtn;
        private System.Windows.Forms.Button twoBtn;
        private System.Windows.Forms.Button zeroBtn;
        private System.Windows.Forms.Button sevenBtn;
        private System.Windows.Forms.Button fourBtn;
        private System.Windows.Forms.Button oneBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Panel panel1;
    }
}

