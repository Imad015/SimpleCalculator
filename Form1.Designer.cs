namespace Calculator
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
            this.Screen = new System.Windows.Forms.TextBox();
            this.Plus = new System.Windows.Forms.Button();
            this.sub = new System.Windows.Forms.Button();
            this.multi = new System.Windows.Forms.Button();
            this.div = new System.Windows.Forms.Button();
            this.Result = new System.Windows.Forms.Button();
            this.doubleZero = new System.Windows.Forms.Button();
            this.dout = new System.Windows.Forms.Button();
            this.zero = new System.Windows.Forms.Button();
            this.one = new System.Windows.Forms.Button();
            this.two = new System.Windows.Forms.Button();
            this.three = new System.Windows.Forms.Button();
            this.four = new System.Windows.Forms.Button();
            this.five = new System.Windows.Forms.Button();
            this.sex = new System.Windows.Forms.Button();
            this.seven = new System.Windows.Forms.Button();
            this.eaet = new System.Windows.Forms.Button();
            this.nighin = new System.Windows.Forms.Button();
            this.clear = new System.Windows.Forms.Button();
            this.Ac = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Screen
            // 
            this.Screen.Location = new System.Drawing.Point(21, 36);
            this.Screen.Multiline = true;
            this.Screen.Name = "Screen";
            this.Screen.ReadOnly = true;
            this.Screen.Size = new System.Drawing.Size(662, 214);
            this.Screen.TabIndex = 0;
            // 
            // Plus
            // 
            this.Plus.Location = new System.Drawing.Point(572, 722);
            this.Plus.Name = "Plus";
            this.Plus.Size = new System.Drawing.Size(124, 106);
            this.Plus.TabIndex = 1;
            this.Plus.Tag = "+";
            this.Plus.Text = "+";
            this.Plus.UseVisualStyleBackColor = true;
            this.Plus.Click += new System.EventHandler(this.Click_Operation);
            // 
            // sub
            // 
            this.sub.Location = new System.Drawing.Point(572, 583);
            this.sub.Name = "sub";
            this.sub.Size = new System.Drawing.Size(124, 106);
            this.sub.TabIndex = 2;
            this.sub.Tag = "-";
            this.sub.Text = "-";
            this.sub.UseVisualStyleBackColor = true;
            this.sub.Click += new System.EventHandler(this.Click_Operation);
            // 
            // multi
            // 
            this.multi.Location = new System.Drawing.Point(572, 442);
            this.multi.Name = "multi";
            this.multi.Size = new System.Drawing.Size(124, 106);
            this.multi.TabIndex = 3;
            this.multi.Tag = "*";
            this.multi.Text = "X";
            this.multi.UseVisualStyleBackColor = true;
            this.multi.Click += new System.EventHandler(this.Click_Operation);
            // 
            // div
            // 
            this.div.Location = new System.Drawing.Point(572, 302);
            this.div.Name = "div";
            this.div.Size = new System.Drawing.Size(124, 106);
            this.div.TabIndex = 4;
            this.div.Tag = "div";
            this.div.Text = "/";
            this.div.UseVisualStyleBackColor = true;
            this.div.Click += new System.EventHandler(this.Click_Operation);
            // 
            // Result
            // 
            this.Result.Location = new System.Drawing.Point(428, 722);
            this.Result.Name = "Result";
            this.Result.Size = new System.Drawing.Size(124, 106);
            this.Result.TabIndex = 5;
            this.Result.Tag = "Result";
            this.Result.Text = "=";
            this.Result.UseVisualStyleBackColor = true;
            this.Result.Click += new System.EventHandler(this.Result_Click);
            // 
            // doubleZero
            // 
            this.doubleZero.Location = new System.Drawing.Point(285, 722);
            this.doubleZero.Name = "doubleZero";
            this.doubleZero.Size = new System.Drawing.Size(124, 106);
            this.doubleZero.TabIndex = 6;
            this.doubleZero.Tag = "00";
            this.doubleZero.Text = "00";
            this.doubleZero.UseVisualStyleBackColor = true;
            this.doubleZero.Click += new System.EventHandler(this.Click);
            // 
            // dout
            // 
            this.dout.Location = new System.Drawing.Point(4, 722);
            this.dout.Name = "dout";
            this.dout.Size = new System.Drawing.Size(124, 106);
            this.dout.TabIndex = 7;
            this.dout.Tag = "dout";
            this.dout.Text = ".";
            this.dout.UseVisualStyleBackColor = true;
            this.dout.Click += new System.EventHandler(this.Click_dout);
            // 
            // zero
            // 
            this.zero.Location = new System.Drawing.Point(145, 722);
            this.zero.Name = "zero";
            this.zero.Size = new System.Drawing.Size(124, 106);
            this.zero.TabIndex = 8;
            this.zero.Tag = "0";
            this.zero.Text = "0";
            this.zero.UseVisualStyleBackColor = true;
            this.zero.Click += new System.EventHandler(this.Click);
            // 
            // one
            // 
            this.one.Location = new System.Drawing.Point(145, 583);
            this.one.Name = "one";
            this.one.Size = new System.Drawing.Size(124, 106);
            this.one.TabIndex = 9;
            this.one.Tag = "1";
            this.one.Text = "1";
            this.one.UseVisualStyleBackColor = true;
            this.one.Click += new System.EventHandler(this.Click);
            // 
            // two
            // 
            this.two.Location = new System.Drawing.Point(285, 583);
            this.two.Name = "two";
            this.two.Size = new System.Drawing.Size(124, 106);
            this.two.TabIndex = 10;
            this.two.Tag = "2";
            this.two.Text = "2";
            this.two.UseVisualStyleBackColor = true;
            this.two.Click += new System.EventHandler(this.Click);
            // 
            // three
            // 
            this.three.Location = new System.Drawing.Point(428, 583);
            this.three.Name = "three";
            this.three.Size = new System.Drawing.Size(124, 106);
            this.three.TabIndex = 11;
            this.three.Tag = "3";
            this.three.Text = "3";
            this.three.UseVisualStyleBackColor = true;
            this.three.Click += new System.EventHandler(this.Click);
            // 
            // four
            // 
            this.four.Location = new System.Drawing.Point(145, 442);
            this.four.Name = "four";
            this.four.Size = new System.Drawing.Size(124, 106);
            this.four.TabIndex = 12;
            this.four.Tag = "4";
            this.four.Text = "4";
            this.four.UseVisualStyleBackColor = true;
            this.four.Click += new System.EventHandler(this.Click);
            // 
            // five
            // 
            this.five.Location = new System.Drawing.Point(285, 442);
            this.five.Name = "five";
            this.five.Size = new System.Drawing.Size(124, 106);
            this.five.TabIndex = 13;
            this.five.Tag = "5";
            this.five.Text = "5";
            this.five.UseVisualStyleBackColor = true;
            this.five.Click += new System.EventHandler(this.Click);
            // 
            // sex
            // 
            this.sex.Location = new System.Drawing.Point(428, 442);
            this.sex.Name = "sex";
            this.sex.Size = new System.Drawing.Size(124, 106);
            this.sex.TabIndex = 14;
            this.sex.Tag = "6";
            this.sex.Text = "6";
            this.sex.UseVisualStyleBackColor = true;
            this.sex.Click += new System.EventHandler(this.Click);
            // 
            // seven
            // 
            this.seven.Location = new System.Drawing.Point(145, 302);
            this.seven.Name = "seven";
            this.seven.Size = new System.Drawing.Size(124, 106);
            this.seven.TabIndex = 15;
            this.seven.Tag = "7";
            this.seven.Text = "7";
            this.seven.UseVisualStyleBackColor = true;
            this.seven.Click += new System.EventHandler(this.Click);
            // 
            // eaet
            // 
            this.eaet.Location = new System.Drawing.Point(285, 302);
            this.eaet.Name = "eaet";
            this.eaet.Size = new System.Drawing.Size(124, 106);
            this.eaet.TabIndex = 16;
            this.eaet.Tag = "8";
            this.eaet.Text = "8";
            this.eaet.UseVisualStyleBackColor = true;
            this.eaet.Click += new System.EventHandler(this.Click);
            // 
            // nighin
            // 
            this.nighin.Location = new System.Drawing.Point(428, 302);
            this.nighin.Name = "nighin";
            this.nighin.Size = new System.Drawing.Size(124, 106);
            this.nighin.TabIndex = 17;
            this.nighin.Tag = "9";
            this.nighin.Text = "9";
            this.nighin.UseVisualStyleBackColor = true;
            this.nighin.Click += new System.EventHandler(this.Click);
            // 
            // clear
            // 
            this.clear.Location = new System.Drawing.Point(4, 583);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(124, 106);
            this.clear.TabIndex = 18;
            this.clear.Text = "clear";
            this.clear.UseVisualStyleBackColor = true;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // Ac
            // 
            this.Ac.Location = new System.Drawing.Point(4, 302);
            this.Ac.Name = "Ac";
            this.Ac.Size = new System.Drawing.Size(124, 246);
            this.Ac.TabIndex = 19;
            this.Ac.Tag = "AC";
            this.Ac.Text = "Ac";
            this.Ac.UseVisualStyleBackColor = true;
            this.Ac.Click += new System.EventHandler(this.Ac_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(708, 840);
            this.Controls.Add(this.Ac);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.nighin);
            this.Controls.Add(this.eaet);
            this.Controls.Add(this.seven);
            this.Controls.Add(this.sex);
            this.Controls.Add(this.five);
            this.Controls.Add(this.four);
            this.Controls.Add(this.three);
            this.Controls.Add(this.two);
            this.Controls.Add(this.one);
            this.Controls.Add(this.zero);
            this.Controls.Add(this.dout);
            this.Controls.Add(this.doubleZero);
            this.Controls.Add(this.Result);
            this.Controls.Add(this.div);
            this.Controls.Add(this.multi);
            this.Controls.Add(this.sub);
            this.Controls.Add(this.Plus);
            this.Controls.Add(this.Screen);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Screen;
        private System.Windows.Forms.Button Plus;
        private System.Windows.Forms.Button sub;
        private System.Windows.Forms.Button multi;
        private System.Windows.Forms.Button div;
        private System.Windows.Forms.Button Result;
        private System.Windows.Forms.Button doubleZero;
        private System.Windows.Forms.Button dout;
        private System.Windows.Forms.Button zero;
        private System.Windows.Forms.Button one;
        private System.Windows.Forms.Button two;
        private System.Windows.Forms.Button three;
        private System.Windows.Forms.Button four;
        private System.Windows.Forms.Button five;
        private System.Windows.Forms.Button sex;
        private System.Windows.Forms.Button seven;
        private System.Windows.Forms.Button eaet;
        private System.Windows.Forms.Button nighin;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button Ac;
    }
}

