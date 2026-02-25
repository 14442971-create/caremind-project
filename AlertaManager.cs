using System;
using System.IO;

namespace NanoGuardian.Legacy
{
    // ¡VIOLACIÓN SRP y OCP!
    public class AlertaManager
    {
        public void ProcesarCaida(string paciente, double fuerzaImpactoG)
        {
            // 1. Lógica de negocio (Formateo)
            string mensaje = $"[ALERTA CRÍTICA] El paciente {paciente} ha sufrido una caída de {fuerzaImpactoG}G a las {DateTime.Now}.";
            
            // 2. Lógica de Infraestructura (Enviar por "Red")
            Console.WriteLine("Conectando al servidor WiFi...");
            Console.WriteLine($"Enviando Push Notification a la App: {mensaje}");
            
            // 3. Lógica de Persistencia (Guardar en Log)
            Console.WriteLine("Abriendo archivo local...");
            File.AppendAllText("registro_caidas.txt", mensaje + Environment.NewLine);
        }
    }
}
