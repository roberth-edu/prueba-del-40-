--Creacion de la base de datos--
Create database Shopping_Don_Pepito
go
--20250396 Roberth Eduardo Martinez Rodriguez 20250307 Alex Darìo Gutièrrez Duràn--
use Shopping_Don_Pepito
go

--Creacion de la tabla Roles--
Create table Roles(
idRol int primary key identity (1,1),
nombreRol varchar (30) not null);
go
--Creacion de la tabla Usuario--
CREATE TABLE Usuario (
idUsuario INT PRIMARY KEY IDENTITY(1,1),
nombreUsuario VARCHAR(30) NOT NULL,
apellidoUsuario VARCHAR(30) NOT NULL,
idRol INT,
telefonoUsuario VARCHAR(9),
salario DECIMAL(10,2) NOT NULL CHECK (salario > 0),
fechaInicio DATE,
contraseña VARBINARY(8),
CONSTRAINT fkRol FOREIGN KEY (idRol) REFERENCES Roles(idRol) ON DELETE CASCADE
);

go
--Creacion de tabla Proveedores--
Create table Proveedores(
idProveedor int primary key identity (1,1),
nombreProveedor varchar (50) not null);
go
--Creacion de tabla Productos--
create table Productos (
idProducto int identity(1,1) primary key,
nombreProducto varchar(100) not null,
descripcionProducto varchar(255),
idCategoria int,
precioUnitario decimal(10,2),
CostoUnitario decimal(10,2),
id_Proveedor int,
constraint fkProveedor foreign key (id_Proveedor) references Proveedores(idProveedor) on delete cascade,
);
go
--Creacion de tabla Inventario--
create table inventarios (
idInventario int identity(1,1) primary key,
cantidadInventario int not null default 0 check (cantidadInventario >= 0),
estado VARCHAR(20) DEFAULT 'Disponible',
stock INT DEFAULT 0 CHECK (stock >= 0),
DescripcionInventario varchar(100),
FechaIngreso date,
idProducto int,
constraint fkProducto foreign key (idProducto) references productos(idProducto) on delete cascade
);
go
--Creacion de tabla ventas--
create table ventas (
id int primary key identity (1,1),
fecha date,
nombreVenta varchar (40),
usuario_id int,
total decimal(10,2) not null,
constraint fkUsuario foreign key (usuario_id) references Usuario(idUsuario) on delete cascade
);
go
--Creacion de la tabla detalle_venta--
create table detalle_venta (
id int primary key identity (1,1),
venta_id int,
inventario_id int,
cantidad int,
precio_unitario decimal(10,2),
constraint fkventa foreign key (venta_id) references ventas(id) on delete cascade,
constraint fkinventarios foreign key (inventario_id) references inventarios(idInventario) on delete cascade
);
go
--Ingresamos datos a la tabla Roles--
insert into Roles (nombreRol) values 
('Administrador'),
('Vendedor'),
('Almacenista');
go
--ingresamos datos a la tabla usuario--
INSERT INTO Usuario (nombreUsuario, apellidoUsuario, idRol, telefonoUsuario, salario, fechaInicio, contraseña)
VALUES
('Laura', 'García',   1, '77778888', 800.00, '2024-01-15', HASHBYTES('SHA2_256', '1234')),
('Carlos','Pérez',    2, '77779999', 600.00, '2024-03-20', HASHBYTES('SHA2_256', 'a')),
('Ana',   'Martínez', 3, '70001111', 500.00, '2024-05-10', HASHBYTES('SHA2_256', '321')),
('Luis',  'Torres',   4, '72223333', 550.00, '2024-06-12', HASHBYTES('SHA2_256', '4567')),
('Marta', 'López',    2, '75556666', 650.00, '2024-07-01', HASHBYTES('SHA2_256', '7894')),
('José',  'Ramírez',  3, '74445555', 580.00, '2024-08-18', HASHBYTES('SHA2_256', 'jalisco')),
('Marco', 'Hernández',1, '79990000', 900.00, '2024-09-05', HASHBYTES('SHA2_256', 'marco'));
GO



--Ingresamos datos a la tabla Proveedores--
insert into Proveedores (nombreProveedor) values
('Distribuidora GlobalTech S.A.'),
('Suministros Industriales Monterrey'),
('Papelería y Oficina del Norte'),
('Importadora LogiMax'),
('Proveedoras Unidas del Centro'),
('Comercializadora Eléctrica del Bajío'),
('TecnoSistemas y Equipos S.A.'),
('Agroinsumos del Pacífico'),
('Plásticos y Empaques Rivera'),
('Proveedora de Limpieza CleanPro');
go
--Ingreamos datos a la tabla productos--
insert into Productos (nombreProducto, descripcionProducto, idCategoria, precioUnitario, CostoUnitario, id_Proveedor) values 
('Mouse Inalámbrico Logitech M185', 'Mouse óptico inalámbrico de 2.4GHz con receptor USB, color negro', 1, 19.99, 12.50, 1),
('Teclado Mecánico Redragon K552', 'Teclado mecánico retroiluminado con switches blue, ideal para gaming', 1, 45.99, 30.00, 2),
('Cafetera Oster 12 Tazas', 'Cafetera eléctrica con función de autoapagado y filtro reutilizable', 2, 39.90, 22.00, 1),
('Silla Ergonómica Oficina', 'Silla giratoria con soporte lumbar y altura ajustable, color negro', 2, 129.99, 85.00, 2),
('Smartphone Xiaomi Redmi Note 12', 'Pantalla AMOLED de 6.67", 128GB de almacenamiento, cámara triple', 1, 249.99, 185.00, 3),
('Freidora de Aire 4L', 'Freidora sin aceite con control digital de temperatura y tiempo', 2, 89.90, 60.00, 1),
('Audífonos Sony WH-CH520', 'Audífonos inalámbricos Bluetooth con batería de hasta 50 horas', 1, 59.99, 38.00, 3),
('Lámpara de Escritorio LED', 'Lámpara táctil con brazo flexible, 3 niveles de brillo', 2, 24.50, 14.00, 1),
('Monitor Samsung 24"', 'Monitor LED Full HD con entrada HDMI y diseño sin bordes', 1, 129.99, 92.00, 2),
('Disco Duro Externo 1TB Seagate', 'Disco portátil USB 3.0 compatible con Windows y Mac', 1, 64.99, 45.00, 3);
go
--Ingresamos datos a la tabla inventario--
insert into inventarios (cantidadInventario, estado, stock, DescripcionInventario, FechaIngreso, idProducto)
values
(150, 'Disponible', 120, 'Inventario almacenado en bodega principal', '2025-04-15', 1),
(80, 'Disponible', 75, 'Stock para tienda física y ventas online', '2025-05-01', 2),
(60, 'Disponible', 50, 'Existencias para temporada primavera', '2025-03-20', 3),
(40, 'Disponible', 35, 'Inventario reservado para pedidos especiales', '2025-02-10', 4),
(200, 'Disponible', 190, 'Stock general para distribución nacional', '2025-01-05', 5),
(100, 'Disponible', 90, 'Inventario en almacén secundario', '2025-06-12', 6),
(120, 'Disponible', 110, 'Stock para campaña promocional', '2025-07-01', 7),
(75, 'Disponible', 70, 'Inventario para tienda online', '2025-05-30', 8),
(50, 'Disponible', 48, 'Existencias para ventas locales', '2025-03-18', 9),
(90, 'Disponible', 85, 'Inventario actualizado a fecha reciente', '2025-06-20', 10);
go
--Ingresamos datos a la tabla Ventas--
insert into ventas (fecha, nombreventa, usuario_id, total)
values 
('2025-09-01', 'combo energía carretera', 2, 250.00),
('2025-09-02', 'paquete snack viajero', 2, 320.50),
('2025-09-03', 'kit mantenimiento express', 2, 180.75),
('2025-09-04', 'recarga ruta nocturna', 2, 410.00),
('2025-09-05', 'combo hidratación rápida', 2, 95.25),
('2025-09-06', 'venta full tanqueo plus', 2, 670.80);
go
--Ingresamos datos a la tabla de detalle--
INSERT INTO detalle_venta ( venta_id, inventario_id, cantidad, precio_unitario)
VALUES 
( 1, 1, 2, 25.00),
( 2, 2, 1, 45.50),
( 3, 3, 3, 18.25),
( 4, 4, 1, 410.00),
( 5, 5, 5, 19.05),
( 6, 6, 2, 335.40);
go


select *from Usuario
select *from Roles
select *from ventas
select *from detalle_venta
select *from inventarios
select *from Productos
select *from Proveedores