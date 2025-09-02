using System;
using System.Collections.Generic;

namespace TorneoFutbolInteractivo
{
    public class Jugador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Jugador(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Jugador otro = (Jugador)obj;
            return Id == otro.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override string ToString()
        {
            return $"[{Id}] {Nombre}";
        }
    }

    public class Equipo
    {
        public string Nombre { get; set; }
        public HashSet<Jugador> Jugadores { get; set; }

        public Equipo(string nombre)
        {
            Nombre = nombre;
            Jugadores = new HashSet<Jugador>();
        }

        public void AgregarJugador(Jugador jugador)
        {
            if (Jugadores.Add(jugador))
                Console.WriteLine($"✅ Jugador {jugador.Nombre} agregado al equipo {Nombre}");
            else
                Console.WriteLine($"⚠ El jugador {jugador.Nombre} ya está registrado en el equipo {Nombre}");
        }

        public void MostrarJugadores()
        {
            Console.WriteLine($"\n📋 Equipo: {Nombre}");
            if (Jugadores.Count == 0)
                Console.WriteLine("   (Sin jugadores registrados)");
            else
                foreach (var jugador in Jugadores)
                    Console.WriteLine($" - {jugador}");
        }
    }

    class Program
    {
        static Dictionary<string, Equipo> equipos = new Dictionary<string, Equipo>();

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("\n==== Menú Torneo de Fútbol ====");
                Console.WriteLine("1. Agregar equipo");
                Console.WriteLine("2. Registrar jugador en equipo");
                Console.WriteLine("3. Consultar equipos y jugadores");
                Console.WriteLine("4. Operaciones de conjuntos (comparar equipos)");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("⚠ Ingrese un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1: AgregarEquipo(); break;
                    case 2: RegistrarJugador(); break;
                    case 3: ConsultarEquipos(); break;
                    case 4: CompararEquipos(); break;
                    case 5: Console.WriteLine("👋 Saliendo del programa..."); break;
                    default: Console.WriteLine("⚠ Opción no válida."); break;
                }

            } while (opcion != 5);
        }

        static void AgregarEquipo()
        {
            Console.Write("Ingrese el nombre del equipo: ");
            string nombre = Console.ReadLine();

            if (equipos.ContainsKey(nombre))
                Console.WriteLine("⚠ Ya existe un equipo con ese nombre.");
            else
            {
                equipos[nombre] = new Equipo(nombre);
                Console.WriteLine($"✅ Equipo {nombre} agregado correctamente.");
            }
        }

        static void RegistrarJugador()
        {
            Console.Write("Ingrese el nombre del equipo: ");
            string nombreEquipo = Console.ReadLine();

            if (!equipos.ContainsKey(nombreEquipo))
            {
                Console.WriteLine("⚠ Ese equipo no existe. Cree el equipo primero.");
                return;
            }

            Console.Write("Ingrese ID del jugador: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("⚠ El ID debe ser un número.");
                return;
            }

            Console.Write("Ingrese nombre del jugador: ");
            string nombreJugador = Console.ReadLine();

            Jugador jugador = new Jugador(id, nombreJugador);
            equipos[nombreEquipo].AgregarJugador(jugador);
        }

        static void ConsultarEquipos()
        {
            if (equipos.Count == 0)
            {
                Console.WriteLine("⚠ No hay equipos registrados.");
                return;
            }

            foreach (var equipo in equipos.Values)
                equipo.MostrarJugadores();
        }

        static void CompararEquipos()
        {
            Console.Write("Ingrese el nombre del primer equipo: ");
            string eq1 = Console.ReadLine();
            Console.Write("Ingrese el nombre del segundo equipo: ");
            string eq2 = Console.ReadLine();

            if (!equipos.ContainsKey(eq1) || !equipos.ContainsKey(eq2))
            {
                Console.WriteLine("⚠ Uno o ambos equipos no existen.");
                return;
            }

            var jugadoresEq1 = equipos[eq1].Jugadores;
            var jugadoresEq2 = equipos[eq2].Jugadores;

            // Intersección
            var comunes = new HashSet<Jugador>(jugadoresEq1);
            comunes.IntersectWith(jugadoresEq2);
            Console.WriteLine("\n👥 Jugadores en ambos equipos:");
            foreach (var j in comunes) Console.WriteLine($" - {j}");

            // Diferencia
            var soloEq1 = new HashSet<Jugador>(jugadoresEq1);
            soloEq1.ExceptWith(jugadoresEq2);
            Console.WriteLine($"\n⚽ Jugadores solo en {eq1}:");
            foreach (var j in soloEq1) Console.WriteLine($" - {j}");
        }
    }
}