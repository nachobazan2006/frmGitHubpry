namespace frmGitHubpry
{
    partial class frmPrograma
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
            btnPresionar = new Button();
            lblTitulo = new Label();
            SuspendLayout();
            // 
            // btnPresionar
            // 
            btnPresionar.Location = new Point(281, 268);
            btnPresionar.Name = "btnPresionar";
            btnPresionar.Size = new Size(226, 98);
            btnPresionar.TabIndex = 0;
            btnPresionar.Text = "Presionar";
            btnPresionar.UseVisualStyleBackColor = true;
            btnPresionar.Click += btnPresionar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 48F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(142, 26);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(515, 86);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Presione el boton";
            // 
            // frmPrograma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitulo);
            Controls.Add(btnPresionar);
            Name = "frmPrograma";
            Text = "Formulario de GitHub";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPresionar;
        private Label lblTitulo;
    }
}
