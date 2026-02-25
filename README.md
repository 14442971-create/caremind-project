# 💊 CareMind: Sistema Inteligente de Gestión de Medicamentos

CareMind es una solución tecnológica diseñada para mejorar la calidad de vida de los adultos mayores, asegurando el cumplimiento de sus tratamientos médicos mediante un sistema de recordatorios adaptativo y un monitoreo preventivo para cuidadores.

---

## 🎯 1. Definición del Proyecto
El olvido en la toma de medicamentos y los errores de dosificación son riesgos críticos para la salud en la tercera edad. **CareMind** actúa como un asistente digital que:
* Registra esquemas médicos complejos.
* Genera alertas visuales y sonoras simplificadas.
* Ofrece trazabilidad del cumplimiento para familiares y médicos.

## 🛠️ 2. Stack Tecnológico (MVP)
Para garantizar la robustez y escalabilidad solicitada en el **Ticket #REF-042**, utilizamos:
* **Frontend:** React.js (Arquitectura basada en componentes y PWA).
* **Backend:** API RESTful en C# / .NET (Siguiendo principios SOLID).
* **Base de Datos:** SQLite / MySQL para la persistencia de inventarios.
* **Arquitectura:** Diseño responsivo con enfoque en accesibilidad (W3C).

## ✨ 3. Características Principales (Scope)
1. **Gestión de Inventario:** Notificaciones automáticas de "Stock Bajo" cuando las dosis se están agotando.
2. **Recordatorios Inteligentes:** Identificación de medicamentos por nombre y color de empaque para reducir la carga cognitiva.
3. **Modo Cuidador:** Sistema de "Escalamiento de Alertas" si el usuario no confirma la toma en el tiempo previsto.
4. **Interfaz de Alta Accesibilidad:** Tipografías grandes, contrastes definidos y botones de gran tamaño para facilitar la interacción táctil.

---

## 🏗️ 4. Ingeniería de Software y Calidad
Este repositorio contiene el refactor del módulo **Nano-Guardian**, aplicando patrones de diseño para asegurar que el software sea:
* **Robusto:** Manejo de errores en las notificaciones.
* **Escalable:** Capacidad de añadir nuevos canales de alerta (WhatsApp, SMS, Email) sin modificar el núcleo del sistema.
* **Mantenible:** Código desacoplado siguiendo **SOLID**.

### Principios Aplicados en este Laboratorio:
* **SRP (Single Responsibility Principle):** Se separó la lógica de formateo, envío de alertas y persistencia en clases independientes.
* **OCP (Open/Closed Principle):** Implementación de la interfaz `INotificador` para permitir extensiones futuras sin alterar el código existente.
