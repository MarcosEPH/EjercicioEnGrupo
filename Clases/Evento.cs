using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioEnGrupo.Clases
{
    public class Evento
    {
        public string Tipo; 
        public DateTime Fecha;
        public int CapacidadNecesaria;

        private string ContactoOrganizador;
        private string NotasPrivadas;

        public Evento(string tipo, DateTime fecha, int capacidad, string contacto, string notas)
        {
            Tipo = tipo;
            Fecha = fecha;
            CapacidadNecesaria = capacidad;
            ContactoOrganizador = contacto;
            NotasPrivadas = notas;
        }

        public string VerContacto()
        {
            return ContactoOrganizador;
        }

        public void CambiarNotas(string nuevasNotas)
        {
            NotasPrivadas = nuevasNotas;
        }
    }
}