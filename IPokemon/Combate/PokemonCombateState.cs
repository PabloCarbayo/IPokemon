namespace IPokemon.Combate
{
    public class PokemonCombateState
    {
        public iPokemon Pokemon { get; set; }
        public double Vida { get; set; } // 0-100
        public double Energia { get; set; } // 0-100
        public bool EscudoActivo { get; set; }
        public bool EscudoDisponible { get; set; } = true;
        public int PocionesVida { get; set; }
        public int PocionesEnergia { get; set; }
    }
}