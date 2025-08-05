using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioEnGrupo.Clases
{
    public abstract class Sala
    {
        public string Nombre;
        public int Capacidad;
        public string Ubicacion;

        public Sala(string nombre, int capacidad, string ubicacion)
        {
            Nombre = nombre;
            Capacidad = capacidad;
            Ubicacion = ubicacion;
        }

        public abstract bool Reservar(Evento evento);
    }

    public class SalaComun : Sala
    {
        public bool TieneProyector;

        public SalaComun(string nombre, int capacidad, string ubicacion, bool tieneProyector)
            : base(nombre, capacidad, ubicacion)
        {
            TieneProyector = tieneProyector;
        }

        public override bool Reservar(Evento evento)
        {
            return evento.Tipo == "Clase" || evento.Tipo == "Conferencia";
        }
    }

    public class Auditorio : Sala
    {
        public bool TieneSonido;

        public Auditorio(string nombre, int capacidad, string ubicacion, bool tieneSonido)
            : base(nombre, capacidad, ubicacion)
        {
            TieneSonido = tieneSonido;
        }

        public override bool Reservar(Evento evento)
        {
            return evento.CapacidadNecesaria <= Capacidad;
        }
    }

    public class Laboratorio : Sala
    {
        public int Computadoras;

        public Laboratorio(string nombre, int capacidad, string ubicacion, int computadoras)
            : base(nombre, capacidad, ubicacion)
        {
            Computadoras = computadoras;
        }

        public override bool Reservar(Evento evento)
        {
            return evento.Tipo == "Practica" && Computadoras >= evento.CapacidadNecesaria;
        }
    }
}