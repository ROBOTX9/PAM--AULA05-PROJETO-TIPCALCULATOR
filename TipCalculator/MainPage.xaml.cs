namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Calculator_Clicked(object sender, EventArgs e)
        {
            // double refeicao = Convert.ToDouble(RefeicaoEntry.Text);
            double refeicao = Double.Parse(RefeicaoEntry.Text);

            double porcentagem = Double.Parse(PorcentagemEntry.Text);

            int qtdpessoas = Int32.Parse(QuantidadeEntry.Text);

            double gorjeta = refeicao * (porcentagem / 100);
            double valortotal = refeicao + gorjeta;
            double valorPorPessoa = valortotal / qtdpessoas;

            GorjetaEntry.Text = gorjeta.ToString();
            ValorEntry.Text = valorPorPessoa.ToString();
            TotalEntry.Text = valortotal.ToString();
        }
    }
}
