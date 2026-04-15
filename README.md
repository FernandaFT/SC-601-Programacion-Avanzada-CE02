# 📌 Caso de Estudio #2 – Sistema de Alquiler de Casas

## 📖 Descripción
Este proyecto corresponde al Caso de Estudio #2 del curso de Programación Avanzada.  
Consiste en el desarrollo de un sistema web utilizando **ASP.NET MVC con C#**, que permite la **consulta y alquiler de casas**, integrando una base de datos en **SQL Server** mediante **Entity Framework**.

El sistema facilita la visualización de casas disponibles, su estado y el registro de alquileres de manera controlada.

---

## 🧩 Tecnologías Utilizadas
- ASP.NET MVC (.NET Framework)
- C#
- SQL Server
- Entity Framework
- Razor Views (HTML, CSS, Bootstrap)

---

## 🛢️ Base de Datos

### Nombre:
`CasoEstudioKN`

### Tabla: CasasSistema

| Campo             | Tipo           | Descripción |
|------------------|---------------|------------|
| IdCasa           | Bigint        | PK, Identity, NOT NULL |
| DescripcionCasa  | Varchar(30)   | NOT NULL |
| PrecioCasa       | Decimal(10,2) | Precio mensual |
| UsuarioAlquiler  | Varchar(30)   | NULL |
| FechaAlquiler    | Datetime      | NULL |

---

## ⚙️ Funcionalidades

### 🔍 Consulta de Casas
- Muestra:
  - Descripción
  - Precio
  - Usuario
  - Estado (Disponible / Reservada)
  - Fecha (formato dd/MM/yyyy)
- Filtra casas con precios entre ₡115,000 y ₡180,000
- Ordena mostrando primero las casas disponibles

---

### 🏠 Alquiler de Casas
- Permite alquilar una casa disponible
- Selección mediante DropdownList
- Precio mostrado automáticamente (solo lectura)
- Usuario obligatorio
- Fecha tomada automáticamente del sistema
- Actualiza la base de datos
- Redirige a la vista de consulta

---

## 🔄 Flujo del Sistema

1. Usuario ingresa a la vista de consulta
2. Visualiza las casas disponibles
3. Accede a la vista de alquiler
4. Selecciona una casa
5. Ingresa su nombre
6. Confirma el alquiler
7. El sistema actualiza la información y redirige

---

## 🧪 Datos de Prueba

```sql
INSERT INTO CasasSistema VALUES ('Casa en San José',190000,null,null)
INSERT INTO CasasSistema VALUES ('Casa en Alajuela',145000,null,null)
INSERT INTO CasasSistema VALUES ('Casa en Cartago',115000,null,null)
INSERT INTO CasasSistema VALUES ('Casa en Heredia',122000,null,null)
INSERT INTO CasasSistema VALUES ('Casa en Guanacaste',105000,null,null)
