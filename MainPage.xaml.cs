using DataBinding_PELP.Modelos;

namespace DataBinding_PELP
{
    public partial class MainPage : ContentPage
    {
        Persona persona = new Persona();
        public MainPage()
        {
            InitializeComponent();

            persona = new Persona
            {
                Nombre = "Paúl",
                NumCel = "6441760070",
                Direccion = "Cd. Obregón"
            };

            BindingContext = persona;
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            persona.Nombre = "elpaul99x";
            persona.NumCel = "6441404726";
            persona.Direccion = "si";

            //Binding personaBinding = new Binding();

            //personaBinding.Source = persona;
            //personaBinding.Path = "Nombre";

            //txtNombre.SetBinding(Label.TextProperty, personaBinding);
        }
    }

}
