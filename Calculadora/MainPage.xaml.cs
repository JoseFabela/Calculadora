namespace Calculadora
{
    public partial class MainPage : ContentPage
    {
        double x;
        string operacionSeleccionada;
        public MainPage()
        {
            InitializeComponent();
        }

        private void Btn_Clicked(object sender, EventArgs e)
        {
            TxtNumero.Text+=((Button)sender).Text;
        }

        private void BtnOperacion_Clicked(object sender, EventArgs e)
        {
           
            operacionSeleccionada=((Button)sender).Text;
            x=Convert.ToDouble(TxtNumero.Text);
            TxtNumero.Text="";
        }

        private void BtnIgual_Clicked(object sender, EventArgs e)
        {
            double y;
            y=Convert.ToDouble(TxtNumero.Text);
            Calculadora calc=new Calculadora();
            calc.X=x;
            calc.Y=y;
            calc.Operacion=operacionSeleccionada;
            TxtNumero.Text=calc.RealizarCalculo().ToString();
        }

        private void BtnClear_Clicked(object sender, EventArgs e)
        {
            TxtNumero.Text="";
            x = 0;
            operacionSeleccionada = string.Empty;
        }

        private void BtnBorrar_Clicked(object sender, EventArgs e)
        {
            TxtNumero.Text=TxtNumero.Text.Length>0?TxtNumero.Text.Substring(0,TxtNumero.Text.Length-1):"";
        }
    }

}
