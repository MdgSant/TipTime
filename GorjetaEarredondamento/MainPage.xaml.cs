namespace GorjetaEarredondamento
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private void QuinzeporcBnt_Clicked(object sender, EventArgs e)
        {
            PorcentagemSlider.Value = 15;
        }

        private void VinteporcBnt_Clicked(object sender, EventArgs e)
        {
            PorcentagemSlider.Value = 20;
        }


        private void PorcentagemSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double valor = Convert.ToDouble(ValorTotalEntry.Text);
            double porcetagem = e.NewValue;
            double gorjeta = valor * (porcetagem / 100);
            double valorFinal = valor + gorjeta;
            double gorjetaArredondada = Math.Round(gorjeta);
            double valorArredondado = Math.Round(valorFinal);
            PorcetagemGorjetaLabel.Text = porcetagem.ToString("F1");//F1 signifca basicamente  f = formato de numero fixo e 1 é a quantidade de casas
           


            ValorGorjetaLabel.Text = $"Gorjeta: {gorjetaArredondada:C}";
            ValorTotalLabel.Text = $"Total com Gorgejta: {valorArredondado:C}";
        }

        private void ArredondarBaixoBnt_Clicked(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(ValorTotalEntry.Text);
            double arredondado = Math.Floor(valor / 10) * 10;//exemplo, se eu coloque 87, ele faria 87/10 e isso daria 8,7 agora ficou do seguinte jeito Math.Floor(8,7), logo da isso vira 8, depois multiplica isso por 10, pra voltar o numero arredondado certinho
            ValorTotalEntry.Text = arredondado.ToString();
        }

        private void ArredondarCimaBnt_Clicked(object sender, EventArgs e)
        {
            double valor = Convert.ToDouble(ValorTotalEntry.Text);
            double arredondado = Math.Ceiling(valor / 10) * 10;//mesma logica do de cima, a diferença é q o Math.Ceiling arredonda pra cima
            ValorTotalEntry.Text = arredondado.ToString();//basicamente o arredondado guarda o 80, mas o 80 ainda é numero, e o ValorTotalEntry.Text é so string, ent por isso tem que fazer o toString
        }
    }

}
