using IPokemon.PokemonControl;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Página en blanco está documentada en https://go.microsoft.com/fwlink/?LinkId=234238

namespace IPokemon
{
    /// <summary>
    /// Una página vacía que se puede usar de forma independiente o a la que se puede navegar dentro de un objeto Frame.
    /// </summary>
    public sealed partial class InfoPokemonPage : Page
    {
        public InfoPokemonPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is iPokemonAdapter pokemonParam)
            {
                
                MostrarDatosPokemon(pokemonParam);
            }
        }

        public void MostrarDatosPokemon(iPokemonAdapter pokemon)
        {
            UserControl control = null;
            switch (pokemon.Nombre)
            {
                case "Bulbasaur":
                    control = new BulbasaurRH();
                    break;
                case "Dunsparce":
                    control = new DunsparcePCA();
                    break;
                case "Gengar":
                    control = new GengarJMC();
                    break;
                case "Swablu":
                    control = new SwabluSCP();
                    break;
                case "Victini":
                    control = new VictiniLDM();
                    break;
                    // Agrega más casos según los UserControls disponibles
            }

            pokemonControlHost.Content = control;
            txtNombre.Text = pokemon.Nombre;
            txtCategoria.Text = pokemon.Categoria;
            txtTipo.Text = pokemon.Tipo;
            txtAltura.Text = pokemon.Altura.ToString();
            txtPeso.Text = pokemon.Peso.ToString();
            txtEvolucion.Text = pokemon.Evolucion;
            txtDescripcion.Text = pokemon.Descripcion;

            if (pokemon.IconosTipo != null && pokemon.IconosTipo.Count > 0)
            {
                icTipos.ItemsSource = pokemon.IconosTipo;
            }
        }
        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            // Volvemos a la página anterior
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
