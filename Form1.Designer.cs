namespace AsynchronousCallsLecture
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
            button1 = new Button();
            txtX = new TextBox();
            txtY = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(343, 261);
            button1.Name = "button1";
            button1.Size = new Size(133, 34);
            button1.TabIndex = 0;
            button1.Text = "btnCalculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnCalculate_Click;
            // 
            // txtX
            // 
            txtX.Location = new Point(460, 203);
            txtX.Name = "txtX";
            txtX.Size = new Size(150, 31);
            txtX.TabIndex = 1;
            // 
            // txtY
            // 
            txtY.Location = new Point(232, 203);
            txtY.Name = "txtY";
            txtY.Size = new Size(150, 31);
            txtY.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtY);
            Controls.Add(txtX);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtX;
        private TextBox txtY;
    }
}
