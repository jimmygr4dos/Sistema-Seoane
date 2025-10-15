using Sistema.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.presentacion.Formularios
{
    public partial class frmIngreso : Form
    {
        public DataTable dtDetalle = new DataTable(); //Tabla para almacenar detalles de ingreso
        public frmIngreso()
        {
            InitializeComponent();
        }
        private void Formato()
        {
            //Oculta las columnas innecesarias
            dgvListado.Columns[0].Visible = false; //Seleccionar
            dgvListado.Columns[0].HeaderText = "SELECCIONAR"; //Seleccionar
            dgvListado.Columns[1].Visible = false; //IdIngreso
            dgvListado.Columns[2].Visible = false; //IdUsuario

            dgvListado.Columns[3].Width = 150; 
            dgvListado.Columns[3].HeaderText = "USUARIO";
            dgvListado.Columns[4].Width = 150; 
            dgvListado.Columns[4].HeaderText = "PROVEEDOR";
            dgvListado.Columns[5].Width = 100; 
            dgvListado.Columns[5].HeaderText = "TIPO COMPROBANTE";
            dgvListado.Columns[6].Width = 70; 
            dgvListado.Columns[6].HeaderText = "SERIE";
            dgvListado.Columns[7].Width = 70; 
            dgvListado.Columns[7].HeaderText = "NUMERO";
            dgvListado.Columns[8].Width = 60;
            dgvListado.Columns[8].HeaderText = "FECHA";
            dgvListado.Columns[9].Width = 100;
            dgvListado.Columns[9].HeaderText = "IMPUESTO";
            dgvListado.Columns[10].Width = 100;
            dgvListado.Columns[10].HeaderText = "TOTAL";
            dgvListado.Columns[11].Width = 100;
            dgvListado.Columns[11].HeaderText = "ESTADO";
         

        }

        private void FormatoArticulo()
        {
            dgvArticulo.Columns[0].Visible = false; //IdArticulo
            dgvArticulo.Columns[1].Visible = false; //IdCategoria
            dgvArticulo.Columns[2].Width = 100;
            dgvArticulo.Columns[2].HeaderText = "CATEGORIA";
            dgvArticulo.Columns[3].Width = 100;
            dgvArticulo.Columns[3].HeaderText = "CODIGO";
            dgvArticulo.Columns[4].Width = 150;
            dgvArticulo.Columns[4].HeaderText = "NOMBRE";
            dgvArticulo.Columns[5].Width = 100;
            dgvArticulo.Columns[5].HeaderText = "PRECIO VENTA";
            dgvArticulo.Columns[6].Width = 60;
            dgvArticulo.Columns[6].HeaderText = "STOCK";
            dgvArticulo.Columns[7].Width = 200;
            dgvArticulo.Columns[7].HeaderText = "DESCRIPCION";
            dgvArticulo.Columns[8].Visible = false;
            dgvArticulo.Columns[9].Width = 70;
            dgvArticulo.Columns[9].HeaderText = "ESTADO";

        }
        private void FormatoMostrar()
        {
            dgvDetalleIngreso.Columns[0].Visible = false; //IdDetalleIngreso
            dgvDetalleIngreso.Columns[1].Width = 70;
            dgvDetalleIngreso.Columns[1].HeaderText = "CODIGO";
            dgvDetalleIngreso.Columns[2].Width = 250;
            dgvDetalleIngreso.Columns[2].HeaderText = "ARTICULO";
            dgvDetalleIngreso.Columns[3].Width = 80;
            dgvDetalleIngreso.Columns[3].HeaderText = "CANTIDAD";
            dgvDetalleIngreso.Columns[4].Width = 80;
            dgvDetalleIngreso.Columns[4].HeaderText = "PRECIO";
            dgvDetalleIngreso.Columns[5].Width = 80;
            dgvDetalleIngreso.Columns[5].HeaderText = "IMPORTE";
        }
        private void ResaltarAnulado()
        {
            foreach (DataGridViewRow row in dgvListado.Rows)
            {
                string estado = Convert.ToString(row.Cells["ESTADO"].Value);
                if (estado.Equals("ANULADO"))
                {
                    row.DefaultCellStyle.BackColor = Color.Red; // Fila color Rojo
                    row.DefaultCellStyle.ForeColor = Color.White; // Letra color Blanco
                }
            }
   
        }
        private void Listar()
        {
            try
            {
                //Carga los datos en la grilla
                dgvListado.DataSource = NIngreso.Listar();
                //Formatea la grilla
                this.Formato();
                // Cuenta los registros y muestra en lblTotal
                lblTotal.Text = "Cantidad de Registros :" +
                dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void Buscar()
        {
            try
            {
                //Carga los datos en la grilla
                dgvListado.DataSource = NIngreso.Buscar(txtBuscar.Text);
                //Formatea la grilla
                this.Formato();
                // Cuenta los registros y muestra en lblTotal
                lblTotal.Text = "Cantidad de Registros :" +
                dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void MensajeError(string Mensaje)
        {
            MessageBox.Show(
                Mensaje, "Sistema de Ventas Seoane",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
                );
        }
        private void MensajeOk(string Mensaje)
        {
            MessageBox.Show(
                Mensaje, "Sistema de Ventas Seoane",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
        }
        
        private void Limpiar()
        {
            txtBuscar.Clear(); //Limpia el textbox buscar
            txtId.Clear();
            txtCodigo.Clear();
            txtIdProveedor.Clear();
            txtNombreProveedor.Clear();
            txtSerieComprobante.Clear();
            txtNumeroComprobante.Clear();
            dtDetalle.Clear(); //Limpia la tabla temporal
            txtSubTotal.Text = "0.00";
            txtImpuesto.Text = "0.00";
            txtTotal.Text = "0.00";
            errorIcono.Clear(); //Limpia los iconos de error
            dgvListado.Columns[0].Visible = false; //Seleccionar

            chkSeleccionar.Checked = false; //Desmarca el checkbox
            btnInsertar.Visible = true; //Boton Insertar

        }

        private void CrearTabla()
        {
            //Crea una nueva tabla para almacenar los detalles del ingreso
            //Genero las columnas de la tabla
            this.dtDetalle.Columns.Add("idarticulo", System.Type.GetType("System.Int32")); 
            this.dtDetalle.Columns.Add("codigo", System.Type.GetType("System.String"));
            this.dtDetalle.Columns.Add("articulo", System.Type.GetType("System.String"));
            this.dtDetalle.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
            this.dtDetalle.Columns.Add("precio", System.Type.GetType("System.Decimal"));
            this.dtDetalle.Columns.Add("importe", System.Type.GetType("System.Decimal"));

            dgvDetalle.DataSource = this.dtDetalle; //Asigna la tabla al DataGridView

            //Formatea el DataGridView
            dgvDetalle.Columns[0].Visible = false; //Oculta la columna idarticulo
            dgvDetalle.Columns[1].Width = 100; //Ancho de la columna codigo
            dgvDetalle.Columns[1].HeaderText = "CODIGO"; //Titulo de la columna codigo
            dgvDetalle.Columns[2].Width = 250; //Ancho de la columna articulo
            dgvDetalle.Columns[2].HeaderText = "ARTICULO"; //Titulo de la columna articulo
            dgvDetalle.Columns[3].Width = 80; //Ancho de la columna cantidad
            dgvDetalle.Columns[3].HeaderText = "CANTIDAD"; //Titulo de la columna cantidad
            dgvDetalle.Columns[4].Width = 80; //Ancho de la columna precio
            dgvDetalle.Columns[4].HeaderText = "PRECIO"; //Titulo de la columna precio
            dgvDetalle.Columns[5].Width = 80; //Ancho de la columna importe
            dgvDetalle.Columns[5].HeaderText = "IMPORTE"; //Titulo de la columna importe

            // Columnas de solo lectura
            dgvDetalle.Columns[1].ReadOnly = true; //Columna codigo
            dgvDetalle.Columns[2].ReadOnly = true; //Columna articulo
            dgvDetalle.Columns[5].ReadOnly = true; //Columna importe
        }
        private void frmIngreso_Load(object sender, EventArgs e)
        {
            this.Listar(); //Llama al metodo Listar al cargar el formulario
            this.CrearTabla(); //Llama al metodo CrearTabla al cargar el formulario
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar(); //Llama al metodo Buscar al hacer clic en el boton Buscar
        }

        private void btnBuscarProveedor_Click(object sender, EventArgs e)
        {
            //Nueva instancia del formulario de proveedor
            frmVista_Proveedor vista = new frmVista_Proveedor();
            vista.ShowDialog(); //Muestra el formulario de proveedor como dialogo
            txtIdProveedor.Text = Variables.IdProveedor.ToString();
            txtNombreProveedor.Text = Variables.NombreProveedor;
        }
        private void CalcularTotales()
        {
            decimal Total = 0;
            decimal Subtotal = 0;
            //Preguntar si hay filas en el DtDetalle
            if (dtDetalle.Rows.Count == 0)
            {
                Total = 0;
              
            }
            else
            {
                //Recorrer el DtDetalle y tiene al menos 1 fila
                foreach (DataRow FilaTemp in dtDetalle.Rows)
                {
                    //Total es un acumulador +
                    Total = Total + Convert.ToDecimal(FilaTemp["importe"]);
                }
            }
                
            Subtotal = Total / (1 + Convert.ToDecimal(txtIgv.Text));
            txtTotal.Text = Total.ToString("#0.00#"); //Formato 125.00
            txtSubTotal.Text = Subtotal.ToString("#0.00#");
            txtImpuesto.Text = (Total - Subtotal).ToString("#0.00#");
        }

        private void AgregarDetalle(
            int IdArticulo,
            string Codigo,
            string Nombre,
            decimal Precio
            )
        {
            //Declaro una variable booleana para verificar si el articulo ya existe en el detalle
            bool Agregar = true;
            //Recorre todas las filas del detalle buscando el articulo
            foreach (DataRow FilaTemp in dtDetalle.Rows)
            {
                //Si el articulo ya existe en el detalle
                if (Convert.ToInt32(FilaTemp["idarticulo"]) == IdArticulo)
                {
                    Agregar = false; //No se agrega el articulo
                    this.MensajeError("El articulo ya fue agregado al detalle");
                }
            }
            if (Agregar) // Agregar TRUE
            {
                DataRow Fila = dtDetalle.NewRow(); //Crea una nueva fila
                Fila["idarticulo"] = IdArticulo;
                Fila["codigo"] = Codigo;
                Fila["articulo"] = Nombre;
                Fila["cantidad"] = 1;
                Fila["precio"] = Precio;
                Fila["importe"] = Precio;
                this.dtDetalle.Rows.Add(Fila); //Agrega la fila a la tabla
                this.CalcularTotales(); //Actualiza los totales
            }
            
        }
        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            try 
            {
                //Presiona la tecla Enter
                if(e.KeyCode == Keys.Enter)
                {
                    DataTable tabla = new DataTable();
                    tabla = NArticulo.BuscarCodigo(txtCodigo.Text.Trim());
                    if(tabla.Rows.Count <= 0)
                    {
                        MensajeError("No existe el articulo con ese codigo");
                    }
                    else
                    { 
                        this.AgregarDetalle(
                            Convert.ToInt32(tabla.Rows[0][0]), //IdArticulo 
                            Convert.ToString(tabla.Rows[0][1]), //Codigo
                            Convert.ToString(tabla.Rows[0][2]), //Nombre
                            Convert.ToDecimal(tabla.Rows[0][3])  //PrecioVenta
                            );
                    }
                    txtCodigo.Clear();
                    txtCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void btnBuscarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = true; //Muestra el panel de articulo
        }

        private void btnCerrarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = false; //Oculta el panel de articulo
        }

        private void btnBusquedaArticulo_Click(object sender, EventArgs e)
        {
            try
            {
                dgvArticulo.DataSource = NArticulo.Buscar(txtArticuloNombre.Text.Trim());
                this.FormatoArticulo();
            }
            catch(Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void dgvArticulo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int IdArticulo;
            string Codigo, Nombre;
            decimal Precio;
            IdArticulo = Convert.ToInt32(dgvArticulo.CurrentRow.Cells["ID"].Value);
            Codigo = Convert.ToString(dgvArticulo.CurrentRow.Cells["Codigo"].Value);
            Nombre = Convert.ToString(dgvArticulo.CurrentRow.Cells["Nombre"].Value);
            Precio = Convert.ToDecimal(dgvArticulo.CurrentRow.Cells["Precio_Venta"].Value);
            //Invoco a funcion AgregarDetalle
            //MensajeOk(IdArticulo + " - " + Codigo + " - " + Nombre + " - " + Precio);
            this.AgregarDetalle(IdArticulo, Codigo, Nombre, Precio);
            pnlArticulo.Visible = false; //Oculta el panel de articulo
            txtArticuloNombre.Clear();
        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //Cuando se termina de editar una celda
            DataRow Fila = (DataRow)dtDetalle.Rows[e.RowIndex];
            decimal Precio = Convert.ToDecimal(Fila["precio"]);
            int Cantidad = Convert.ToInt32(Fila["cantidad"]);
            Fila["importe"] = Precio * Cantidad; //Actualiza el importe
            this.CalcularTotales(); //Actualiza los totales
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvDetalle_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            this.CalcularTotales(); //Actualiza los totales
        }
        private bool ValidarTextoBlanco()
        {
            //Limpio todo los iconos de error
            errorIcono.Clear();
            //Verificar la validacion de textbox en blanco
            bool OK = true;

            if (txtIdProveedor.Text == String.Empty)
            {
                OK = false;
                errorIcono.SetError(txtIdProveedor, "Seleccione tipo de documento");
            }
            if (txtImpuesto.Text == String.Empty)
            {
                OK = false;
                errorIcono.SetError(txtImpuesto, "Ingrese un nombre");
            }
            if (txtNumeroComprobante.Text == String.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNumeroComprobante, "Ingrese numero de documento");
            }
            if (dtDetalle.Rows.Count==0)
            {
                OK = false;
                errorIcono.SetError(dgvDetalle, "Ingrese un stock");
            }
            
            return OK;
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (ValidarTextoBlanco()) //Esta funcion es de tipo BOOL por defecto devuelte TRUE
            {
                // MensajeOk("Verificacion Completa OK");
                //OK Validacion Exitosa!!
                try
                {
                    string Rpta = "";
                    Rpta = NIngreso.Insertar(
                        Convert.ToInt32(txtIdProveedor.Text), //IdProveedor
                        Variables.IdUsuario, //IdUsuario
                        cboComprobante.Text, //TipoComprobante
                        txtSerieComprobante.Text.Trim(), //SerieComprobante
                        txtNumeroComprobante.Text.Trim(), //NumComprobante
                        Convert.ToDecimal(txtImpuesto.Text.Trim()), //Impuesto
                        Convert.ToDecimal(txtTotal.Text.Trim()), //Total
                        dtDetalle //Tabla temporal de detalles de ingreso (articulo)
                        );

                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se inserto el registro de forma correcta");
                        //Guardamos la imagen - INICIO
                        //Guardamos la imagen - FIN
                        this.Limpiar();
                        //Actualizamos la grilla con los nuevos datos
                        this.Listar();
                    }
                    else
                    {
                        this.MensajeError(Rpta);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            else //Falso -> hay errores de validacion
            {
                MensajeError("Faltan datos");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarDetalle_Click(object sender, EventArgs e)
        {
            pnlDetalleIngreso.Visible = false; //Oculta el panel de detalle de ingreso
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Llamamos al origen de datos NIngreso.ListarDetalle
                dgvDetalleIngreso.DataSource = NIngreso.ListarDetalle(
                    Convert.ToInt32(dgvListado.CurrentRow.Cells["ID"].Value)
                    );
                this.FormatoMostrar(); //Formatea el DataGridView
                decimal Total, Subtotal, Impuesto;
                Impuesto = Convert.ToDecimal(dgvListado.CurrentRow.Cells["Impuesto"].Value);
                Total = Convert.ToDecimal(dgvListado.CurrentRow.Cells["Total"].Value);
                Subtotal = Total / (1 + Impuesto);
                txtDet_Impuesto.Text = Impuesto.ToString("#0.00#");
                txtDet_Subtotal.Text = Subtotal.ToString("#0.00#");
                txtDet_Total.Text = Total.ToString("#0.00#");
                pnlDetalleIngreso.Visible = true; //Muestra el panel de detalle de ingreso

            }
            catch (Exception ex)
            {
                MensajeError(ex.Message + "->" + ex.StackTrace);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar(); //Limpia los controles del formulario
            tabGeneral.SelectedIndex = 0; //Selecciona la pestaña Listado
        }

        private void btnCerrarDetalle_Click_1(object sender, EventArgs e)
        {
            pnlDetalleIngreso.Visible = false; //Oculta el panel de detalle de ingreso
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar =
                    (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
            }
        }

        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeleccionar.Checked)
            {
                //El Check Seleccionar esta Activo
                //Esta columna corresponde a Seleccionar
                dgvListado.Columns[0].Visible = true;
                btnAnular.Visible = true;
            }
            else

            {
                //El check Seleccionar esta INACTIVO
                dgvListado.Columns[0].Visible = false;
                btnAnular.Visible = false;
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                //Resultado de MessageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show(
                    "Realmente deseas anular el(los) registros :",
                    "Sistema Seoane",
                    MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question
                    );
                //Si la opcion es OK
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";

                    //Recorro todo el grid con FOREACH
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Recorrer todos los registros que esten marcados Chechek Cells[0] = Seleccionar
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            //Cells[1] = Columna ID
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NIngreso.Anular(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[6] Serie + [7] Numero = 001-0025
                                this.MensajeOk("Se anuló el ingreso :" 
                                    + Convert.ToString(row.Cells[6].Value)+" - "+ Convert.ToString(row.Cells[7].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Al final actualizo la grilla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void dgvListado_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.ResaltarAnulado();
        }
    }

}
