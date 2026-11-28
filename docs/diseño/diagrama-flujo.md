flowchart TD
    A([Inicio]) --> B{¿Se recibió una ruta?}
    B -- Sí --> D[Obtener ruta del argumento]
    B -- No --> C[Solicitar ruta por consola]
    C --> E[Leer y validar archivo]
    D --> E
    E --> F{¿Archivo y datos válidos?}
    F -- No --> ERR[Mostrar mensaje de error]
    F -- Sí --> G[Almacenar pares en lista enlazada]
    G --> H{¿Existen al menos dos pares?}
    H -- No --> ERR
    H -- Sí --> I[Solicitar valor Xk]
    I --> J{¿Xk es válido y finito?}
    J -- No --> ERR
    J -- Sí --> K[Calcular medias de X e Y]
    K --> L[Calcular Sxx, Syy y Sxy]
    L --> M{¿Sumatorias finitas y Sxx mayor que cero?}
    M -- No --> ERR
    M -- Sí --> N[Calcular Beta1 y Beta0]
    N --> O{¿Syy es cero?}
    O -- Sí --> P[Asignar R y R2 como no definidos]
    O -- No --> Q[Calcular R y R2]
    P --> R[Calcular predicción Yk]
    Q --> R
    R --> S{¿Resultados numéricos finitos?}
    S -- No --> ERR
    S -- Sí --> T[Mostrar resultados]
    T --> U([Fin exitoso: código 0])
    ERR --> V([Fin con error: código 1])