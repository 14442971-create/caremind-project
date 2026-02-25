using System;
using System.Collections.Generic;

namespace NanoGuardian.Clean
{
    // 1. Entidad pura
    public class Alerta
    {
        public string Paciente { get; set; }
        public double FuerzaImpacto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }

    // 2. Abstracción (Cumple OCP - Abierto a extensión, cerrado a modificación)
    public interface INotificador
    {
        void Enviar(Alerta alerta);
    }

    // 3. Implementación 1 (Push) - Cumple SRP
    public class NotificadorPushApp : INotificador
    {
        public void Enviar(Alerta alerta)
        {
            Console.WriteLine($"[App] Push enviado: Paciente {alerta.Paciente} cayó con {alerta.FuerzaImpacto}G.");
        }
    }

    // 4. Implementación 2 (Log Local) - Cumple SRP
    public class NotificadorLogLocal : INotificador
    {
        public void Enviar(Alerta alerta)
        {
            Console.WriteLine($"[Disco] Guardando en registro_caidas.txt: Paciente {alerta.Paciente}");
            // En la vida real: File.AppendAllText...
        }
    }

    // 5. El Manager Limpio (Inyección de Dependencias)
    public class ProcesadorAlertas
    {
        private readonly IEnumerable<INotificador> _notificadores;

        // Recibe cualquier notificador que cumpla el contrato
        public ProcesadorAlertas(IEnumerable<INotificador> notificadores)
        {
            _notificadores = notificadores;
        }

        public void Ejecutar(Alerta alerta)
        {
            foreach (var notificador in _notificadores)
            {
                notificador.Enviar(alerta);
            }
        }
    }
}
