if object_id ('produc') is not null
drop table T_CLIENTE;
if object_id ('imagenes') is not null
drop table T_CREDITO;
-- Crear Tablas
CREATE TABLE produc(
    Id INT NOT NULL,
    Nombre VARCHAR(200) NOT NULL,
    Descripcion VARCHAR(1000),
    Precio DECIMAL(18,2) NOT NULL,
    FechaCreacion DATETIME 
    Estado VARCHAR(30)
);
CREATE TABLE imagenes(
Id_Persona INT NOT NULL,
imagen VARCHAR (30),
);
-- Insertar valores dentro de las tablas 
INSERT INTO produc VALUES (1,'arroz','roa',228.50,'1970/10/10','activo')
INSERT INTO produc VALUES (2,'manzana','gala',300.50,'1970/10/10','activo')
INSERT INTO produc VALUES (3,'pera','chileana',564.50,'1970/10/10','activo')
INSERT INTO produc VALUES (4,'lenteja','diana',987.50,'1970/10/10','activo')

INSERT INTO imagenes VALUES (1,'image1')
INSERT INTO imagenes VALUES (2,'image2')
INSERT INTO imagenes VALUES (3,'image3')
-- mostrar la informacion pero ordenada por precio 
SELECT * FROM `produc` ORDER BY Precio


