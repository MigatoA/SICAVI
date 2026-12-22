<div align="center">

  <img src="sicavi-logo.png" alt="SICAVI Logo" width="220" />

  # SICAVI

  ### Sistema de Inventario, Compras y Ventas Inteligente

  **Aplicación de escritorio para la gestión integral de una ferretería, construida con WinUI 3 y .NET 8.**

  [![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
  [![WinUI 3](https://img.shields.io/badge/WinUI-3-0078D4?logo=windows&logoColor=white)](https://learn.microsoft.com/windows/apps/winui/winui3/)
  [![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
  [![SQLite](https://img.shields.io/badge/SQLite-Local-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
  [![EF Core](https://img.shields.io/badge/EF_Core-8.0-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/ef/core/)
  [![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE.txt)
  [![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)](https://www.microsoft.com/windows)
  [![Status](https://img.shields.io/badge/Estado-En%20desarrollo-F59E0B)](#-estado-del-proyecto)

</div>

---

## 📌 Descripción

**SICAVI** (*Sistema de Inventario, Compras y Ventas Inteligente*) es una solución de escritorio moderna orientada a la **gestión integral de ferreterías y comercios de venta al por menor**. Centraliza en una sola aplicación los procesos clave del negocio: control de inventario, ventas, cotizaciones, facturación y seguimiento operativo.

El proyecto combina una interfaz nativa de Windows con una arquitectura limpia basada en **MVVM**, persistencia local con **SQLite** y capacidades de generación de documentos PDF y códigos QR, ofreciendo una experiencia rápida, confiable y lista para entornos de escritorio.

---

## 🎓 Participación académica

<div align="center">

| Evento | Detalle |
|---|---|
| **Congreso** | VI Congreso Internacional de Convergencia Tecnológica 2026 |
| **Institución** | Fundación Universitaria del Área Andina |
| **Sede** | Valledupar, Cesar, Colombia |
| **Ponencia** | *Sistema de Gestión de una Ferretería con Chatbot e IA* |

<br/>

<img src="Poster%20SICAVI.png" alt="Poster SICAVI - VI Congreso Internacional de Convergencia Tecnológica 2026" width="720" />

<sub>Poster de presentación del proyecto en el VI Congreso Internacional de Convergencia Tecnológica 2026.</sub>

</div>

> SICAVI fue presentado en el **VI Congreso Internacional de Convergencia Tecnológica 2026** de la **Fundación Universitaria del Área Andina (Valledupar)**, como una propuesta de solución tecnológica para la digitalización y optimización de procesos comerciales en ferreterías, integrando gestión operativa, automatización e inteligencia artificial aplicada mediante chatbot.

---

## ✨ Funcionalidades

- **📦 Inventario** — Registro, edición y control de productos con gestión de stock.
- **💰 Ventas** — Registro de ventas con detalle de productos y seguimiento transaccional.
- **🧾 Facturación** — Generación y consulta de facturas asociadas a ventas.
- **📝 Cotizaciones** — Creación y gestión de cotizaciones para clientes.
- **📊 Dashboard** — Vista general con indicadores clave del negocio.
- **📄 Documentos PDF** — Generación de documentos comerciales con QuestPDF.
- **🔳 Códigos QR** — Generación de códigos QR para identificación y trazabilidad.
- **👥 Gestión de personas** — Manejo de clientes, empleados y roles.
- **⚙️ Configuración** — Parámetros del sistema y configuración SMTP.
- **🗄️ Base de datos local** — Persistencia automática con SQLite y migraciones EF Core.

---

## 🛠️ Stack tecnológico

<div align="center">

| Tecnología | Rol | Badge |
|---|---|---|
| **C# / .NET 8** | Lenguaje y plataforma base | ![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat-square&logo=dotnet&logoColor=white) |
| **WinUI 3** | Interfaz de usuario nativa de Windows | ![WinUI](https://img.shields.io/badge/WinUI_3-0078D4?style=flat-square&logo=windows&logoColor=white) |
| **Windows App SDK** | Framework de aplicaciones Windows | ![Windows App SDK](https://img.shields.io/badge/Windows_App_SDK-1.8-0078D6?style=flat-square&logo=windows&logoColor=white) |
| **SQLite** | Base de datos local embebida | ![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white) |
| **Entity Framework Core 8** | ORM y migraciones | ![EF Core](https://img.shields.io/badge/EF_Core-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white) |
| **CommunityToolkit.Mvvm** | Patrón MVVM (ObservableProperty, RelayCommand) | ![MVVM](https://img.shields.io/badge/MVVM_Toolkit-8.4-6C2BD9?style=flat-square) |
| **CommunityToolkit.WinUI DataGrid** | Tablas y grillas avanzadas | ![DataGrid](https://img.shields.io/badge/DataGrid-Toolkit-0078D4?style=flat-square) |
| **QuestPDF** | Generación de documentos PDF | ![QuestPDF](https://img.shields.io/badge/QuestPDF-2026-2E7D32?style=flat-square) |
| **QRCoder** | Generación de códigos QR | ![QRCoder](https://img.shields.io/badge/QRCoder-1.8-000000?style=flat-square) |

</div>

---

## 🧱 Arquitectura

El proyecto sigue una arquitectura por capas con patrón **MVVM** (Model-View-ViewModel), separando la interfaz, la lógica de presentación y el acceso a datos.

```text
SICAVI/
├── SICAVI/                     # Aplicación WinUI 3 (capa de presentación)
│   ├── Views/                  # Vistas XAML (UI)
│   ├── ViewModels/             # Lógica de presentación (MVVM)
│   ├── Converters/             # Convertidores de binding
│   ├── Assets/                 # Recursos gráficos
│   └── SICAVI.csproj
├── SICAVI.DAL/                 # Capa de acceso a datos
│   ├── Models/                 # Entidades del dominio
│   ├── Data/                   # DbContext y configuración EF Core
│   ├── Services/               # Servicios de datos
│   ├── Migrations/             # Migraciones de base de datos
│   └── SICAVI.DAL.csproj
├── SICAVI.slnx                 # Solución
├── sicavi-logo.png
└── README.md
```

### Módulos principales

| Módulo | Descripción |
|---|---|
| `Inventario` | Gestión de productos y stock |
| `Ventas` | Registro y consulta de ventas |
| `Cotizaciones` | Creación y seguimiento de cotizaciones |
| `Facturación` | Emisión y gestión de facturas |
| `Dashboard` | Indicadores y resumen operativo |
| `Configuración` | Parámetros del sistema y SMTP |

---

## ✅ Requisitos

- **Windows 10** (17763+) o **Windows 11**
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8+)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Windows App SDK / WinUI 3**

### Workloads de Visual Studio

- Desarrollo de escritorio con `.NET`
- Desarrollo de aplicaciones de Windows (WinUI)

### Verificación

```bash
dotnet --version
```

---

## 🚀 Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/MigatoA/SICAVI.git
cd SICAVI
```

### 2. Abrir la solución

- Abrir `SICAVI.slnx` en Visual Studio 2022.
- Esperar la restauración automática de paquetes NuGet.

### 3. Ejecutar la aplicación

- Seleccionar la plataforma destino (`x64` recomendado).
- Presionar `F5` para compilar y ejecutar.

---

## 🗄️ Base de datos

SICAVI utiliza **SQLite** como base de datos local. La base se crea automáticamente al ejecutar la aplicación.

**Ruta por defecto:**

```text
C:\Users\TU_USUARIO\AppData\Local\SICAVI\sicavi.db
```

### Migraciones (Entity Framework Core)

Crear una migración:

```bash
cd SICAVI.DAL
dotnet ef migrations add NombreMigracion --startup-project ../SICAVI
```

Aplicar migraciones:

```bash
dotnet ef database update --startup-project ../SICAVI
```

Eliminar la última migración:

```bash
dotnet ef migrations remove --startup-project ../SICAVI
```

---

## 🧭 Estado del proyecto

SICAVI se encuentra en **desarrollo activo**. Los módulos principales de inventario, ventas, cotizaciones, facturación y dashboard ya están integrados en la solución.

### Próximas mejoras

- [ ] Autenticación y control de acceso por roles (Admin / Empleado)
- [ ] Módulo de reportes avanzados (Excel / PDF)
- [ ] Configuración de tienda, IVA e impresora
- [ ] Envío de correos mediante SMTP
- [ ] Integración de asistente inteligente / chatbot con IA
- [ ] Empaquetado y distribución instalable

---

## 🤝 Convenciones de desarrollo

| Elemento | Convención |
|---|---|
| Clases | `PascalCase` |
| Métodos | `PascalCase` |
| Campos privados | `_camelCase` |
| Vistas XAML | `NombreView.xaml` |
| Commits | `feat:`, `fix:`, `docs:`, `refactor:` |

---

## 👨‍💻 Autores

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/MigatoA">
        <img src="https://github.com/MigatoA.png" width="100px;" alt="Andres Zapata"/><br />
        <sub><b>Andres Zapata</b></sub>
      </a><br />
      <a href="https://github.com/MigatoA">@MigatoA</a>
    </td>
    <td align="center">
      <a href="https://github.com/22MAT11">
        <img src="https://github.com/22MAT11.png" width="100px;" alt="Maira Torres"/><br />
        <sub><b>Maira Torres</b></sub>
      </a><br />
      <a href="https://github.com/22MAT11">@22MAT11</a>
    </td>
  </tr>
</table>

---

## 📄 Licencia

Este proyecto se distribuye bajo la licencia **MIT**. Consulta el archivo [LICENSE.txt](LICENSE.txt) para más información.

---

<div align="center">

  **SICAVI** — Sistema de Inventario, Compras y Ventas Inteligente  
  Hecho con 💙 para la gestión inteligente de ferreterías.

</div>
