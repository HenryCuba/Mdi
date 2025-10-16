namespace Mdi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuUsuario formuser = new MenuUsuario();
            formuser.MdiParent = this;
            formuser.Show();
        }

    }
}
