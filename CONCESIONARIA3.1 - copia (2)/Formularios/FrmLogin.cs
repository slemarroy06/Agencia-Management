namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Aquí harías tu validación real con la base de datos...
            bool usuarioValido = true;

            if (usuarioValido)
            {
                this.Hide(); // Esconde el Login sin cerrar la aplicación

                // Abre el formulario principal (el de los botones)
                FrmMenu menu = new FrmMenu();
                menu.ShowDialog();

                this.Close(); // Cierra definitivamente el Login al salir del menú
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }
    }
}
