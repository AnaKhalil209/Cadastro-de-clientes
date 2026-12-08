namespace SistemaMecanica_MNR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            //Compara o contéudo de dois campos de texto ao mesmo tempo
            if (txtLogin.Text == "ana" && txtSenha.Text == "skz")
            {
                telaInicial menu = new telaInicial();
                menu.ShowDialog();

                this.Hide();
            }
        }
    }
}
