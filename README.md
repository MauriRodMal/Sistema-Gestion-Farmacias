# Sistema de Gestión de Farmacias

Aplicación web desarrollada en C# con ASP.NET MVC, Entity Framework y SQL Server como proyecto académico.

El sistema permite gestionar artículos, categorías, clientes y ventas, incorporando validaciones de datos y seguimiento de los estados de las ventas para facilitar la administración de la información.

## Funcionalidades

### Gestión de categorías y artículos

- Registro y gestión de categorías.
- Registro y gestión de artículos.
- Consulta de la información de los artículos.
- Validación de los datos ingresados.

### Gestión de clientes

- Registro, consulta, modificación y eliminación de clientes.
- Validación de los datos de los clientes.
- Control para evitar la eliminación de clientes que tienen ventas asociadas.

### Gestión de ventas

- Registro de ventas asociadas a clientes y empleados.
- Incorporación de artículos y cantidades a cada venta.
- Validación de los datos al registrar una venta.
- Control de las líneas de venta y de las cantidades ingresadas.
- Cálculo y registro del monto total de la venta.

### Seguimiento de ventas

- Registro del estado inicial de cada venta.
- Consulta del historial de estados.
- Avance controlado entre los estados de una venta.
- Validaciones para evitar saltos de estados o retrocesos no permitidos.

### Acceso al sistema

- Inicio de sesión para empleados.
- Control de acceso a las funcionalidades de gestión.
- Validación de las credenciales ingresadas.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Plataforma web:** ASP.NET MVC
- **Acceso a datos:** Entity Framework
- **Base de datos:** SQL Server
- **Interfaz web:** HTML, CSS, JavaScript y Razor
- **Entorno de desarrollo:** Visual Studio
- **Arquitectura:** Arquitectura en capas

## Estructura del proyecto

La solución se organiza en distintos proyectos para separar las responsabilidades principales:

- `EC/`: entidades y clases que representan los datos del sistema.
- `Logica/`: lógica de negocio y validaciones.
- `MEF/`: proyecto que contiene las entidades y el modelo de Entity Framework.
- `Persistencia/`: acceso a datos y comunicación con la base de datos.
- `SitioASP/`: proyecto web ASP.NET incluido en la solución.
- `SitioMVC/`: aplicación web MVC, controladores y vistas.
- `Documentacion/`: diagramas y documentación del proyecto.
- `DBProyectoFinal2024 script.sql`: script de creación y configuración de la base de datos.
- `ProyectoFinal ANP 2024.sln`: solución de Visual Studio.

## Ejecución del proyecto

1. Descargar o clonar el repositorio.
2. Abrir `ProyectoFinal ANP 2024.sln` con Visual Studio.
3. Ejecutar el script `DBProyectoFinal2024 script.sql` en SQL Server para crear y configurar la base de datos.
4. Verificar y ajustar las cadenas de conexión de los archivos de configuración según el entorno local.
5. Restaurar los paquetes NuGet necesarios.
6. Configurar `SitioMVC` como proyecto de inicio, si corresponde a la aplicación que se desea ejecutar.
7. Ejecutar el proyecto desde Visual Studio.

## Estado del proyecto

Proyecto académico de gestión de farmacias, desarrollado con una arquitectura en capas y funcionalidades de administración de artículos, clientes y ventas.

## Diagramas

### Arquitectura en capas

![Diagrama de arquitectura en capas](Documentacion/Arquitectura-Capas.jpg)

### Diagrama entidad-relación (DER)

![Diagrama entidad-relación](Documentacion/DER-RNE.jpg)

### Modelo conceptual

![Diagrama del modelo conceptual](Documentacion/MC.PNG)

### Tablas de la base de datos

![Tablas de la base de datos](Documentacion/TablasBD.PNG)

## Autor

**Mauricio Rodriguez**

GitHub: [@MauriRodMal](https://github.com/MauriRodMal)

Repositorio: [Sistema-Gestion-Farmacias](https://github.com/MauriRodMal/Sistema-Gestion-Farmacias)
