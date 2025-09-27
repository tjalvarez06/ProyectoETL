# ProyectoETL – Sistema de Análisis de Opiniones de Clientes

## Objetivo
Implementar un pipeline ETL en **C# (consola)** que:
- **Extrae** datos de archivos CSV (clientes, productos, encuestas, comentarios sociales, reseñas web y fuentes).
- **Transforma** los datos aplicando limpieza, normalización y validaciones de integridad.
- **Carga** los registros en SQL Server en la base **dbProyectoETL**.

---

## Flujo de trabajo (ETL)

1. **Extracción**  
   - `GestorLecturaCsv`: lee CSVs sin librerías externas (`File.ReadAllLines` + parser propio).
   - Convierte cada fila en objetos de los Models (`Cliente`, `Producto`, `Fuente`, `Survey`, `ComentarioSocial`, `ResenaWeb`).

2. **Transformación y Validación**  
   - `GestorLimpieza`:  
     - Elimina duplicados.  
     - Normaliza emails, categorías y fechas.  
     - Valida claves foráneas, añadiendo fuentes nuevas si es necesario.  

3. **Carga**  
   - `GestorCargaSQL`:  
     - Limpia las tablas destino (DELETE).  
     - Inserta primero dimensiones (Clientes, Productos, Fuentes).  
     - Inserta hechos (Encuestas, ComentariosSociales, ResenasWeb) respetando PK/FK.  
     - Usa **ADO.NET** (`SqlConnection`, `SqlCommand`).

---
