# TriviaApp – Prueba Técnica .NET

Aplicación web FullStack de trivia desarrollada en **C# .NET**, bajo un modelo **cliente-servidor**, cumpliendo los requerimientos de registro, autenticación, juego de preguntas y ranking de usuarios.

---

## Arquitectura

La solución está compuesta por dos proyectos:

### 1 - TriviaApi (Backend)
- ASP.NET Core Web API
- Clean Architecture (Controllers, Services, Repositories)
- Acceso a datos **exclusivamente mediante Stored Procedures**
- Conexión a **SQL Server en Azure**

### 2 - TriviaApp.Web (Frontend)
- Razor Pages
- Bootstrap 5
- Comunicación con la API mediante `HttpClient`
- Manejo de sesión para usuarios autenticados

---

## Base de Datos

**Motor:** SQL Server  
**Ubicación:** **Azure SQL Database**

La aplicación se conecta a una base de datos creada en un **servidor de SQL Server en Azure**, configurado específicamente para esta prueba técnica.

Nota: La cadena de conexión ha quedado agregada en el archivo `appsettings.json` del proyecto `TriviaApi`. Solamente para efectos de presentar la prueba técnica en un entorno de desarrollo, ya que en un entorno de producción se debe utilizar una cadena de conexión segura.

### Características:
- Base de datos en la nube (Azure)
- Conexión segura mediante cadena de conexión
- Acceso a datos realizado **exclusivamente a través de Stored Procedures**
- Persistencia de usuarios, preguntas, respuestas y resultados

### Tablas principales:
- Usuario
- Categoria
- Pregunta
- Respuesta
- ResultadoPartida

### Stored Procedures destacados:
- SP_GetCategorias
- SP_GetHistorialByUsuario
- SP_GetPreguntasByCategoria
- SP_GetRanking
- SP_GetRespuestasByPregunta
- SP_LoginByUsername
- SP_ObtenerRankingGlobal
- SP_SaveResultadoPartida
- SP_SaveUsuario
---

## Funcionalidades

### Autenticación
- Registro de usuarios
- Validación de campos obligatorios
- Inicio de sesión con manejo de sesión activa

### Trivia
- Visualización de 2 categorías aleatorias por sesión
- Cada categoría contiene al menos 10 preguntas
- Cada partida muestra 3 preguntas aleatorias
- Cada pregunta tiene 3 respuestas (1 correcta y 2 incorrectas)

### Puntaje
- 1 punto por respuesta correcta
- Puntaje máximo: 3
- Resultados guardados en base de datos

### Ranking
- Tabla de posiciones
- Ordenada por mayor puntaje
- Accesible desde el menú principal

---

## Flujo de la aplicación

1. Usuario se registra o inicia sesión
2. Selecciona una categoría
3. Responde las preguntas de la trivia
4. Se calcula el puntaje
5. Se guarda el resultado en Azure SQL
6. Puede consultar el ranking de jugadores

---

## Tecnologías utilizadas

- C# .NET 8
- ASP.NET Core Web API
- Razor Pages
- Bootstrap 5
- Azure SQL Database
- SQL Server
- Dapper / ADO.NET
- Stored Procedures

---

## Ejecución del proyecto

1. Ejecutar el proyecto **TriviaApi**
2. Ejecutar el proyecto **TriviaApp.Web**
3. Acceder al frontend desde el navegador
4. La API se consume desde `http://localhost:5100/api`
5. La base de datos se encuentra alojada en **Azure SQL**

---

## Notas

- El proyecto cumple con principios de separación de responsabilidades
- La lógica de negocio se centraliza en el backend
- La persistencia de datos se maneja mediante Stored Procedures
- La aplicación demuestra integración con servicios en la nube (Azure)

---

## 👨‍💻 Autor

Marcelo Aramis Serpas Zelaya - Prueba técnica desarrollada como parte del proceso de selección para  
**BAC CREDOMATIC – El Salvador**

