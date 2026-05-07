using System;
using System.Collections.Generic;

namespace eLeagueManager
{
    
    public interface IEntrevistable
    {
        void RealizarDeclaraciones();
    }

   
    public class Jugador
    {
        public string Nombre { get; set; }
        public string Alias { get; set; }
        public int Nivel { get; set; }

        public Jugador(string nombre, string alias, int nivel)
        {
            Nombre = nombre;
            Alias = alias;
            Nivel = nivel;
        }
    }

   
    public class Profesional : Jugador, IEntrevistable
    {
        public double Sueldo { get; set; }
        public string Patrocinador { get; set; }

        public Profesional(string nombre, string alias, int nivel, double sueldo, string patrocinador)
            : base(nombre, alias, nivel)
        {
            Sueldo = sueldo;
            Patrocinador = patrocinador;
        }

        public void RealizarDeclaraciones()
        {
            Console.WriteLine($"{Alias} dice: '¡Daremos el 100%!'");
        }
    }

    public class Amateur : Jugador
    {
        public string CentroEstudios { get; set; }
        public Amateur(string nombre, string alias, int nivel, string centro)
            : base(nombre, alias, nivel)
        {
            CentroEstudios = centro;
        }
    }

   
    public class PerfilEstadisticas
    {
        public int PartidasGanadas { get; set; }
        public int PartidasPerdidas { get; set; }
    }

   
    public class Equipo
    {
        public string Nombre { get; set; }
        public DateTime FechaFundacion { get; set; }
        public PerfilEstadisticas Estadisticas { get; private set; } 
        public List<Jugador> Jugadores { get; set; } 

        public Equipo(string nombre, DateTime fecha)
        {
            Nombre = nombre;
            FechaFundacion = fecha;
            Estadisticas = new PerfilEstadisticas(); 
            Jugadores = new List<Jugador>(); 
        }

        public void FicharJugador(Jugador j)
        {
            Jugadores.Add(j);
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            Equipo miEquipo = new Equipo("Slayers", DateTime.Now);

            Profesional p = new Profesional("Mario", "Maestro", 50, 2000, "Asus");
            miEquipo.FicharJugador(p);

            Console.WriteLine("Proyecto eLeague Manager ejecutado con éxito.");
            Console.WriteLine($"Equipo: {miEquipo.Nombre} tiene {miEquipo.Jugadores.Count} jugadores.");
            Console.ReadKey();
        }
    }
}