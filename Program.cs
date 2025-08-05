using EjercicioEnGrupo.Clases;

class Program
{
    static void Main(string[] args)
    {
        SistemaReservas sistema = new SistemaReservas();

        SalaComun sala1 = new SalaComun("Sala A", 30, "Edificio 1", true);
        Auditorio auditorio1 = new Auditorio("Auditorio 1", 100, "Edificio Principal", true);
        Laboratorio lab1 = new Laboratorio("Laboratorio 1", 25, "Edificio 2", 30);

        Evento evento1 = new Evento("Clase", DateTime.Now, 20, "profesor@uni.edu", "Notas clase");
        Evento evento2 = new Evento("Conferencia", DateTime.Now, 90, "evento@uni.edu", "Notas confidenciales");
        Evento evento3 = new Evento("Practica", DateTime.Now, 25, "practica@uni.edu", "Ejercicio final");

        sistema.AgregarReserva(sala1, evento1);
        sistema.AgregarReserva(auditorio1, evento2);
        sistema.AgregarReserva(lab1, evento3);

        
        sistema.VerTodasLasReservas();
    }
}