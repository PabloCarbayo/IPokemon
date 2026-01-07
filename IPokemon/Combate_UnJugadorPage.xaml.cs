using IPokemon.Combate;
using IPokemon.PokemonControl;
using Microsoft.Toolkit.Uwp.Notifications;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks; // Añade este using
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Notifications;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using static System.Net.Mime.MediaTypeNames;



// La plantilla de elemento Página en blanco está documentada en https://go.microsoft.com/fwlink/?LinkId=234238

namespace IPokemon
{
    /// <summary>
    /// Una página vacía que se puede usar de forma independiente o a la que se puede navegar dentro de un objeto Frame.
    /// </summary>
    public sealed partial class Combate_UnJugadorPage : Page
    {
        private PokemonCombateState jugador;
        private PokemonCombateState maquina;
        private Random rnd = new Random();

        public Combate_UnJugadorPage()
        {
            this.InitializeComponent();
            InicializarCombate();
        }

        private void InicializarCombate()
        {
            // Lista de pokémon disponibles
            var pokemons = new iPokemon[]
            {
                new DunsparcePCA(),
                new GengarJMC(),
                new SwabluSCP(),
                new VictiniLDM()
            };
            int jugadorIndex = rnd.Next(pokemons.Length);
            int maquinaIndex;
            do
            {
                maquinaIndex = rnd.Next(pokemons.Length);
            } while (maquinaIndex == jugadorIndex);

            jugador = new PokemonCombateState { Pokemon = pokemons[jugadorIndex], Vida = 100, Energia = 100, PocionesVida = 1, PocionesEnergia =5 };
            maquina = new PokemonCombateState { Pokemon = pokemons[maquinaIndex], Vida = 100, Energia = 100 , PocionesVida = 1, PocionesEnergia = 5 };

            // Mostrar UserControls
            jugadorControlHost.Content = jugador.Pokemon;
            maquinaControlHost.Content = maquina.Pokemon;
            ActualizarEstadoVisual(jugador);
            ActualizarEstadoVisual(maquina);
        }

        private async void bt_AtaqueDebil_Click(object sender, RoutedEventArgs e)
        {
            if (jugador.Energia < 10) return;
            double damage = rnd.Next(1, 11);
            jugador.Pokemon.animacionAtaqueFlojo();
            Atacar(jugador, maquina, damage, energiaCoste: 10);
            MostrarNotificacion("Ataque Débil", damage, jugador, "Jugador");
            
            ActualizarEstadoVisual(jugador);
            ActualizarEstadoVisual(maquina);
            await TurnoMaquinaAsync();
        }

        private async void bt_AtaqueFuerte_Click(object sender, RoutedEventArgs e)
        {
            if (jugador.Energia < 25) return;
            if (rnd.NextDouble() < 0.6)
            {
                double damage = rnd.Next(20, 51);
                jugador.Pokemon.animacionAtaqueFuerte();
                Atacar(jugador, maquina, damage, energiaCoste: 25);
                MostrarNotificacion("Ataque Fuerte ACERTADO", damage, jugador, "Jugador");
            }
            else
            {
                jugador.Energia -= 25;
                jugador.Pokemon.activarAniIdle(true);
                MostrarNotificacion("Ataque Fuerte FALLADO", 0, jugador, "Jugador");
            }
            
            ActualizarEstadoVisual(jugador);
            ActualizarEstadoVisual(maquina);
            await TurnoMaquinaAsync();
        }

        private  void bt_Escudo_Click(object sender, RoutedEventArgs e)
        {
            if (!jugador.EscudoDisponible || jugador.Energia < 15) return;
            jugador.EscudoActivo = true;
            jugador.EscudoDisponible = false;
            jugador.Energia -= 15;
            jugador.Pokemon.animacionDefensa();
            MostrarNotificacion("Escudo", 0, jugador, "Jugador");
            
            ActualizarEstadoVisual(jugador);
            
        }

        private  void bt_Cura_Click(object sender, RoutedEventArgs e)
        {
            // Lógica para curar al jugador
            if (jugador.PocionesVida > 0 && jugador.Vida>=0) { 
            jugador.Pokemon.curarVida();
            jugador.Vida = 100; // Restablecer vida al máximo
                jugador.PocionesVida--;
                ActualizarEstadoVisual(jugador);
                MostrarNotificacion("Cura", 0, jugador, "Jugador");
            }
            


        }

        private void bt_Revitalizar_Click(object sender, RoutedEventArgs e)
        {
            // Lógica para revitalizar al Pokémon si está KO

            if (jugador.PocionesEnergia>0 && jugador.Vida>=0)
            {
                jugador.Pokemon.curarEnergia();
                jugador.Energia = 100; // Restablecer energía al máximo
                jugador.PocionesEnergia--;
                ActualizarEstadoVisual(jugador);
                MostrarNotificacion("Revitalizar", 0, jugador, "Jugador");
            }
            
        }

        private void Atacar(PokemonCombateState atacante, PokemonCombateState defensor, double damage, double energiaCoste)
        {
            atacante.Energia -= energiaCoste;
            if (defensor.EscudoActivo)
            {
                defensor.EscudoActivo = false;
                defensor.EscudoDisponible = true;
                defensor.Pokemon.animacionDefensa();
            }
            else
            {
                defensor.Vida -= damage;
                if (defensor.Vida < 0) defensor.Vida = 0;
                defensor.Pokemon.animacionHerido();
                if (defensor.Vida == 0)
                    defensor.Pokemon.animacionDerrota();
            }
            ActualizarEstadoVisual(atacante);
            ActualizarEstadoVisual(defensor);
        }



        private async Task TurnoMaquinaAsync()
        {
            await Task.Delay(2000); // Espera 2 segundos

            // Lógica de decisión de la máquina
            if (maquina.Vida < 50 && maquina.PocionesVida > 0 && rnd.NextDouble() < 0.5 && maquina.Vida>0)
            {
         
                    maquina.PocionesVida--;
                    maquina.Pokemon.curarVida();
                    maquina.Vida = 100; // Restablecer vida al máximo
                ActualizarEstadoVisual(maquina);
                MostrarNotificacion("Cura", 0, maquina, "Maquina");


            }
            else if (maquina.Energia < 50 && maquina.PocionesEnergia > 0 && rnd.NextDouble() < 0.5 && maquina.Vida>0)
            {
                maquina.PocionesEnergia--;
                maquina.Pokemon.curarEnergia();
                maquina.Energia = 100; // Restablecer energía al máximo
                ActualizarEstadoVisual(maquina);
                MostrarNotificacion("Revitalizar", 0, maquina, "Maquina");
            }
            else
            {
                double accion = rnd.NextDouble();
                if (accion < 0.6 && maquina.Energia >= 10) // Ataque débil más probable
                {
                    double damage = rnd.Next(1, 11);
                    maquina.Pokemon.animacionAtaqueFlojo();
                    Atacar(maquina, jugador, damage, energiaCoste: 10);
                    MostrarNotificacion("Ataque Débil", damage, maquina, "Maquina");

                }
                else if (accion < 0.85 && maquina.Energia >= 25) // Ataque fuerte
                {
                    if (rnd.NextDouble() < 0.6)
                    {
                        double damage = rnd.Next(20, 51);
                        Atacar(maquina, jugador, damage, energiaCoste: 25);
                        maquina.Pokemon.animacionAtaqueFuerte();
                        MostrarNotificacion("Ataque Fuerte ACERTADO", damage, maquina, "Maquina");
                    }
                    else
                    {
                        maquina.Energia -= 25;
                        maquina.Pokemon.activarAniIdle(true);
                        MostrarNotificacion("Ataque fuerte FALLADO", 0, maquina, "Maquina");
                    }
                }
                else if (maquina.EscudoDisponible && maquina.Energia >= 15)
                {
                    maquina.EscudoActivo = true;
                    maquina.EscudoDisponible = false;
                    maquina.Energia -= 15;
                    maquina.Pokemon.animacionDefensa();
                    MostrarNotificacion("Escudo", 0, maquina, "Maquina");
                }
            }
            // Al terminar el turno de la máquina, el escudo del jugador vuelve a estar disponible si no está activo
            if (!jugador.EscudoActivo) jugador.EscudoDisponible = true;
            ActualizarEstadoVisual(jugador);
            ActualizarEstadoVisual(maquina);
        }

        private void ActualizarEstadoVisual(PokemonCombateState estado)
        {
            // Actualiza valores en el UserControl
            estado.Pokemon.Vida = estado.Vida;
            estado.Pokemon.Energia = estado.Energia;

            // Muestra las barras
            estado.Pokemon.verFilaVida(true);
            estado.Pokemon.verFilaEnergia(true);

            // Muestra o esconde pociones según cantidad
            estado.Pokemon.verPocionVida(estado.PocionesVida > 0);
            estado.Pokemon.verPocionEnergia(estado.PocionesEnergia > 0);

            // Escudo
            estado.Pokemon.verEscudo(estado.EscudoActivo);

            // Animaciones de estado
            if (estado.Vida <= 30)
                estado.Pokemon.animacionHerido();
            else
                estado.Pokemon.animacionNoHerido();

            if (estado.Energia <= 20)
                estado.Pokemon.animacionCansado();
            else
                estado.Pokemon.animacionNoCansado();

            if (estado.Vida <= 0)
            {
                estado.Pokemon.animacionDerrota();
                 // Asegurarse de que la vida no sea negativa

            }

            // Idle por defecto si no hay otra animación
            estado.Pokemon.activarAniIdle(true);
        }
        private void MostrarNotificacion(string accion, double daño, PokemonCombateState estado, string quien)
        {
            string mensaje = $"Acción: {accion}\n" +
                             $"Daño: {daño}\n" +
                             $"Pociones Vida: {estado.PocionesVida}, Pociones Energía: {estado.PocionesEnergia}\n" +
                             $"Vida: {estado.Vida}, Energía: {estado.Energia}";

            new ToastContentBuilder()
                .AddText($"{quien} realizó una acción")
                .AddText(mensaje)
                .Show();
        }
    }
}
