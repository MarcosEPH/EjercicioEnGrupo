using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioEnGrupo.Clases
{
    public class Reserva
    {
        public Sala SalaUsada;
        public Evento EventoUsado;
        public string Estado; 

        public Reserva(Sala sala, Evento evento)
        {
            SalaUsada = sala;
            EventoUsado = evento;
            Estado = "Pendiente";

            if (SalaUsada.Reservar(evento))
            {
                Estado = "Confirmada";
            }
            else
            {
                Estado = "Rechazada";
            }
        }

        public string Mostrar()
        {
            return "Sala: " + SalaUsada.Nombre + " | Evento: " + EventoUsado.Tipo + " | Estado: " + Estado;
        }
    }
}