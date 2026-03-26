# 📚 Libros API

API RESTful desarrollada con ASP.NET Core Web API para la gestión de libros.  
Permite realizar operaciones CRUD y está documentada con Swagger. Incluye integración con un cliente web usando fetch().

---

## 🚀 Tecnologías utilizadas

- ASP.NET Core Web API
- Entity Framework Core (InMemory)
- Swagger / OpenAPI
- JavaScript (fetch API)
- HTML5

---

## ⚙️ Cómo ejecutar el proyecto

1. Clonar el repositorio:

```bash
git clone https://github.com/tu-usuario/libros-api.git
```
2. Abrir el proyecto en Visual Studio
3. Ejecutar el proyecto:
  - Presionar F5 o botón Run
4. La API se ejecutará en:
http://localhost:5195

## 📘 Swagger (Documentación)

Swagger está disponible en la raíz del proyecto:

http://localhost:5195/

Desde allí puedes:

-  Ver todos los endpoints
-   Probar cada operación (GET, POST, PUT, DELETE)
-  Ver códigos de respuesta HTTP

Endpoints disponibles
  📌 GET - Obtener todos los libros
  GET /api/libros
  📌 GET - Obtener libro por ID
  GET /api/libros/{id}
  📌 POST - Crear nuevo libro
  POST /api/libros
  📌 PUT - Actualizar libro
  PUT /api/libros/{id}
  📌 DELETE - Eliminar libro
  DELETE /api/libros/{id}

## 🧠 Características implementadas
  ✔ API RESTful con 4+ endpoints
  ✔ Uso de DTOs (no se expone el modelo directamente)
  ✔ Base de datos en memoria (InMemory)
  ✔ Datos semilla cargados al iniciar
  ✔ Serialización JSON en camelCase
  ✔ Manejo global de errores (middleware)
  ✔ Documentación con Swagger
  ✔ Comentarios XML en endpoints
  ✔ Cliente web con fetch() (async/await)
  ✔ Manejo de errores en frontend

## 🌐 Cliente Web

El proyecto incluye una interfaz HTML que consume la API usando fetch():

Ubicación:

wwwroot/index.html

Funcionalidades:

-  Listar libros
-  Crear nuevos libros
-  Eliminar libros
-  Manejo de errores en interfaz

## ⚠️ Notas
 - La base de datos es temporal (InMemory), se reinicia al ejecutar la aplicación.
 - No se requiere configuración adicional de base de datos.
