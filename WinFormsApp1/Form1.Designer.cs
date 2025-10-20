namespace WinFormsApp1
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
            txtInput = new TextBox();
            cmbFromBase = new ComboBox();
            cmbToBase = new ComboBox();
            btnConvert = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(97, 71);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(150, 31);
            txtInput.TabIndex = 0;
            // 
            // cmbFromBase
            // 
            cmbFromBase.FormattingEnabled = true;
            cmbFromBase.Location = new Point(305, 71);
            cmbFromBase.Name = "cmbFromBase";
            cmbFromBase.Size = new Size(182, 33);
            cmbFromBase.TabIndex = 1;
            // 
            // cmbToBase
            // 
            cmbToBase.FormattingEnabled = true;
            cmbToBase.Location = new Point(547, 71);
            cmbToBase.Name = "cmbToBase";
            cmbToBase.Size = new Size(182, 33);
            cmbToBase.TabIndex = 2;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(305, 166);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(112, 34);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "button1";
            btnConvert.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(305, 318);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(59, 25);
            lblResult.TabIndex = 4;
            lblResult.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnConvert);
            Controls.Add(cmbToBase);
            Controls.Add(cmbFromBase);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private ComboBox cmbFromBase;
        private ComboBox cmbToBase;
        private Button btnConvert;
        private Label lblResult;
    }
}
