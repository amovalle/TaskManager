ASPIRANTE: ANA MILENA OVALLE RIVERA
CC: 1037606940

CRUD para gestión de usuarios y tareas desarrollado en .NET 9, Angular 19 y SQL Server.

Configuración y ejecución
------------------------------------

- Ejecutar el script TaskManagerScript en la raíz del paquete para la creación del modelo de datos. IMPORTANTE: Este script es de creación inicial en limpio. Ejecutarlo más de una vez implica la eliminación de la información registrada. Para mantenimiento, tener en cuenta la generación de un script con las debidas consultas de existecia de tablas y constraints.
- Backend: Restaurar paquetes y configurar como corresponda de forma local las variables de entorno ubicadas en appsettings.Development.json. 
- Para Scaffold-DbContext": -NoPluralize -UseDatabaseNames 
- Frontend: Instalar dependencias con npm install (npx npm install en caso de usar nvm) y configurar environment.development.ts del proyecto.

Decisiones técnicas
------------------------------------

- Se utilizó arquitectura por capas (Controller, Service, Repository).
- Se implementaron DTOs para separar modelos de base de datos y respuestas al frontend.
- Se utilizó Entity Framework con enfoque Database First.
- Se implementó validación de reglas de negocio en el servicio (ej: transición de estados).
- Se manejaron errores mediante excepciones en backend y captura en frontend.
- Se utilizó SweetAlert2 para mejorar la experiencia de usuario.

Funcionalidades implementadas
------------------------------------

- CRUD de usuarios
- CRUD de tareas
- Relación entre tareas y usuarios
- Manejo de estados de tareas
- Validación de cambio de estado (Pending → Done no permitido)
- Almacenamiento de información adicional en formato JSON
- Validación de JSON en backend

Funcionalidades pendientes
------------------------------------

- Mejora en validaciones del frontend
- Manejo centralizado de errores en backend
- Mejoras visuales en UI
- Edición parcial de JSON desde la interfaz
- Filtros avanzados desde frontend (ej: por prioridad)
- Se planteó la implementación de consultas a BD con funcions JSON, comstrando areglos de data adicional mapeados en DTOs, pero no se alcanzó a realizar por temas de tiempo. Un par de ejemplos de consulta pueden encontrarse en EjemplosJsonSQL