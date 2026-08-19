# Tutorias Universitarias

Aplicacion ASP.NET Core MVC y API para gestionar tutorias universitarias. Usa .NET 10, EF Core,
SQLite e Identity con arquitectura Domain, Application, Infrastructure y Web.

## Configuracion local

1. Instale .NET SDK 10 y ejecute `dotnet restore TutoriasUniversitarias.sln`.
2. Ajuste la cadena `ConnectionStrings:DefaultConnection` y `Institution:TimeZoneId` mediante
   variables de entorno o `appsettings.Development.local.json` (este archivo no se versiona).
3. Aplique explicitamente las migraciones cuando existan con
   `dotnet ef database update --project src/Tutorias.Infrastructure --startup-project src/Tutorias.Web`.
4. Ejecute `dotnet run --project src/Tutorias.Web` y abra la ruta indicada. Swagger se expone solo
   en desarrollo en `/swagger`.

Si Swagger no puede cargar la definicion, revise los registros de la aplicacion con el `traceId`
mostrado en la respuesta. Los modelos de solicitud de la API usan nombres de esquema unicos para
evitar conflictos durante la generacion de OpenAPI.

## Sesion

El menu muestra **Cerrar sesion** para cualquier usuario autenticado. Use este boton antes de probar
el acceso con otro rol; al cerrar la sesion, el panel administrativo vuelve a requerir credenciales.

La barra de navegacion tambien muestra el nombre de la cuenta autenticada y su rol, integrado al
diseno de la interfaz.

Al iniciar sesion, el tutor accede a un panel con enlaces a **Mi agenda** y **Disponibilidad**.

Los formularios muestran alertas de error comprensibles cuando una validacion o regla de negocio no
permite guardar la informacion.

Al solicitar una cita, el selector de fecha muestra solo dias futuros en los que el tutor tiene
disponibilidad activa. Despues de elegir una fecha, se muestran sus horarios disponibles de 30 minutos.

## Registro de usuarios

Al registrar un estudiante o tutor, el administrador debe capturar la contrasena dos veces. La cuenta
solo se crea si los campos **Contrasena** y **Confirmar contrasena** coinciden; de lo contrario, el
formulario muestra un error y conserva los datos restantes para corregirla.

## SQLite y fechas

SQLite no permite que Entity Framework Core ordene directamente valores `DateTimeOffset`. El historial
del estudiante y la agenda del tutor aplican filtros en la base de datos y ordenan las citas en la
aplicacion antes de paginarlas.

## Reglas de citas

Las citas se solicitan en intervalos de 30 minutos, para fechas del periodo academico activo y con al
menos 24 horas de anticipacion. El sistema publica solo horarios disponibles, pero valida nuevamente
todas las reglas y los permisos del tutor o estudiante al guardar.

Antes de solicitar una cita, el administrador debe registrar y activar un periodo academico que
incluya la fecha elegida. Sin un periodo activo, ninguna solicitud de cita puede guardarse.

## Verificacion

Ejecute `dotnet build TutoriasUniversitarias.sln` y
`dotnet test TutoriasUniversitarias.sln --no-build`.
