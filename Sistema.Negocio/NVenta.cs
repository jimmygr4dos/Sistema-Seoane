using Sistema.Datos;
using Sistema.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Negocio
{
    public class NVenta
    {
        public static DataTable Listar()
        {
            DVenta Datos = new DVenta();
            return Datos.Listar();
        }
        public static DataTable Buscar(string Valor)
        {
            DVenta Datos = new DVenta();
            return Datos.Buscar(Valor);
        }
        public static DataTable ListarDetalle(int Id)
        {
            DVenta Datos = new DVenta();
            return Datos.ListarDetalle(Id);
        }
        public static string Insertar(
            int IdCliente, int IdUsuario, string TipoComprobante,
            string SerieComprobante, string NumComprobante,
            decimal Impuesto, decimal Total, DataTable Detalle
            )
        {
            DVenta Datos = new DVenta(); // Capa Datos
            Venta Objeto = new Venta(); // Capa Entidades
            Objeto.IdUsuario = IdUsuario;
            Objeto.IdCliente = IdCliente;
            Objeto.TipoComprobante = TipoComprobante;
            Objeto.SerieComprobante = SerieComprobante;
            Objeto.NumComprobante = NumComprobante;
            Objeto.Impuesto = Impuesto;
            Objeto.Total = Total;
            Objeto.Detalle = Detalle;
            return Datos.Insertar(Objeto);
        }
        public static string Anular(int IdVenta)
        {
            DVenta Datos = new DVenta();
            return Datos.Anular(IdVenta);
        }
    }
}
