namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }


        private async void Button_Clicked(object sender, EventArgs e)
        {
            double etanol = Convert.ToDouble(txt_etanol.Text);
            double gasolina = Convert.ToDouble(txt_gasolina.Text);

            string marca = picker_marca.SelectedItem.ToString();
            string modelo = picker_modelo.SelectedItem.ToString();

            string resultado;

            if (etanol <= gasolina * 0.7)
            {
                resultado = "Etanol compensa para seu " + marca + " " + modelo;
            }
            else
            {
                resultado = "Gasolina compensa para seu " + marca + " " + modelo;
            }

            await DisplayAlert("Resultado", resultado, "OK");
        }


    }
}
