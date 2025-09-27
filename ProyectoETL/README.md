\# ProyectoETL – Sistema de Análisis de Opiniones de Clientes



\## Objetivo

Implementación de un pipeline ETL en \*\*C#\*\* que:

\- \*\*Extrae\*\* datos de archivos CSV (clientes, productos, encuestas, comentarios sociales, reseñas web y fuentes).

\- \*\*Transforma\*\* los datos aplicando limpieza, normalización y validaciones de integridad.

\- \*\*Carga\*\* los registros en SQL Server.



---



\## Flujo de trabajo (ETL)



1\. \*\*Extracción\*\*  

&nbsp;  - `GestorLecturaCsv`: lee CSVs.

&nbsp;  



2\. \*\*Transformación y Validación\*\*  

&nbsp;  - `GestorLimpieza`:  

&nbsp;    - Elimina duplicados.  

&nbsp;    - Normaliza emails, categorías y fechas.  

&nbsp;    - Valida claves foráneas.  



3\. \*\*Carga\*\*  

&nbsp;  - `GestorCargaSQL`:  

&nbsp;    - Limpia las tablas.  

&nbsp;    - Inserta (Clientes, Productos, Fuentes, Encuestas, ComentariosSociales, ResenasWeb) respetando PK/FK.  



---



\## Diagrama Entidad–Relación (ER)



```mermaid

erDiagram

&nbsp; Clientes ||--o{ Encuestas : tiene

&nbsp; Clientes ||--o{ ComentariosSociales : tiene

&nbsp; Clientes ||--o{ ResenasWeb : tiene



&nbsp; Productos ||--o{ Encuestas : incluye

&nbsp; Productos ||--o{ ComentariosSociales : incluye

&nbsp; Productos ||--o{ ResenasWeb : incluye



&nbsp; Fuentes ||--o{ Encuestas : proviene\_de

&nbsp; Fuentes ||--o{ ComentariosSociales : proviene\_de




