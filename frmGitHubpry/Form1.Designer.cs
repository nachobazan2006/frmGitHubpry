namespace frmGitHubpry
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
            btnNube = new Button();
            SuspendLayout();
            // 
            // btnNube
            // 
            btnNube.Location = new Point(281, 156);
            btnNube.Name = "btnNube";
            btnNube.Size = new Size(226, 98);
            btnNube.TabIndex = 0;
            btnNube.Text = "cab";
            btnNube.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNube);
            Name = "Form1";
            Text = "Formulario de GitHub";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnNube;
    }
}
