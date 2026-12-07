# Diagramas del Proyecto

Coloca aquí los diagramas técnicos del sistema flowchart TB
    subgraph UI["Capa de Interfaz (Windows Forms / GDI+)"]
        Menu["FormMenu.cs"]
        CadeteForm["FormRegistroCadete.cs"]
        Narrativa["FormNarrativa.cs"]
        Boveda["FormBovedaMemoria.cs"]
        Reportes["FormReportesYDatasets.cs"]
        Estacion["FormSelectorEstacion.cs"]
        Mapa3D["FormMapa2D.cs\n(Bucle dt, Cámara 3ra Persona, Combate, HUD)"]
    end

    subgraph M3D["Pipeline de Modelos 3D (Models3D/)"]
        ObjLoader["ModeloObj3D.cs\n(Vértices, Caras, Materiales)"]
        NinjaModel["JugadorModel3D.cs\n(cyber_ninja.obj + Respaldo)"]
        OtrasMallas["EnemigosModel3D.cs /\nArsenalModel3D.cs / EstructurasModel3D.cs"]
        ObjFile[("cyber_ninja.obj\n(Blender / TRELLIS)")]
    end

    subgraph DomPers["Dominio y Persistencia"]
        Personaje["Personaje.cs / Cadete.cs\n(XP, Rango, Inventario)"]
        DTO["ModelosPersistencia.cs\n(DTOs de Estado)"]
        DAL["GestorBD.cs\n(ADO.NET / Transacciones ACID)"]
    end

    subgraph DB["SQL Server"]
        SQLDB[("DeadSignal_DB\n5 Tablas Relacionales")]
    end

    Menu --> CadeteForm
    Menu --> Narrativa
    Menu --> Boveda
    Menu --> Reportes
    Menu --> Mapa3D
    Mapa3D --> Estacion

    Mapa3D --> NinjaModel
    Mapa3D --> OtrasMallas
    NinjaModel --> ObjLoader
    OtrasMallas --> ObjLoader
    ObjLoader --> ObjFile

    Mapa3D --> Personaje
    Boveda --> DTO
    Reportes --> DAL
    Mapa3D --> DTO
    DTO --> DAL
    DAL --> SQLDB y enlázalos desde `docs/arquitectura.md`, `docs/modelo-de-datos.md` o `README.md`.

Ejemplos recomendados:
- Diagrama de arquitectura / componentes (`FormMapa2D`, `Models3D`, formularios, `GestorBD`, `DeadSignal_DB`).
- Diagrama entidad-relación (ER) de `DeadSignal_DB`.
- Diagrama de flujo del bucle de renderizado 3D y persistencia.
