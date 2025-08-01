# 🐱 CatFactsApp

Aplicación web desarrollada en .NET 8 + React que genera frases aleatorias sobre gatos acompañadas de un GIF relacionado. Utiliza una arquitectura limpia, Entity Framework Core con enfoque Code First, y registra cada búsqueda en base de datos.

---

## 🚀 Tecnologías utilizadas

- ASP.NET Core 8 (Web API)
- React (Vite)
- Entity Framework Core (Code First)
- SQL Server
- APIs públicas:
  - [Cat Facts API](https://catfact.ninja/)
  - [Giphy API](https://developers.giphy.com/)

---

## 🧩 Funcionalidades

- Consulta una frase aleatoria de gato desde Cat Facts API.
- Busca un GIF en Giphy relacionado con la frase.
- Muestra ambos resultados en pantalla.
- Al presionar el botón “Recargar”, se realiza una nueva búsqueda y se guarda el historial en la base de datos (`History`).
- Visualización del historial de búsquedas.

---

## 🗂️ Estructura del proyecto

CatFactsApp/ # Proyecto principal (.NET Core Web API)
│
├── CatFactsApp.Fact/ # Módulo para frases de gatos
│ ├── Entities/
│ ├── Repository/
│ └── Services/
│
├── CatFactsApp.Gif/ # Módulo para gifs desde Giphy
│ ├── Data/
│ ├── Services/
│ └── Migrations/
│
├── CatFactsApp.Integration/ # Contiene patrón CQRS
│ ├── Facts/
│ └── Gif/
│
├── CatFactsApp.SharedKernel/ # Entidades, interfaces y lógica común



## ⚙️ Configuración y ejecución

### 🧩 Requisitos previos

Antes de ejecutar el proyecto, asegúrate de tener instalados:

.NET SDK 8

SQLServer 

Herramienta de administración de base de datos (Management studio, DBeaver, etc.)


### 🔐 Configuración de secretos

Usa `UserSecrets` para proteger tu clave de API de Giphy:

```bash
dotnet user-secrets set "Giphy:ApiKey" "voaNIOg1u7ONPbckzWK71C48YqCOkhVP"



###⚙️ Configurar la cadena de conexión en appsettings.json


{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=Prueba;Username=Configurar usuario ;Password=Configurar contraseña"
  }
}

###⚙️ Aplicar las migraciones y actualizar la base de datos

ejecutar comando en terminal Update-DataBase -Context GifDbContext



