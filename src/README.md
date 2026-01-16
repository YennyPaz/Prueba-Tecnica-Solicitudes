# Prueba Técnica: API de Gestión de Solicitudes

Esta solución consiste en una API REST desarrollada en .NET 8 utilizando una arquitectura limpia, contenedorizada con docker y con una base de datos Sql Server

# Requisitos Previos
1. docker-desktop iniciado.
2. git instalado.

# Instalación y Ejecución Para subir API y Base de Datos

1.  Clonar el repositorio:
    ```bash
    git clone [https://github.com/TU_USUARIO/TU_REPO.git](https://github.com/TU_USUARIO/TU_REPO.git)
    cd Solicitudes
    ```

2.  subit los contenedores:
    ```bash
    docker-compose up --build
    ```

# Inicializar  Base de Datos
La solución está diseñada para ser Plug & Play. No es necesario ejecutar scripts SQL manuales.

# la API (Swagger)
se puede probar los endpoints (GET, POST, PUT) desde la interfaz de Swagger:
[http://localhost:8080/swagger](http://localhost:8080/swagger)


