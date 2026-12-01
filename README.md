# Tarea 3.3: Resolucion de Casos Reales con Estructuras Lineales

Aplicacion de escritorio desarrollada en C# (.NET 10 / Windows Forms) que simula un sistema de **Despacho de Aviones mediante Colas de Prioridad**, con soporte para memoria estatica y memoria dinamica.

## Escenario Implementado

**Despacho de Aviones con Colas de Prioridad:**
Los vuelos se registran indicando codigo, aerolinea, tipo de operacion (`Despegue` o `Aterrizaje`) y nivel de prioridad:

1. `Emergencia` (Prioridad 1)
2. `Prioritario` (Prioridad 2)
3. `Regular` (Prioridad 3)
4. `Carga` (Prioridad 4)

La cola atiende primero a las aeronaves de mayor urgencia y respeta el orden de llegada (FIFO) entre vuelos con el mismo nivel de prioridad.

## Arquitectura del Proyecto

```text
Resolución de casos reales con estructuras lineales.slnx
├── REPORTE_PRACTICA.md
├── REPORTE_PRACTICA.pdf
└── AppEstructurasLineales/
    ├── Estructuras/
    │   ├── Interfaces/
    │   │   └── IColaPrioridad.cs
    │   ├── Estatica/
    │   │   └── ColaPrioridadEstatica.cs
    │   └── Dinamica/
    │       ├── ColaPrioridadDinamica.cs
    │       └── NodoColaPrioridad.cs
    ├── Modelos/
    │   ├── NivelPrioridad.cs
    │   ├── TipoMemoria.cs
    │   └── Vuelo.cs
    ├── Servicios/
    │   └── ControlTraficoService.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    └── Program.cs
```

### Separacion de Responsabilidades
- **Estructuras:** Implementacion generica de `IColaPrioridad<T>` en variante estatica (arreglo de capacidad fija con control de desbordamiento) y dinamica (lista enlazada ordenada).
- **Modelos:** Entidad `Vuelo` y enumeraciones `NivelPrioridad` y `TipoMemoria`.
- **Servicios:** `ControlTraficoService` encapsula el registro, despacho, consulta del proximo vuelo, historial de despachados y precarga de datos de ejemplo.
- **Interfaz Grafica:** `Form1.Designer.cs` define el diseno responsivo con `TableLayoutPanel`; `Form1.cs` conecta los eventos hacia `ControlTraficoService` sin mezclar logica de negocio.

## Requisitos y Ejecucion

- .NET SDK 10.0 (Windows) o Visual Studio 2022/2026 con soporte para Windows Forms.

Desde la carpeta raiz de la solucion:

```powershell
dotnet build "Resolución de casos reales con estructuras lineales.slnx"
dotnet run --project "AppEstructurasLineales/AppEstructurasLineales.csproj"
```

## Funcionalidades Principales

- Seleccion entre memoria **Dinamica (Lista Enlazada)** y **Estatica (Arreglo)** con capacidad configurable.
- Boton **Precargar Datos** para cargar vuelos de ejemplo con distintos niveles de prioridad.
- Registro manual de vuelos con validacion de campos y control de desbordamiento en memoria estatica.
- Despacho del vuelo con mayor prioridad y registro en el historial de vuelos despachados.

## Reporte de Practica

La justificacion de la estructura elegida, diagramas de clases UML y casos de prueba se encuentran en:
- [REPORTE_PRACTICA.md](REPORTE_PRACTICA.md)
- [REPORTE_PRACTICA.pdf](REPORTE_PRACTICA.pdf)
