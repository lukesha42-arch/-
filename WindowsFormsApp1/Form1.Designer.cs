namespace WindowsFormsApp1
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
            this.btnUp = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnMove1 = new System.Windows.Forms.Button();
            this.btnMove2 = new System.Windows.Forms.Button();
            this.btnMove3 = new System.Windows.Forms.Button();
            this.textBox = new System.Windows.Forms.TextBox();
            this.btnGetS = new System.Windows.Forms.Button();
            this.btnSetS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUp
            // 
            this.btnUp.Location = new System.Drawing.Point(637, 304);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(75, 29);
            this.btnUp.TabIndex = 0;
            this.btnUp.Text = "Up";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.Location = new System.Drawing.Point(562, 349);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(77, 32);
            this.btnLeft.TabIndex = 1;
            this.btnLeft.Text = "Left";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnRight
            // 
            this.btnRight.Location = new System.Drawing.Point(711, 349);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(75, 32);
            this.btnRight.TabIndex = 2;
            this.btnRight.Text = "Right";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // btnDown
            // 
            this.btnDown.Location = new System.Drawing.Point(637, 398);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(75, 29);
            this.btnDown.TabIndex = 3;
            this.btnDown.Text = "Down";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnMove1
            // 
            this.btnMove1.Location = new System.Drawing.Point(310, 84);
            this.btnMove1.Name = "btnMove1";
            this.btnMove1.Size = new System.Drawing.Size(75, 30);
            this.btnMove1.TabIndex = 4;
            this.btnMove1.Tag = "1";
            this.btnMove1.Text = "move 1";
            this.btnMove1.UseVisualStyleBackColor = true;
            // 
            // btnMove2
            // 
            this.btnMove2.Location = new System.Drawing.Point(310, 175);
            this.btnMove2.Name = "btnMove2";
            this.btnMove2.Size = new System.Drawing.Size(75, 32);
            this.btnMove2.TabIndex = 5;
            this.btnMove2.Tag = "1";
            this.btnMove2.Text = "move 2";
            this.btnMove2.UseVisualStyleBackColor = true;
            // 
            // btnMove3
            // 
            this.btnMove3.Location = new System.Drawing.Point(418, 129);
            this.btnMove3.Name = "btnMove3";
            this.btnMove3.Size = new System.Drawing.Size(86, 30);
            this.btnMove3.TabIndex = 6;
            this.btnMove3.Tag = "1";
            this.btnMove3.Text = "move 3";
            this.btnMove3.UseVisualStyleBackColor = true;
            // 
            // textBox
            // 
            this.textBox.Location = new System.Drawing.Point(43, 31);
            this.textBox.Name = "textBox";
            this.textBox.Size = new System.Drawing.Size(168, 26);
            this.textBox.TabIndex = 8;
            this.textBox.Tag = "1";
            // 
            // btnGetS
            // 
            this.btnGetS.Location = new System.Drawing.Point(43, 84);
            this.btnGetS.Name = "btnGetS";
            this.btnGetS.Size = new System.Drawing.Size(75, 35);
            this.btnGetS.TabIndex = 9;
            this.btnGetS.Tag = "1";
            this.btnGetS.Text = "GetS";
            this.btnGetS.UseVisualStyleBackColor = true;
            // 
            // btnSetS
            // 
            this.btnSetS.Location = new System.Drawing.Point(43, 134);
            this.btnSetS.Name = "btnSetS";
            this.btnSetS.Size = new System.Drawing.Size(75, 33);
            this.btnSetS.TabIndex = 10;
            this.btnSetS.Tag = "1";
            this.btnSetS.Text = "SetS";
            this.btnSetS.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 462);
            this.Controls.Add(this.btnSetS);
            this.Controls.Add(this.btnGetS);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.btnMove3);
            this.Controls.Add(this.btnMove2);
            this.Controls.Add(this.btnMove1);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.btnRight);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.btnUp);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnMove1;
        private System.Windows.Forms.Button btnMove2;
        private System.Windows.Forms.Button btnMove3;
        private System.Windows.Forms.TextBox textBox;
        private System.Windows.Forms.Button btnGetS;
        private System.Windows.Forms.Button btnSetS;
    }
}

