using IPokemon;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace IPokemon
{
    public sealed partial class PokedexPage : Page
    {
        // Cambiamos de Pokemon a iPokemon
        private List<iPokemonAdapter> todos;
        private List<iPokemonAdapter> filtrados;

        public PokedexPage()
        {
            this.InitializeComponent();
            CargarPokemon();
        }

        // Define a concrete implementation of the iPokemonAdapter interface  
        public class PokemonAdapter : iPokemonAdapter
        {
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public string Imagen { get; set; }
            public List<string> IconosTipo { get; set; }
            public string Descripcion { get; set; }
            public string Evolucion { get; set; }
            public string Categoria { get; set; }
            public double Altura { get; set; }
            public double Peso { get; set; }
        }

        // Replace instances of iPokemonAdapter with PokemonAdapter in the CargarPokemon method  
        private void CargarPokemon()
        {
            todos = new List<iPokemonAdapter>
           {
                
                new PokemonAdapter {
                       Nombre = "Bulbasaur",
                       Tipo = "Planta/Veneno",
                       Imagen = "ms-appx:///Assets/Pokedex/bulbasaur.png",
                       IconosTipo = new List<string>
                       {
                           "ms-appx:///Assets/Tipo_P/Tipo_Hierva.png",
                           "ms-appx:///Assets/Tipo_P/Tipo_veneno.png"
                       },
                       Descripcion = "Una semilla en su lomo crece con él desde que nace.",
                       Evolucion = "Ivysaur",
                       Categoria = "Semilla",
                       Altura = 0.7,
                       Peso = 6.9
                   },
                  
                new PokemonAdapter{
                    Nombre = "Dunsparce",
                    Tipo = "Normal",
                    Imagen = "ms-appx:///Assets/Pokedex/dunsparce.png",
                    IconosTipo = new List<string>
                    {
                        "ms-appx:///Assets/Tipo_P/Tipo_normal.png"
                    },
                    Descripcion = "A pesar de tener alas, raramente vuela. Se esconde bajo tierra.",
                    Evolucion = "No tiene",
                    Categoria = "Serpiente Tierra", // Añadida categoría
                    Altura = 1.5,
                    Peso = 14.0
                },

                
              

                new PokemonAdapter
                {
                    Nombre = "Gengar",
                    Tipo = "Fantasma/Veneno",
                    Imagen = "ms-appx:///Assets/Pokedex/gengar.png",
                    IconosTipo = new List<string>
                    {
                        "ms-appx:///Assets/Tipo_P/Tipo_Fantasma.png",
                        "ms-appx:///Assets/Tipo_P/Tipo_veneno.png"
                    },
                    Descripcion = "Se esconde en las sombras para acechar. Su risa puede helarte la sangre.",
                    Evolucion = "No tiene",
                    Categoria = "Sombra", // Añadida categoría
                    Altura = 1.5,
                    Peso = 40.5
                },

             



                new PokemonAdapter
                {
                    Nombre = "Swablu",
                    Tipo = "Normal/Volador",
                    Imagen = "ms-appx:///Assets/Pokedex/swablu.png",
                    IconosTipo = new List<string>
                    {
                        "ms-appx:///Assets/Tipo_P/Tipo_normal.png",
                        "ms-appx:///Assets/Tipo_P/Tipo_aire.png"
                    },
                    Descripcion = "Le encanta posarse en las cabezas como si fuera un gorro de algodón.",
                    Evolucion = "Altaria",
                    Categoria = "Ave Algodón", // Añadida categoría
                    Altura = 0.4,
                    Peso = 1.2
                },

                new PokemonAdapter
                {
                    Nombre = "Victini",
                    Tipo = "Psiquico/Fuego",
                    Imagen = "ms-appx:///Assets/Pokedex/victini.png",
                    IconosTipo = new List<string>
                    {
                        "ms-appx:///Assets/Tipo_P/Tipo_Phsiquico.png",
                        "ms-appx:///Assets/Tipo_P/Tipo_Fuego.png"
                    },
                    Descripcion = "Se dice que quien lo posee obtendrá la victoria. Rebosa de energia ilimitada.",
                    Evolucion = "No tiene",
                    Categoria = "Victoria", // Añadida categoría
                    Altura = 0.4,
                    Peso = 4.0
                },
              };




            filtrados = new List<iPokemonAdapter>(todos);
            lvPokedex.ItemsSource = filtrados;

            // Extract and load unique types into the ComboBox  
            var tipos = todos
                .SelectMany(p => p.Tipo.Split('/'))
                .Select(t => t.Trim())
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            tipos.Insert(0, "Todos");
            cbTipos.ItemsSource = tipos;
        }

        private void AplicarFiltros()
        {
            string texto = txtBuscar.Text?.Trim().ToLower();
            string tipoSeleccionado = cbTipos.SelectedItem as string;

            filtrados = todos
                .Where(p =>
                    (string.IsNullOrEmpty(texto) || p.Nombre.ToLower().Contains(texto)) &&
                    (string.IsNullOrEmpty(tipoSeleccionado) || tipoSeleccionado == "Todos" || p.Tipo.Contains(tipoSeleccionado, StringComparison.OrdinalIgnoreCase))
                )
                .ToList();

            lvPokedex.ItemsSource = filtrados;
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void cbTipos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            var boton = sender as Button;
            var pokemon = boton.Tag as iPokemonAdapter;

            Frame.Navigate(typeof(InfoPokemonPage), pokemon);
        }

        private void lvPokedex_ItemClick(object sender, ItemClickEventArgs e)
        {
            var pokemon = e.ClickedItem as iPokemonAdapter;
            if (pokemon != null)
            {
                // Navegamos a la página InfoPokemon pasando el Pokémon como parámetro
                Frame.Navigate(typeof(InfoPokemonPage), pokemon);
            }
        }


        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtBuscar.Text = string.Empty;
            cbTipos.SelectedIndex = 0; // Selecciona "Todos"
            AplicarFiltros(); // Vuelve a aplicar los filtros
        }
    }
}
