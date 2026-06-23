# Ingematica Technical Test - C# WinForms

Prueba técnica desarrollada en C# utilizando Windows Forms.

## Descripción

La aplicación permite calcular los días de demora y la fecha estimada de llegada de un transporte según:

- Localidad de destino.
- Tipo de transporte.
- Tipo de recorrido (Ruta o Autopista).

Además, el cálculo de la fecha de llegada considera únicamente días hábiles, excluyendo sábados y domingos.

## Funcionalidades

- Selección de localidad de destino.
- Selección de tipo de transporte.
- Selección de recorrido.
- Cálculo automático de días de demora.
- Cálculo de fecha estimada de llegada.
- Limpieza de datos mediante botón "Limpiar".

## Tecnologías utilizadas

- C#
- .NET Framework
- Windows Forms
- Visual Studio
- Git
- GitHub

## Estructura del proyecto

```text
IngematicaAppTest
│
├── IngematicaAppTest.Model
├── IngematicaAppTest.Business
├── IngematicaAppTest.Service
└── IngematicaAppTest (UI)
```

## Arquitectura

El proyecto se encuentra organizado en capas:

- Model: entidades del sistema.
- Business: lógica de negocio.
- Service: comunicación entre la interfaz y la lógica.
- UI: interfaz gráfica desarrollada con Windows Forms.

## Autor

Melina Cora
