namespace labos2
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
            TextBoxOdmor = new Label();
            TextBoxRad = new Label();
            StartButton = new Button();
            ResetButton = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            TextBoxTimer = new Label();
            SuspendLayout();
            // 
            // TextBoxOdmor
            // 
            TextBoxOdmor.AutoSize = true;
            TextBoxOdmor.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            TextBoxOdmor.Location = new Point(648, 48);
            TextBoxOdmor.Name = "TextBoxOdmor";
            TextBoxOdmor.Size = new Size(77, 28);
            TextBoxOdmor.TabIndex = 0;
            TextBoxOdmor.Text = "Odmor";
            // 
            // TextBoxRad
            // 
            TextBoxRad.AutoSize = true;
            TextBoxRad.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 238);
            TextBoxRad.Location = new Point(113, 59);
            TextBoxRad.Name = "TextBoxRad";
            TextBoxRad.Size = new Size(48, 28);
            TextBoxRad.TabIndex = 1;
            TextBoxRad.Text = "Rad";
            // 
            // StartButton
            // 
            StartButton.Location = new Point(12, 352);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(149, 38);
            StartButton.TabIndex = 2;
            StartButton.Text = "Start/Stop";
            StartButton.UseVisualStyleBackColor = true;
            // 
            // ResetButton
            // 
            ResetButton.Location = new Point(648, 352);
            ResetButton.Name = "ResetButton";
            ResetButton.Size = new Size(140, 38);
            ResetButton.TabIndex = 3;
            ResetButton.Text = "Reset";
            ResetButton.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(83, 90);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(635, 90);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 5;
            // 
            // TextBoxTimer
            // 
            TextBoxTimer.Font = new Font("Segoe UI", 35F);
            TextBoxTimer.Location = new Point(311, 201);
            TextBoxTimer.Name = "TextBoxTimer";
            TextBoxTimer.Size = new Size(120, 60);
            TextBoxTimer.TabIndex = 6;
            TextBoxTimer.Text = "25:00";
            TextBoxTimer.TextAlign = ContentAlignment.TopCenter;
            TextBoxTimer.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TextBoxTimer);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(ResetButton);
            Controls.Add(StartButton);
            Controls.Add(TextBoxRad);
            Controls.Add(TextBoxOdmor);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TextBoxOdmor;
        private Label TextBoxRad;
        private Button StartButton;
        private Button ResetButton;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label TextBoxTimer;
    }
}
