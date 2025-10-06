namespace MiniProyecto_AG
{
    public partial class MainPage : ContentPage
    {
        
        public MainPage()
        {
            InitializeComponent();
        }
        private void Numero_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            Pantalla.Text += boton.Text;
        }

        private void Operador_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            string texto = Pantalla.Text;

            if (string.IsNullOrEmpty(texto))
                return;

            char ultimo = texto.Last();

            if ("+-*/%".Contains(ultimo))
                return;

            Pantalla.Text += boton.Text;
        }
        private void Punto_Clicked(object sender, EventArgs e)
        {
            string texto = Pantalla.Text;
            string[] partes = texto.Split(new char[] { '+', '-', '*', '/', '%' });

            string ultimaParte = partes.Last();

            if (ultimaParte.Contains("."))
                return;

            Pantalla.Text += ".";
        }
        private void BorrarTodo_Clicked(object sender, EventArgs e)
        {
            Pantalla.Text = string.Empty;
        }
        private void BorrarUltimo_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Pantalla.Text))
                Pantalla.Text = Pantalla.Text.Substring(0, Pantalla.Text.Length - 1);
        }

        private async void Igual_Clicked(object sender, EventArgs e)
        {
            try
            {
                string expresion = Pantalla.Text;

                if (expresion.Any(c => !char.IsDigit(c) && !"+-*/.%".Contains(c) && c != '.'))
                {
                    await DisplayAlert("Error", "Solo números y operadores válidos.", "OK");
                    return;
                }

                if (expresion.Contains("/0"))
                {
                    await DisplayAlert("Error", "No se puede dividir entre cero.", "OK");
                    return;
                }

                var resultado = new System.Data.DataTable().Compute(expresion, null);
                Pantalla.Text = Convert.ToDouble(resultado).ToString();
            }
            catch
            {
                await DisplayAlert("Error", "Expresión inválida.", "OK");
            }
        }
    }

}

    }

}
