# Reporte de Practica - Tarea 3.3: Resolucion de Casos Reales con Estructuras Lineales

## 1. Objetivo
Disenar e implementar una aplicacion de escritorio ejecutable en C# (.NET 10 / Windows Forms) que resuelva un problema real mediante una estructura de datos lineal, aplicando separacion de responsabilidades entre estructuras de datos, modelos, servicios de dominio e interfaz grafica.

---

## 2. Escenario Seleccionado y Justificacion de la Estructura Elegida

### Escenario: Simulacion de Despacho de Aviones con Colas de Prioridad

- **Descripcion del problema real:** En una torre de control aereo, las aeronaves que solicitan despegue o aterrizaje no pueden atenderse bajo una cola FIFO simple, ya que un vuelo en situacion de emergencia requiere atencion inmediata por encima de vuelos regulares o de carga. Al mismo tiempo, entre aeronaves con el mismo nivel de urgencia debe respetarse el orden de llegada.
- **Estructura elegida:** **Cola de Prioridad (`IColaPrioridad<Vuelo>`)** con desempate FIFO y cuatro niveles definidos en `NivelPrioridad`:
  1. `Emergencia` (prioridad 1, maxima urgencia)
  2. `Prioritario` (prioridad 2)
  3. `Regular` (prioridad 3)
  4. `Carga` (prioridad 4, menor urgencia)
- **Justificacion:**
  - Una **Pila (LIFO)** seria inadecuada porque dejaria en espera indefinida a los primeros vuelos en llegar.
  - Una **Cola simple (FIFO)** impediria adelantar aeronaves en emergencia.
  - La **Cola de Prioridad** garantiza que `VerFrente()` y `Desencolar()` obtengan siempre el vuelo de mayor urgencia en **O(1)** (variante dinamica), mientras que la insercion ordenada mantiene el orden FIFO entre vuelos de igual prioridad.
- **Variantes de memoria implementadas:**
  - `ColaPrioridadEstatica<T>`: respaldada por un arreglo de tamano fijo `(T Dato, int Prioridad)[]`, ideal cuando la pista o espacio aereo tiene un limite estricto de aeronaves en espera; controla desbordamiento (`InvalidOperationException`).
  - `ColaPrioridadDinamica<T>`: respaldada por nodos enlazados (`NodoColaPrioridad<T>`), permite crecimiento dinamico bajo demanda sin limite fijo de capacidad.

| Operacion | ColaPrioridadEstatica | ColaPrioridadDinamica |
| :--- | :--- | :--- |
| `Encolar` | O(n) | O(n) |
| `Desencolar` | O(n) | O(1) |
| `VerFrente` | O(1) | O(1) |
| `Limpiar` | O(n) | O(1) |
| Memoria | Fija O(N) | Dinamica O(n) |

---

## 3. Arquitectura del Proyecto (Separacion de Responsabilidades)

- **Estructuras (`Estructuras/Interfaces`, `Estructuras/Estatica`, `Estructuras/Dinamica`):** Implementan `IColaPrioridad<T>`, `ColaPrioridadEstatica<T>`, `ColaPrioridadDinamica<T>` y `NodoColaPrioridad<T>` sin dependencias de dominio ni de interfaz grafica.
- **Modelos (`Modelos/`):** `Vuelo`, `NivelPrioridad` y `TipoMemoria` representan los datos del dominio.
- **Servicios (`Servicios/`):** `ControlTraficoService` encapsula las reglas de negocio del despacho aereo, manteniendo la cola de espera y el historial de vuelos despachados.
- **Interfaz Grafica (`Form1.Designer.cs` y `Form1.cs`):** Diseno responsivo en `Form1.Designer.cs` mediante `TableLayoutPanel` y propiedades `Dock`/`Anchor` sin emojis. `Form1.cs` unicamente enlaza eventos hacia `ControlTraficoService` y actualiza la vista.

---

## 4. Diagramas de Clases UML

### 4.1 Estructura Lineal (Cola de Prioridad)

```mermaid
classDiagram
    class IColaPrioridad~T~ {
        <<interface>>
        +int Cantidad
        +int? CapacidadMaxima
        +bool EstaVacia
        +bool EstaLlena
        +Encolar(T elemento, int prioridad) void
        +Desencolar() T
        +VerFrente() T
        +Limpiar() void
        +ObtenerElementos() IReadOnlyList~T~
    }

    class ColaPrioridadEstatica~T~ {
        -(T, int)[] _elementos
        -int _cantidad
        +ColaPrioridadEstatica(int capacidadMaxima)
        +Encolar(T elemento, int prioridad) void
        +Desencolar() T
        +VerFrente() T
        +Limpiar() void
        +ObtenerElementos() IReadOnlyList~T~
    }

    class ColaPrioridadDinamica~T~ {
        -NodoColaPrioridad~T~? _frente
        -int _cantidad
        +Encolar(T elemento, int prioridad) void
        +Desencolar() T
        +VerFrente() T
        +Limpiar() void
        +ObtenerElementos() IReadOnlyList~T~
    }

    class NodoColaPrioridad~T~ {
        +T Dato
        +int Prioridad
        +NodoColaPrioridad~T~? Siguiente
    }

    IColaPrioridad <|.. ColaPrioridadEstatica
    IColaPrioridad <|.. ColaPrioridadDinamica
    ColaPrioridadDinamica *-- NodoColaPrioridad
```

### 4.2 Modelos, Servicio y Capa Visual

```mermaid
classDiagram
    class TipoMemoria {
        <<enumeration>>
        Estatica
        Dinamica
    }

    class NivelPrioridad {
        <<enumeration>>
        Emergencia = 1
        Prioritario = 2
        Regular = 3
        Carga = 4
    }

    class Vuelo {
        +string Codigo
        +string Aerolinea
        +string TipoOperacion
        +NivelPrioridad Prioridad
        +DateTime HoraRegistro
        +ToString() string
    }

    class ControlTraficoService {
        -IColaPrioridad~Vuelo~ _colaVuelos
        -List~Vuelo~ _historialDespachados
        +Vuelo? UltimoVueloDespachado
        +RegistrarVuelo(codigo, aerolinea, operacion, prioridad) Vuelo
        +DespacharSiguiente() Vuelo
        +ObtenerProximoVuelo() Vuelo?
        +ObtenerColaEspera() IReadOnlyList~Vuelo~
        +Reiniciar(TipoMemoria tipo, int capacidad) void
    }

    class Form1 {
        -ControlTraficoService _controlTraficoService
    }

    Vuelo --> NivelPrioridad
    ControlTraficoService --> IColaPrioridad
    ControlTraficoService --> Vuelo
    ControlTraficoService --> NivelPrioridad
    ControlTraficoService --> TipoMemoria
    Form1 --> ControlTraficoService
```

---

## 5. Casos de Prueba

### 5.1 Casos de Prueba de Estructura y Servicio

| ID | Componente | Caso Evaluado | Resultado Esperado | Estado |
| :--- | :--- | :--- | :--- | :--- |
| CP-01 | `ColaPrioridadEstatica` / `Dinamica` | Encolar vuelos Carga, Regular, Emergencia y Prioritario | Atiende Emergencia -> Prioritario -> Regular -> Carga | Verificado |
| CP-02 | `ColaPrioridadEstatica` / `Dinamica` | Encolar tres vuelos con la misma prioridad | Respeta el orden de llegada (FIFO) entre prioridades iguales | Verificado |
| CP-03 | `ColaPrioridadEstatica` / `Dinamica` | Desencolar o consultar frente en cola vacia | Lanza `InvalidOperationException` | Verificado |
| CP-04 | `ColaPrioridadEstatica` | Encolar superando la capacidad configurada | Lanza `InvalidOperationException` por desbordamiento | Verificado |
| CP-05 | `ColaPrioridadEstatica` | Instanciar con capacidad menor o igual a cero | Lanza `ArgumentOutOfRangeException` | Verificado |
| CP-06 | `ControlTraficoService` | Registrar `VB-101` (Regular), `AM-911` (Emergencia) y `DL-204` (Prioritario) | Despacha primero `AM-911`, luego `DL-204` y finalmente `VB-101` | Verificado |
| CP-07 | `ControlTraficoService` | Despachar cuando no hay vuelos en espera | Lanza `InvalidOperationException` | Verificado |

### 5.2 Casos de Prueba Funcionales en Interfaz Grafica

| ID | Accion del Usuario | Resultado Esperado | Estado |
| :--- | :--- | :--- | :--- |
| UI-01 | Registrar vuelo Regular, luego Carga y luego Emergencia | El vuelo de Emergencia aparece al inicio de "Cola de Espera" y en "Proximo a despachar" | Verificado |
| UI-02 | Presionar "Despachar Siguiente" | El vuelo al frente sale de la cola de espera y pasa a "Historial de Vuelos Despachados" | Verificado |
| UI-03 | Seleccionar memoria "Estatica", capacidad 2 y registrar 3 vuelos | Se muestra aviso de desbordamiento sin cerrar la aplicacion | Verificado |
| UI-04 | Redimensionar o maximizar la ventana principal | Todos los paneles, listas y botones se adaptan proporcionalmente sin traslape | Verificado |

---

## 6. Conclusiones
La implementacion mediante la interfaz `IColaPrioridad<T>` permitio intercambiar de forma transparente las variantes de memoria estatica y dinamica sin modificar el servicio ni la interfaz grafica. El diseno responsivo en `Form1.Designer.cs` mediante `TableLayoutPanel` asegura una visualizacion clara y adaptable en cualquier resolucion.
