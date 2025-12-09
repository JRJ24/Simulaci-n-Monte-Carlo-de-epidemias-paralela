# Simulación Modelo SIR Paralelo en Grilla 2D

## Descripción del Proyecto
Este proyecto implementa una simulación de propagación de epidemias basada en el modelo **SIR (Susceptible-Infectado-Recuperado)** sobre una grilla de **1000x1000 celdas** (1 millón de agentes). 

El objetivo principal es comparar el rendimiento de una **implementación secuencial** frente a una **implementación paralela** utilizando C# (.NET 10) y `Parallel.For`, analizando el *Speed-up* obtenido al utilizar múltiples núcleos de procesamiento.

Además, se simula una distribución demográfica realista mediante **matrices de población aleatorias (Clusters/Ciudades)** en lugar de una distribución uniforme.

## Estructura del Proyecto
- **/code/secuencial**: Código fuente de la versión secuencial (1 hilo).
- **/code/paralela**: Código fuente de la versión paralela (Multihilo con descomposición de dominio).
- **/results**: Contiene gráficas de rendimiento y animaciones generadas.
- **visualizer.py**: Script de Python para generar la visualización (mapas de calor) a partir de los datos binarios.

## Requisitos
- **.NET SDK 10.0** (o superior).
- **Python 3.x** con las librerías: `numpy`, `matplotlib`.

## Instrucciones de Ejecución

### 1. Compilación y Ejecución (C#)
Navega a la carpeta del proyecto paralelo para ejecutar la simulación y los benchmarks de escalabilidad:

```bash
cd code/paralela
dotnet run -c Release

cd code/secuencial
dotnet run -C Release