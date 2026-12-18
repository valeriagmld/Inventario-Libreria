using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Sistema_Inventario
{
    public class DatabaseManager
    {
        private string connectionString = "Server=VALESITA\\SQLEXPRESS;Database=LibreriaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public bool ValidateUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM usuarios WHERE username=@user AND password_hash=@pass";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        public int GetUserId(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT id_usuario FROM usuarios WHERE username=@user";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        public bool InsertUser(string username, string password, string nombre)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO usuarios (username, password_hash, nombre_completo) VALUES (@user, @pass, @nombre)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR SQL: " + ex.Message);
                return false;
            }
        }
        public (int Id, string Nombre, decimal Precio)? GetLibroByCodigo(string codigo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT id_libro, nombre, precio_venta FROM libros WHERE codigo=@codigo";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return (
                        Convert.ToInt32(reader["id_libro"]),
                        reader["nombre"].ToString(),
                        Convert.ToDecimal(reader["precio_venta"])
                    );
                }

                return null;
            }
        }

        public void ReducirStock(int idLibro, int cantidad)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE libros SET stock = stock - @cant WHERE id_libro=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cant", cantidad);
                cmd.Parameters.AddWithValue("@id", idLibro);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int CrearVenta(int idUsuario, decimal total)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO ventas (id_usuario, total) OUTPUT INSERTED.id_venta VALUES (@user, @total)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", idUsuario);
                cmd.Parameters.AddWithValue("@total", total);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void InsertDetalleVenta(int idVenta, int idLibro, int cantidad, decimal precio)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO detalle_ventas 
                        (id_venta, id_libro, cantidad, precio_unitario, subtotal)
                        VALUES (@venta, @libro, @cant, @precio, @sub)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@venta", idVenta);
                cmd.Parameters.AddWithValue("@libro", idLibro);
                cmd.Parameters.AddWithValue("@cant", cantidad);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@sub", cantidad * precio);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool InsertProveedor(string nombre, string empresa, string telefono, string correo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO proveedores 
                        (nombre, empresa, telefono, correo)
                        VALUES (@nombre, @empresa, @telefono, @correo)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@empresa", empresa);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@correo", correo);

                conn.Open();
                int filas = cmd.ExecuteNonQuery();

                return filas > 0;
            }
        }

        public List<VentaView> GetVentas()
        {
            List<VentaView> lista = new List<VentaView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT v.id_venta, u.username, u.nombre_completo, v.fecha_venta, v.total
                         FROM ventas v
                         INNER JOIN usuarios u ON v.id_usuario = u.id_usuario
                         ORDER BY v.fecha_venta DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new VentaView
                    {
                        IdVenta = Convert.ToInt32(reader["id_venta"]),
                        Usuario = reader["username"].ToString(),
                        Nombre= reader["nombre_completo"].ToString(),
                        Fecha = Convert.ToDateTime(reader["fecha_venta"]),
                        Total = Convert.ToDecimal(reader["total"])
                    });
                }
            }

            return lista;
        }
        public List<DetalleVentaView> GetDetalleVenta(int idVenta)
        {
            List<DetalleVentaView> lista = new List<DetalleVentaView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT l.nombre AS Producto,
                                d.cantidad,
                                d.precio_unitario,
                                d.subtotal
                         FROM detalle_ventas d
                         INNER JOIN libros l ON d.id_libro = l.id_libro
                         WHERE d.id_venta = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idVenta);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new DetalleVentaView
                    {
                        Producto = reader["Producto"].ToString(),
                        Cantidad = Convert.ToInt32(reader["cantidad"]),
                        Precio = Convert.ToDecimal(reader["precio_unitario"]),
                        Subtotal = Convert.ToDecimal(reader["subtotal"])
                    });
                }
            }

            return lista;
        }

        public decimal GetTotalVenta(int idVenta)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT total FROM ventas WHERE id_venta = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idVenta);

                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public List<LibroView> GetLibros()
        {

            
            List<LibroView> lista = new List<LibroView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT id_libro, codigo, nombre, precio_venta, stock FROM libros";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new LibroView
                    {
                        Id = Convert.ToInt32(reader["id_libro"]),
                        Codigo = reader["codigo"].ToString(),
                        Nombre = reader["nombre"].ToString(),
                        Precio = Convert.ToDecimal(reader["precio_venta"]),
                        Stock = Convert.ToInt32(reader["stock"])
                    });
                }
            }

            return lista;
        }

        public bool InsertLibro(string codigo, string nombre, decimal precio, int stock)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO libros (codigo, nombre, precio_venta, stock)
                         VALUES (@codigo, @nombre, @precio, @stock)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@precio", precio);
                cmd.Parameters.AddWithValue("@stock", stock);

                conn.Open();
                int filas = cmd.ExecuteNonQuery();

                return filas > 0;
            }
        }

        public bool InsertCliente(string nombre, string telefono, string correo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO clientes (nombre, telefono, correo)
                         VALUES (@nombre, @telefono, @correo)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@correo", correo);

                conn.Open();
                int filas = cmd.ExecuteNonQuery();

                return filas > 0;
            }
        }

        public List<ProveedorView> GetProveedores()
        {
            List<ProveedorView> lista = new List<ProveedorView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT id_proveedor, nombre, empresa FROM proveedores";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new ProveedorView
                    {
                        Id = Convert.ToInt32(reader["id_proveedor"]),
                        Nombre = reader["nombre"].ToString(),
                        Empresa = reader["empresa"].ToString()
                    });
                }
            }

            return lista;
        }

        public bool InsertCompra(int idProveedor, string nombreLibro, int cantidad, decimal precio)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    int idLibro;

                    string queryBuscar = "SELECT id_libro FROM libros WHERE nombre = @nombre";
                    SqlCommand cmdBuscar = new SqlCommand(queryBuscar, conn, tx);
                    cmdBuscar.Parameters.AddWithValue("@nombre", nombreLibro);

                    object result = cmdBuscar.ExecuteScalar();

                    if (result != null)
                    {
                        idLibro = Convert.ToInt32(result);

                        string updateStock = "UPDATE libros SET stock = stock + @cantidad WHERE id_libro = @id";
                        SqlCommand cmdUpdate = new SqlCommand(updateStock, conn, tx);
                        cmdUpdate.Parameters.AddWithValue("@cantidad", cantidad);
                        cmdUpdate.Parameters.AddWithValue("@id", idLibro);
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        string insertLibro = @"INSERT INTO libros (codigo, nombre, precio_venta, stock)
                                       VALUES (@codigo, @nombre, @precio, @stock);
                                       SELECT SCOPE_IDENTITY();";

                        SqlCommand cmdInsertLibro = new SqlCommand(insertLibro, conn, tx);

                        cmdInsertLibro.Parameters.AddWithValue("@codigo", Guid.NewGuid().ToString().Substring(0, 5));
                        cmdInsertLibro.Parameters.AddWithValue("@nombre", nombreLibro);
                        cmdInsertLibro.Parameters.AddWithValue("@precio", precio * 1.3m); 
                        cmdInsertLibro.Parameters.AddWithValue("@stock", cantidad);

                        idLibro = Convert.ToInt32(cmdInsertLibro.ExecuteScalar());
                    }
                    decimal total = cantidad * precio;

                    string insertCompra = @"INSERT INTO compras (id_proveedor, total)
                                   VALUES (@prov, @total);
                                   SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdCompra = new SqlCommand(insertCompra, conn, tx);
                    cmdCompra.Parameters.AddWithValue("@prov", idProveedor);
                    cmdCompra.Parameters.AddWithValue("@total", total);

                    int idCompra = Convert.ToInt32(cmdCompra.ExecuteScalar());
                    string insertDetalle = @"INSERT INTO detalle_compras 
                                   (id_compra, id_libro, cantidad, precio_compra, subtotal)
                                   VALUES (@compra, @libro, @cant, @precio, @sub)";

                    SqlCommand cmdDetalle = new SqlCommand(insertDetalle, conn, tx);
                    cmdDetalle.Parameters.AddWithValue("@compra", idCompra);
                    cmdDetalle.Parameters.AddWithValue("@libro", idLibro);
                    cmdDetalle.Parameters.AddWithValue("@cant", cantidad);
                    cmdDetalle.Parameters.AddWithValue("@precio", precio);
                    cmdDetalle.Parameters.AddWithValue("@sub", total);

                    cmdDetalle.ExecuteNonQuery();

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    return false;
                }
            }
        }
        public int TotalLibros()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(SUM(stock),0) FROM libros";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public decimal VentasHoy()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ISNULL(SUM(total),0) 
                         FROM ventas 
                         WHERE CAST(fecha_venta AS DATE) = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public int StockBajo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM libros WHERE stock <= 5";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public List<string> ActividadReciente()
        {
            List<string> lista = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT TOP 5 'Venta realizada - $' + CAST(total AS VARCHAR)
                         FROM ventas
                         ORDER BY fecha_venta DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(reader[0].ToString());
                }
            }

            return lista;
        }
        public List<Proveedor_Lista> GetProveedoresFull()
        {
            List<Proveedor_Lista> lista = new List<Proveedor_Lista>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM proveedores";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Proveedor_Lista
                    {
                        Id = Convert.ToInt32(reader["id_proveedor"]),
                        Nombre = reader["nombre"].ToString(),
                        Empresa = reader["empresa"].ToString(),
                        Telefono = reader["telefono"].ToString(),
                        Correo = reader["correo"].ToString()
                    });
                }
            }

            return lista;
        }
        public List<ClienteView> GetClientes()
        {
            List<ClienteView> lista = new List<ClienteView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT id_cliente, nombre, telefono, correo FROM clientes";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new ClienteView
                    {
                        Id = Convert.ToInt32(reader["id_cliente"]),
                        Nombre = reader["nombre"].ToString(),
                        Telefono = reader["telefono"].ToString(),
                        Correo = reader["correo"].ToString()
                    });
                }
            }

            return lista;
        }
        public List<CompraView> GetCompras()
        {
            List<CompraView> lista = new List<CompraView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.id_compra,
                                p.nombre AS proveedor, c.fecha, c.total
                         FROM compras c
                         INNER JOIN proveedores p ON c.id_proveedor = p.id_proveedor
                         ORDER BY c.fecha DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new CompraView
                    {
                        Id = Convert.ToInt32(reader["id_compra"]),
                        Proveedor = reader["proveedor"].ToString(),
                        Fecha = Convert.ToDateTime(reader["fecha"]),
                        Total = Convert.ToDecimal(reader["total"])
                    });
                }
            }

            return lista;
        }
        public List<DetalleCompraView> GetDetalleCompra(int idCompra)
        {
            List<DetalleCompraView> lista = new List<DetalleCompraView>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT l.nombre,
                                d.cantidad,
                                d.precio_compra,
                                d.subtotal
                         FROM detalle_compras d
                         INNER JOIN libros l ON d.id_libro = l.id_libro
                         WHERE d.id_compra = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idCompra);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new DetalleCompraView
                    {
                        Libro = reader["nombre"].ToString(),
                        Cantidad = Convert.ToInt32(reader["cantidad"]),
                        Precio = Convert.ToDecimal(reader["precio_compra"]),
                        Subtotal = Convert.ToDecimal(reader["subtotal"])
                    });
                }
            }

            return lista;
        }
        public LibroView BuscarLibroPorCodigo(string codigo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM libros WHERE codigo = @codigo";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new LibroView
                    {
                        Id = Convert.ToInt32(reader["id_libro"]),
                        Codigo = reader["codigo"].ToString(),
                        Nombre = reader["nombre"].ToString(),
                        Precio = Convert.ToDecimal(reader["precio_venta"]),
                        Stock = Convert.ToInt32(reader["stock"])
                    };
                }
            }

            return null;
        }
        public int TotalClientes()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM clientes";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public int TotalProveedores()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM proveedores";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public decimal VentasTotales()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(SUM(total),0) FROM ventas";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal ComprasTotales()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(SUM(total),0) FROM compras";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
    }
}
