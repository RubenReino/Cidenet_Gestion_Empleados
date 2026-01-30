# Sistema de Gestión de Empleados – Cidenet S.A.S.

## Descripción
Aplicación de escritorio desarrollada en **C# WinForms (.NET Framework 4.8)** para la gestión de empleados.  
Incluye registro, consulta, edición y eliminación de empleados, validaciones de negocio y generación automática de correo corporativo.  
Arquitectura en capas: **UI, Dominio, Negocio y Datos**.

---

## Requisitos
- Visual Studio Community 2022 o superior
- .NET Framework 4.8
- SQL Server 2019 o superior
- SQL Server Management Studio (SSMS)

---

## Instalación

### 1. Clonar el repositorio
```bash
git clone https://github.com/tuusuario/GestionEmpleadosCidenet.git
Abrir la solución GestionEmpleadosCidenet.sln en Visual Studio.

2. Base de datos
En la carpeta /ScriptsBD se incluyen dos scripts:

01_CrearBaseDatos.sql → crea la base de datos y tablas

02_DatosIniciales.sql → inserta datos iniciales

Ejecutarlos en orden desde SQL Server Management Studio sobre la instancia local.
3. Ejecutar

Establecer el proyecto Cidenet.GestionEmpleados.UI como proyecto de inicio

Ejecutar con F5

La aplicación está configurada para usar SQL Server local.