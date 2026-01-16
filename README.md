# Prueba Técnica: API de Gestión de Solicitudes

Esta solución consiste en una API REST desarrollada en .NET 8 utilizando una arquitectura limpia, contenedorizada con docker y con una base de datos Sql Server

# Requisitos Previos
1. docker-desktop iniciado.
2. git instalado.
3. .NET 8 SDK (para desarrollo local).

# Instalación y Ejecución

1.  Clonar el repositorio:
     ```bash
    git clone https://github.com/YennyPaz/Prueba-Tecnica-Solicitudes.git
    cd Solicitudes
    ```
2.  Copie el archivo `.env.example` y renómbrelo como `.env`:
    ```bash
    cp .env.example .env
    ```
3.  Edite el archivo `.env` si desea personalizar la conexion de bd y configure las variables de entorno (especialmente la contraseña de SQL Server).

4.  Subir los contenedores:
    ```bash
    docker-compose up --build
    ```

# Inicializar  Base de Datos
La solución está diseñada para ser Plug & Play. No es necesario ejecutar scripts SQL manuales.

# la API (Swagger)
se puede probar los endpoints (GET, POST, PUT) desde la interfaz de Swagger:
http://localhost:5000/swagger

