using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioEnGrupo.Clases
{
    public class SistemaReservas
    {
        private List<Reserva> listaReservas = new List<Reserva>();

        public void AgregarReserva(Sala sala, Evento evento)
        {
            Reserva nueva = new Reserva(sala, evento);
            listaReservas.Add(nueva);
            Console.WriteLine(nueva.Mostrar());
        }

        public void VerTodasLasReservas()
        {
            Console.WriteLine("\n TODAS LAS RESERVAS ");
            foreach (Reserva r in listaReservas)
            {
                Console.WriteLine(r.Mostrar());
            }
        }
    }
}