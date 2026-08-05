namespace DescontoApp01
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            float fPreco = Convert.ToSingle(txPreco.Text);
            float fDesconto = Convert.ToSingle(txDesconto.Text);
            float fNovoPreco = fPreco - (fPreco * fDesconto / 100);
            txNovoValor.Text = String.Format("{0:f2}", fNovoPreco);
        }
    }
}

