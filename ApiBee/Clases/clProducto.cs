using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clProducto
    {

        private int idProduto;
        private string Nombre;
        private decimal Cantidad;
        private decimal PrecioUnitario;
        private string UnidadP;
        private string FormatoP;

        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public decimal Cantidad1 { get => Cantidad; set => Cantidad = value; }
        public decimal PrecioUnitario1 { get => PrecioUnitario; set => PrecioUnitario = value; }
        public string UnidadP1 { get => UnidadP; set => UnidadP = value; }
        public string FormatoP1 { get => FormatoP; set => FormatoP = value; }
        public int IdProduto { get => idProduto; set => idProduto = value; }
        public int stock { get; set; }
        public int stockID { get; set; }
        public DateTime fechaStock { get; set; }

        private static bool _esquemaStockVerificado = false;

        public static void AsegurarHistorialVentasStock()
        {
            if (_esquemaStockVerificado) return;

            try
            {
                using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
                {
                    con.Open();

                    using (SqlCommand cmdCol = new SqlCommand(
                        "IF COL_LENGTH('STOCK', 'ID_VENTA') IS NULL ALTER TABLE STOCK ADD ID_VENTA INT NULL;", con))
                    {
                        cmdCol.ExecuteNonQuery();
                    }

                    string sqlTrigger = @"
CREATE OR ALTER TRIGGER TR_QuitarStock
ON VENTADETALLE
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK, ID_VENTA)
    SELECT base.ULTIMO + ROW_NUMBER() OVER (ORDER BY i.ID_VENTA, i.ID_RENGLON),
           i.ID_PRODUCTO,
           DATEADD(MILLISECOND, DATEDIFF(MILLISECOND, CAST(GETDATE() AS DATE), GETDATE()), CAST(ISNULL(v.FECHA, CAST(GETDATE() AS DATE)) AS DATETIME)),
           -i.UNIDADES_VENDIDAS,
           i.ID_VENTA
    FROM inserted i
    LEFT JOIN VENTA v ON v.ID_VENTA = i.ID_VENTA
    CROSS JOIN (SELECT ISNULL(MAX(ID_STOCK), 0) AS ULTIMO
                FROM STOCK WITH (UPDLOCK, HOLDLOCK)) AS base;
END";
                    using (SqlCommand cmdTr = new SqlCommand(sqlTrigger, con))
                    {
                        cmdTr.ExecuteNonQuery();
                    }

                    string sqlBackfill = @"
;WITH VentasPorRenglon AS (
    SELECT vd.ID_VENTA,
           vd.ID_RENGLON,
           vd.ID_PRODUCTO,
           vd.UNIDADES_VENDIDAS,
           v.FECHA,
           ROW_NUMBER() OVER (PARTITION BY vd.ID_PRODUCTO, vd.UNIDADES_VENDIDAS ORDER BY vd.ID_VENTA, vd.ID_RENGLON) AS rn
    FROM VENTADETALLE vd
    JOIN VENTA v ON v.ID_VENTA = vd.ID_VENTA
),
StockVentasExistente AS (
    SELECT s.ID_STOCK,
           s.ID_PRODUCTO,
           -s.STOCK AS UNIDADES,
           s.ID_VENTA,
           ROW_NUMBER() OVER (
               PARTITION BY s.ID_PRODUCTO, -s.STOCK
               ORDER BY CASE WHEN s.ID_VENTA IS NOT NULL THEN 0
                             WHEN CAST(s.FECHA_MOVMIENTO AS TIME) <> '00:00:00' THEN 1
                             ELSE 2 END,
                        s.ID_STOCK
           ) AS rn
    FROM STOCK s
    WHERE s.STOCK < 0
      AND (s.ID_VENTA IS NOT NULL OR CAST(s.FECHA_MOVMIENTO AS TIME) <> '00:00:00')
)
UPDATE s
   SET s.ID_VENTA = vpr.ID_VENTA
FROM STOCK s
JOIN StockVentasExistente sve ON sve.ID_STOCK = s.ID_STOCK
JOIN VentasPorRenglon vpr ON vpr.ID_PRODUCTO = sve.ID_PRODUCTO
                         AND vpr.UNIDADES_VENDIDAS = sve.UNIDADES
                         AND vpr.rn = sve.rn
WHERE s.ID_VENTA IS NULL;";
                    using (SqlCommand cmdBf = new SqlCommand(sqlBackfill, con))
                    {
                        cmdBf.ExecuteNonQuery();
                    }

                    // 4. Trigger en VENTA para devolver/redescontar stock al cancelar (ACTIVO=0) o reactivar (ACTIVO=1)
                    string sqlTriggerEstadoVenta = @"
CREATE OR ALTER TRIGGER TR_EstadoVentaStock
ON VENTA
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(ACTIVO)
        RETURN;

    -- Caso 1: Venta cancelada/inhabilitada (ACTIVO pasa de 1 a 0) -> Devuelve stock (+)
    -- Caso 2: Venta reactivada/habilitada (ACTIVO pasa de 0 a 1) -> Redescuenta stock (-)
    INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK, ID_VENTA)
    SELECT base.ULTIMO + ROW_NUMBER() OVER (ORDER BY i.ID_VENTA, vd.ID_RENGLON),
           vd.ID_PRODUCTO,
           GETDATE(),
           CASE WHEN i.ACTIVO = 0 THEN vd.UNIDADES_VENDIDAS ELSE -vd.UNIDADES_VENDIDAS END,
           i.ID_VENTA
    FROM inserted i
    JOIN deleted d ON d.ID_VENTA = i.ID_VENTA
    JOIN VENTADETALLE vd ON vd.ID_VENTA = i.ID_VENTA
    CROSS JOIN (SELECT ISNULL(MAX(ID_STOCK), 0) AS ULTIMO
                FROM STOCK WITH (UPDLOCK, HOLDLOCK)) AS base
    WHERE i.ACTIVO <> d.ACTIVO;
END";
                    using (SqlCommand cmdTrVenta = new SqlCommand(sqlTriggerEstadoVenta, con))
                    {
                        cmdTrVenta.ExecuteNonQuery();
                    }

                    // 5. Si ya existían ventas inhabilitadas (ACTIVO = 0) sin su devolución de stock, registrarla una sola vez
                    string sqlBackfillCanceladas = @"
INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK, ID_VENTA)
SELECT base.ULTIMO + ROW_NUMBER() OVER (ORDER BY vd.ID_VENTA, vd.ID_RENGLON),
       vd.ID_PRODUCTO,
       CAST(GETDATE() AS DATE),
       vd.UNIDADES_VENDIDAS,
       vd.ID_VENTA
FROM VENTADETALLE vd
JOIN VENTA v ON v.ID_VENTA = vd.ID_VENTA
CROSS JOIN (SELECT ISNULL(MAX(ID_STOCK), 0) AS ULTIMO
            FROM STOCK WITH (UPDLOCK, HOLDLOCK)) AS base
WHERE v.ACTIVO = 0
  AND ISNULL((SELECT SUM(sx.STOCK)
              FROM STOCK sx
              WHERE sx.ID_VENTA = vd.ID_VENTA
                AND sx.ID_PRODUCTO = vd.ID_PRODUCTO), 0) < 0;";
                    using (SqlCommand cmdBfCancel = new SqlCommand(sqlBackfillCanceladas, con))
                    {
                        cmdBfCancel.ExecuteNonQuery();
                    }

                    _esquemaStockVerificado = true;
                }
            }
            catch (Exception ex)
            {
                clLog.Error(ex);
            }
        }

        public clProducto()
        {

        }



        public DataTable cargarProducto() //para verproducto
        {

            DataTable dtp = new DataTable();
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            {
                string query = "select id_producto,nombre,precio_unitario from producto";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dtp);
            }
            return dtp;
        }

        public DataTable cargarPre() //CARGA LA PRESENTACIÓN
        {
            SqlDataAdapter da = new SqlDataAdapter("select ID_PRESENTACION, FORMATO, UNIDAD from PRESENTACION", Clases.clConexion.conexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public string selectProducto()
        {
            return "select * from vtaStockProducto where ";
        }

        public string selectProducto1()
        {
            return "select p.ID_PRODUCTO," +
                "p.NOMBRE," +
                "p.CANTIDAD," +
                "p.PRECIO_UNITARIO," +
                "p.UNIDADP," +
                "p.FORMATOP," +
                "SUM(s.STOCK) as STOCK " +
                "from STOCK s right join PRODUCTO p on s.ID_PRODUCTO = p.ID_PRODUCTO WHERE ";
        }
        public string agruparConsulta()
        {
            return "group by p.ID_PRODUCTO, p.NOMBRE, p.CANTIDAD, p.PRECIO_UNITARIO, p.UNIDADP, p.FORMATOP ";
        }

    }
}
