using IPokemon.Combate;
using IPokemon.PokemonControl;
using Microsoft.Toolkit.Uwp.Notifications;
using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace IPokemon
{
    public sealed partial class Combate_DosJugadoresPage : Page
    {
        private PokemonCombateState jugador1;
        private PokemonCombateState jugador2;
        private int turnoActual = 1; // 1 = Jugador1, 2 = Jugador2
        private Random rnd = new Random();

        public Combate_DosJugadoresPage()
        {
            this.InitializeComponent();
            InicializarCombate();
            ActualizarBotones();
        }

        private void InicializarCombate()
        {
            var pokemons = new iPokemon[]
            {
                new DunsparcePCA(),
                new GengarJMC(),
                new SwabluSCP(),
                new VictiniLDM()
            };
            int index1 = rnd.Next(pokemons.Length);
            int index2;
            do
            {
                index2 = rnd.Next(pokemons.Length);
            } while (index2 == index1);

            jugador1 = new PokemonCombateState { Pokemon = pokemons[index1], Vida = 100, Energia = 100, PocionesVida = 1, PocionesEnergia = 5 };
            jugador2 = new PokemonCombateState { Pokemon = pokemons[index2], Vida = 100, Energia = 100, PocionesVida = 1, PocionesEnergia = 5 };

            jugadorControlHost1.Content = jugador1.Pokemon;
            jugadorControlHost2.Content = jugador2.Pokemon;
            ActualizarEstadoVisual(jugador1);
            ActualizarEstadoVisual(jugador2);
        }

        private void ActualizarBotones()
        {
            bool esTurno1 = turnoActual == 1;
            bt_AtaqueDebil.IsEnabled = esTurno1;
            bt_AtaqueFuerte.IsEnabled = esTurno1;
            bt_Escudo.IsEnabled = esTurno1;
            bt_Cura.IsEnabled = esTurno1;
            bt_Revitalizar.IsEnabled = esTurno1;

            bt_AtaqueDebil2.IsEnabled = !esTurno1;
            bt_AtaqueFuerte2.IsEnabled = !esTurno1;
            bt_Escudo2.IsEnabled = !esTurno1;
            bt_Cura2.IsEnabled = !esTurno1;
            bt_Revitalizar2.IsEnabled = !esTurno1;
        }

        private void CambiarTurno()
        {
            turnoActual = turnoActual == 1 ? 2 : 1;
            ActualizarBotones();
        }

        // Métodos para Jugador 1
        private void bt_AtaqueDebil_Click(object sender, RoutedEventArgs e)
        {
            if (jugador1.Energia < 10) return;
            double damage = rnd.Next(1, 11);
            jugador1.Pokemon.animacionAtaqueFlojo();
            Atacar(jugador1, jugador2, damage, 10);
            MostrarNotificacion("Ataque Débil", damage, jugador1, "Jugador 1");
            ActualizarEstadoVisual(jugador1);
            ActualizarEstadoVisual(jugador2);
            CambiarTurno();
        }

        private void bt_AtaqueFuerte_Click(object sender, RoutedEventArgs e)
        {
            if (jugador1.Energia < 25) return;
            if (rnd.NextDouble() < 0.6)
            {
                double damage = rnd.Next(20, 51);
                jugador1.Pokemon.animacionAtaqueFuerte();
                Atacar(jugador1, jugador2, damage, 25);
                MostrarNotificacion("Ataque Fuerte ACERTADO", damage, jugador1, "Jugador 1");
            }
            else
            {
                jugador1.Energia -= 25;
                jugador1.Pokemon.activarAniIdle(true);
                MostrarNotificacion("Ataque Fuerte FALLADO", 0, jugador1, "Jugador 1");
            }
            ActualizarEstadoVisual(jugador1);
            ActualizarEstadoVisual(jugador2);
            CambiarTurno();
        }

        private void bt_Escudo_Click(object sender, RoutedEventArgs e)
        {
            if (!jugador1.EscudoDisponible || jugador1.Energia < 15) return;
            jugador1.EscudoActivo = true;
            jugador1.EscudoDisponible = false;
            jugador1.Energia -= 15;
            jugador1.Pokemon.animacionDefensa();
            MostrarNotificacion("Escudo", 0, jugador1, "Jugador 1");
            ActualizarEstadoVisual(jugador1);
            CambiarTurno();
        }

        private void bt_Cura_Click(object sender, RoutedEventArgs e)
        {
            if (jugador1.PocionesVida > 0 && jugador1.Vida >= 0)
            {
                jugador1.Pokemon.curarVida();
                jugador1.Vida = 100;
                jugador1.PocionesVida--;
                ActualizarEstadoVisual(jugador1);
                MostrarNotificacion("Cura", 0, jugador1, "Jugador 1");
            }
            CambiarTurno();
        }

        private void bt_Revitalizar_Click(object sender, RoutedEventArgs e)
        {
            if (jugador1.PocionesEnergia > 0 && jugador1.Vida >= 0)
            {
                jugador1.Pokemon.curarEnergia();
                jugador1.Energia = 100;
                jugador1.PocionesEnergia--;
                ActualizarEstadoVisual(jugador1);
                MostrarNotificacion("Revitalizar", 0, jugador1, "Jugador 1");
            }
            CambiarTurno();
        }

        // Métodos para Jugador 2 (idénticos pero usando jugador2 y botones *_2)
        private void bt_AtaqueDebil2_Click(object sender, RoutedEventArgs e)
        {
            if (jugador2.Energia < 10) return;
            double damage = rnd.Next(1, 11);
            jugador2.Pokemon.animacionAtaqueFlojo();
            Atacar(jugador2, jugador1, damage, 10);
            MostrarNotificacion("Ataque Débil", damage, jugador2, "Jugador 2");
            ActualizarEstadoVisual(jugador1);
            ActualizarEstadoVisual(jugador2);
            CambiarTurno();
        }

        private void bt_AtaqueFuerte2_Click(object sender, RoutedEventArgs e)
        {
            if (jugador2.Energia < 25) return;
            if (rnd.NextDouble() < 0.6)
            {
                double damage = rnd.Next(20, 51);
                jugador2.Pokemon.animacionAtaqueFuerte();
                Atacar(jugador2, jugador1, damage, 25);
                MostrarNotificacion("Ataque Fuerte ACERTADO", damage, jugador2, "Jugador 2");
            }
            else
            {
                jugador2.Energia -= 25;
                jugador2.Pokemon.activarAniIdle(true);
                MostrarNotificacion("Ataque Fuerte FALLADO", 0, jugador2, "Jugador 2");
            }
            ActualizarEstadoVisual(jugador1);
            ActualizarEstadoVisual(jugador2);
            CambiarTurno();
        }

        private void bt_Escudo2_Click(object sender, RoutedEventArgs e)
        {
            if (!jugador2.EscudoDisponible || jugador2.Energia < 15) return;
            jugador2.EscudoActivo = true;
            jugador2.EscudoDisponible = false;
            jugador2.Energia -= 15;
            jugador2.Pokemon.animacionDefensa();
            MostrarNotificacion("Escudo", 0, jugador2, "Jugador 2");
            ActualizarEstadoVisual(jugador2);
            CambiarTurno();
        }

        private void bt_Cura2_Click(object sender, RoutedEventArgs e)
        {
            if (jugador2.PocionesVida > 0 && jugador2.Vida >= 0)
            {
                jugador2.Pokemon.curarVida();
                jugador2.Vida = 100;
                jugador2.PocionesVida--;
                ActualizarEstadoVisual(jugador2);
                MostrarNotificacion("Cura", 0, jugador2, "Jugador 2");
            }
            CambiarTurno();
        }

        private void bt_Revitalizar2_Click(object sender, RoutedEventArgs e)
        {
            if (jugador2.PocionesEnergia > 0 && jugador2.Vida >= 0)
            {
                jugador2.Pokemon.curarEnergia();
                jugador2.Energia = 100;
                jugador2.PocionesEnergia--;
                ActualizarEstadoVisual(jugador2);
                MostrarNotificacion("Revitalizar", 0, jugador2, "Jugador 2");
            }
            CambiarTurno();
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

        private void ActualizarEstadoVisual(PokemonCombateState estado)
        {
            estado.Pokemon.Vida = estado.Vida;
            estado.Pokemon.Energia = estado.Energia;
            estado.Pokemon.verFilaVida(true);
            estado.Pokemon.verFilaEnergia(true);
            estado.Pokemon.verPocionVida(estado.PocionesVida > 0);
            estado.Pokemon.verPocionEnergia(estado.PocionesEnergia > 0);
            estado.Pokemon.verEscudo(estado.EscudoActivo);

            if (estado.Vida <= 30)
                estado.Pokemon.animacionHerido();
            else
                estado.Pokemon.animacionNoHerido();

            if (estado.Energia <= 20)
                estado.Pokemon.animacionCansado();
            else
                estado.Pokemon.animacionNoCansado();

            if (estado.Vida <= 0)
                estado.Pokemon.animacionDerrota();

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