namespace frmGitHubpry
{
    public partial class frmPrograma : Form
    {
        public frmPrograma()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btnPresionar_Click(object sender, EventArgs e)
        {
            frmBienvenida ventana = new frmBienvenida();
            ventana.ShowDialog();
        }
    }
}
