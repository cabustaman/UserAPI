# UserManagementAPI

API REST desarrollada en ASP.NET Core para gestionar usuarios mediante operaciones CRUD, 
validación automática de modelos y middleware de registro de solicitudes.

## Endpoints principales ('/api/users')

- 'GET /api/users' — Obtiene la lista de usuarios.
- 'GET /api/users/{id}' — Consulta un usuario por su identificador ('200 OK' o '404 Not Found').
- 'POST /api/users' — Crea un nuevo usuario ('201 Created' o '400 Bad Request' si los datos no son válidos).
- 'PUT /api/users/{id}' — Actualiza los datos de un usuario existente ('200 OK', '404 Not Found' o '400 Bad Request').
- 'DELETE /api/users/{id}' — Elimina un usuario por su ID ('204 No Content' o '404 Not Found').

## Validaciones y arquitectura

- El modelo 'User' utiliza data annotations ('[Required]', '[StringLength]', '[EmailAddress]') junto con '[ApiController]' para rechazar entradas inválidas antes de ejecutar la lógica.
- 'UsersController' recibe 'IUserService' mediante inyección de dependencias ('AddSingleton<IUserService, InMemoryUserService>()' en 'Program.cs').
- El pipeline en 'Program.cs' configura Swagger/OpenAPI en desarrollo, redirección HTTPS, autorización, un middleware de logging para registrar solicitudes y respuestas, y el mapeo de controladores ('MapControllers()').

## Uso de Copilot y depuración

Durante el desarrollo y la depuración se utilizó asistencia de IA (Copilot) para acelerar el planteamiento de código, revisar el registro de servicios en 'Program.cs' y verificar el comportamiento de los endpoints mediante pruebas en Swagger y validación de códigos de estado HTTP.