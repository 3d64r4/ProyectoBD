//namespace ProyectoBD
//{
//    // Con esta clase se obtiene la cadena de conexión a la base de datos
//    public static class Conexion
//    {
//        public static string ObtenerCadena()
//        {
//            // genera la ruta a la BD en la carpeta appdata del usuario

//            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ProyectoBD";
//            string rutaBD = carpeta + "\\Productos.mdf";

//            // Si no existe se crea

//            if (!File.Exists(rutaBD))
//            {
//                Directory.CreateDirectory(carpeta);
//                File.Copy(Application.StartupPath + "\\Productos.mdf", rutaBD);
//            }

//            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + rutaBD + ";Integrated Security=True";
//        }
//    }
//}

    using System.Data.SqlClient;

namespace ProyectoBD
{
    // Clase para la conexion y para preparar la base de datos
    public static class Conexion
    {
        // Cadena de conexion a la base del sistema
        public static string ObtenerCadena()
        {
            return @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=SistemaVentas;Integrated Security=True;Connect Timeout=60";
        }

        // Crea la base de datos, las tablas y los datos iniciales si no existen
        public static void PrepararBaseDatos()
        {
            // 1. Crear la base de datos (conectandose a master, la base principal de SQL Server)
            string cadenaMaster = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=60";
            using (SqlConnection conexion = new SqlConnection(cadenaMaster))
            {
                SqlCommand comando = new SqlCommand("IF DB_ID('SistemaVentas') IS NULL CREATE DATABASE SistemaVentas", conexion);
                conexion.Open();
                comando.ExecuteNonQuery();
            }

            // 2. Crear las tablas que falten y llenarlas con datos iniciales
            string sql = @"
                IF OBJECT_ID('usuarios') IS NULL
                BEGIN
                    CREATE TABLE usuarios (
                        idusuario  INT IDENTITY(1,1) PRIMARY KEY,
                        usuario    NVARCHAR(50) NOT NULL UNIQUE,
                        contrasena NVARCHAR(50) NOT NULL
                    );
                    INSERT INTO usuarios (usuario, contrasena) VALUES (N'admin', N'root');
                END

                IF OBJECT_ID('clientes') IS NULL
                BEGIN
                    CREATE TABLE clientes (
                        idcliente INT IDENTITY(1,1) PRIMARY KEY,
                        nombre    NVARCHAR(100) NOT NULL,
                        domicilio NVARCHAR(200) NULL,
                        telefono  NVARCHAR(20)  NULL,
                        correo    NVARCHAR(100) NULL
                    );
                    INSERT INTO clientes (nombre, domicilio, telefono, correo) VALUES
                        (N'Juan Pérez López',        N'Calle Reforma 123, Col. Centro',    N'6621234567', N'juan.perez@ejemplo.com'),
                        (N'María García Ruiz',       N'Blvd. Kino 456, Col. Pitic',        N'6622345678', N'maria.garcia@ejemplo.com'),
                        (N'Carlos Hernández Soto',   N'Av. Rosales 789, Col. Centenario',  N'6623456789', N'carlos.hernandez@ejemplo.com'),
                        (N'Ana Martínez Valenzuela', N'Calle Yáñez 321, Col. San Benito',  N'6624567890', N'ana.martinez@ejemplo.com');
                END

                IF OBJECT_ID('productos') IS NULL
                BEGIN
                    CREATE TABLE productos (
                        idproducto  INT IDENTITY(1,1) PRIMARY KEY,
                        producto    NVARCHAR(100) NOT NULL,
                        descripcion NVARCHAR(255) NULL,
                        cantidad    INT           NOT NULL,
                        precio      DECIMAL(10,2) NOT NULL
                    );
                    INSERT INTO productos (producto, descripcion, cantidad, precio) VALUES
                        (N'Teclado',    N'Teclado mecánico USB',       18,  899.00),
                        (N'Mouse',      N'Mouse inalámbrico 2.4 GHz',  32,  349.50),
                        (N'Monitor',    N'Monitor LED 24 pulgadas',     9, 3299.99),
                        (N'Audífonos',  N'Audífonos con micrófono',    23,  599.00);
                END

                IF OBJECT_ID('ventas') IS NULL
                BEGIN
                    CREATE TABLE ventas (
                        idventa    INT IDENTITY(1,1) PRIMARY KEY,
                        fecha      DATE          NOT NULL,
                        idcliente  INT           NOT NULL REFERENCES clientes(idcliente),
                        idproducto INT           NOT NULL REFERENCES productos(idproducto),
                        cantidad   INT           NOT NULL,
                        precio     DECIMAL(10,2) NOT NULL,
                        total      DECIMAL(10,2) NOT NULL
                    );
                    INSERT INTO ventas (fecha, idcliente, idproducto, cantidad, precio, total) VALUES
                        ('20261103', 1, 1, 2,  899.00, 1798.00),
                        ('20261110', 2, 2, 3,  349.50, 1048.50),
                        ('20261117', 3, 3, 1, 3299.99, 3299.99),
                        ('20261124', 4, 4, 2,  599.00, 1198.00);
                END";

            using (SqlConnection conexion = new SqlConnection(ObtenerCadena()))
            {
                SqlCommand comando = new SqlCommand(sql, conexion);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
}