namespace MeuImc
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void CalcularButton_Clicked(object sender, EventArgs e)
        {
            double peso = Convert.ToDouble(PesoEntry.Text);
            double altura = Convert.ToDouble(AlturaEntry.Text);

            if (peso > 0 && altura > 0)
            {
                double imc = peso / (altura * altura);
                string classificacao = ClassificarIMC(imc);

                ResultadoLabel.Text = $"Seu IMC é {imc:F2}\nClassificação: {classificacao}";
            }
            else
            {
                ResultadoLabel.Text = "Por favor, insira valores válidos para peso e altura.";
            }
        }

        private string ClassificarIMC(double imc)
        {
            if (imc < 18.5)
                return "Abaixo do peso";
            else if (imc < 24.9)
                return "Peso normal";
            else if (imc < 29.9)
                return "Sobrepeso";
            else if (imc < 34.9)
                return "Obesidade grau I";
            else if (imc < 39.9)
                return "Obesidade grau II";
            else
                return "Obesidade grau III";
        }
    }
}
