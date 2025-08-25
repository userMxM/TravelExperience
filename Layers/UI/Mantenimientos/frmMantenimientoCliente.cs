using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using TravelXperience.Enums;
using TravelXperience.Extensions;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.DAL.Apis;
using TravelXperience.Layers.Entities;
using TravelXperience.Util;

namespace TravelXperience.Layers.UI.Mantenimientos
{

    public partial class frmMantenimientoCliente : Form
    {
        private ProvinciaApi ProvinciaApi = new ProvinciaApi();

        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");

       
        public frmMantenimientoCliente()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Carga asíncronamente las provincias desde la API y las asigna al combobox.
        /// </summary>
        /// <returns>Tarea asíncrona que representa la operación de carga</returns>
        private async Task CargarProvinciasAsync()
        {
            try
            {
                var provincias = await ProvinciaApi.ObtenerTodasLasProvincias();
                cmbProvincia.DataSource = provincias;
                cmbProvincia.DisplayMember = "Descripcion";
                cmbProvincia.ValueMember = "IdProvincia";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar provincias: " + ex.Message);
            }
        }

        /// <summary>
        /// Cambia el estado del formulario habilitando/deshabilitando controles según la operación.
        /// </summary>
        /// <param name="estado">Estado de mantenimiento a establecer</param>
        private void CambiarEstado(EstadoMantenimiento estado)
        {
            erp.Clear();
            this.txtIdentificacion.Clear();
            this.txtNombre.Clear();
            this.txtApellido1.Clear();
            txtApellido2.Clear();
            txtCorreo.Clear();
            txtDireccionExacta.Clear();
            cmbProvincia.SelectedIndex = -1;
            rbtFemenino.Checked = false;
            rbtMasculino.Checked = false;
            pbFoto.Image = null;
            mskTelefono.Clear();

            this.txtIdentificacion.Enabled = false;
            this.txtNombre.Enabled = false;
            this.txtApellido1.Enabled = false;
            this.txtApellido2.Enabled = false;
            this.btnAceptar.Enabled = false;
            this.btnCancelar.Enabled = false;
            this.btnBuscar.Enabled = false;
            this.cmbProvincia.Enabled = false;
            this.txtDireccionExacta.Enabled = false;
            this.rbtFemenino.Enabled = false;
            this.mskTelefono.Enabled = false;
            this.rbtMasculino.Enabled = false;


            switch (estado)
            {
                case EstadoMantenimiento.Nuevo:
                    this.txtIdentificacion.Enabled = true;
                    this.txtNombre.Enabled = true;
                    this.txtApellido1.Enabled = true;
                    this.txtApellido2.Enabled = true;
                    this.btnAceptar.Enabled = true;
                    this.btnCancelar.Enabled = true;
                    this.btnBuscar.Enabled = true;
                    this.cmbProvincia.Enabled = true;
                    this.pbFoto.Enabled = true;
                    this.txtDireccionExacta.Enabled = true;
                    this.rbtFemenino.Enabled = true;
                    this.mskTelefono.Enabled = true;
                    this.rbtMasculino.Enabled = true;
                    txtIdentificacion.Focus();
                    break;
                case EstadoMantenimiento.Editar:
                    this.txtIdentificacion.Enabled = false;
                    this.txtNombre.Enabled = true;
                    this.txtApellido1.Enabled = true;
                    this.pbFoto.Enabled = true;
                    this.txtApellido2.Enabled = true;
                    this.btnAceptar.Enabled = true;
                    this.btnCancelar.Enabled = true;
                    this.btnBuscar.Enabled = true;
                    this.cmbProvincia.Enabled = true;
                    this.mskTelefono.Enabled = true;
                    this.txtDireccionExacta.Enabled = true;
                    this.rbtFemenino.Enabled = true;
                    this.rbtMasculino.Enabled = true;
                    txtNombre.Focus();
                    break;
                case EstadoMantenimiento.Borrar:
                    break;
                case EstadoMantenimiento.Ninguno:
                    break;
            }
        }

        private void tblContainerClientes_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario.
        /// Inicializa las provincias y carga los datos de clientes.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void frmMantenimientoCliente_Load(object sender, EventArgs e)
        {
           
            CargarProvinciasAsync();
            CargarDatos();
        }

        private void tstPrincipal_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cmbProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Redimensiona una imagen al tamaño especificado manteniendo la calidad.
        /// </summary>
        /// <param name="image">Imagen original a redimensionar</param>
        /// <param name="width">Ancho deseado</param>
        /// <param name="height">Alto deseado</param>
        /// <returns>Imagen redimensionada</returns>
        private Image ResizeImage(Image image, int width, int height)
        {
            Bitmap resized = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, width, height);
            }
            return resized;
        }

        /// <summary>
        /// Carga todos los clientes en la grilla de datos y restablece el estado del formulario.
        /// </summary>
        private void CargarDatos()
        {
            this.CambiarEstado(EstadoMantenimiento.Ninguno);
            IBLLCliente _IBLLCliente = new BLLCliente();


            dgvClientes.RowTemplate.Height = 80;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvClientes.DataSource = _IBLLCliente.GetAllClientes();

        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de búsqueda.
        /// Busca y carga los datos del cliente según la identificación proporcionada.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                BLLCliente bllCliente = new BLLCliente();
                string identificacion = txtIdentificacion.Text.Trim();



                Cliente cliente = await bllCliente.ProcesarCliente(identificacion);

                if (cliente != null)
                {
                    txtNombre.Text = cliente.Nombre;
                    txtApellido1.Text = cliente.Apellido1;
                    txtApellido2.Text = cliente.Apellido2;

                    // Los otros datos se completarían desde UI (sexo, correo, dirección...)
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos del cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de nuevo.
        /// Prepara el formulario para ingresar un nuevo cliente.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.CambiarEstado(EstadoMantenimiento.Nuevo);
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de editar.
        /// Carga los datos del cliente seleccionado para su modificación.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Cliente oCliente = null;
            try
            {
                if (dgvClientes.SelectedRows.Count > 0)
                {
                    this.CambiarEstado(EstadoMantenimiento.Editar);
                    oCliente = dgvClientes.SelectedRows[0].DataBoundItem as Cliente;

                    if (oCliente != null)
                    {
                        txtIdentificacion.Text = oCliente.Identificacion;
                        txtNombre.Text = oCliente.Nombre;
                        txtApellido1.Text = oCliente.Apellido1;
                        txtApellido2.Text = oCliente.Apellido2;
                        mskTelefono.Text = oCliente.Telefono;
                        txtCorreo.Text = oCliente.Correo;
                        txtDireccionExacta.Text = oCliente.Direccion;

                        rbtMasculino.Checked = oCliente.Sexo == 'M';
                        rbtFemenino.Checked = oCliente.Sexo == 'F';

                        // Seleccionar provincia en el combo
                        cmbProvincia.SelectedValue = oCliente.IdProvincia;
                     this.pbFoto.Image = new Bitmap(new MemoryStream(oCliente.Fotografia));
                     //   this.pbFoto.Image = imageUtils.ConvertirBytesAImagen(oCliente.Fotografia);
                      this.pbFoto.SizeMode = PictureBoxSizeMode.StretchImage;
                        this.pbFoto.Tag = oCliente.Fotografia;
                       
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione el registro!", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento que se ejecuta cuando cambia la selección en la grilla de datos.
        /// Actualiza los controles con los datos del cliente seleccionado.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private async void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var user = dgvClientes.SelectedRows[0].DataBoundItem as Cliente;
                txtIdentificacion.Text = user.Identificacion;
                txtNombre.Text = user.Nombre;
                txtApellido1.Text = user.Apellido1;
                txtApellido2.Text = user.Apellido2;
               
                txtCorreo.Text = user.Correo;
                mskTelefono.Text = user.Telefono;
                await CargarProvinciasAsync();
                cmbProvincia.SelectedValue = user.IdProvincia;

                if (user.Fotografia != null && user.Fotografia.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(user.Fotografia))
                    {
                        pbFoto.Image = Image.FromStream(ms);
                    }
                    pbFoto.Tag = user.Fotografia;
                }
                else
                {
                    pbFoto.Image = null;
                    pbFoto.Tag = null;
                }


                txtDireccionExacta.Text = user.Direccion;
                if (user.Sexo == 'M')
                {
                    rbtMasculino.Checked = true;
                }
                else
                {
                    rbtFemenino.Checked = true;
                }

            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de borrar.
        /// Elimina el cliente seleccionado después de confirmación.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            IBLLCliente _IBLLCliente = new BLLCliente();

            try
            {
                if (this.dgvClientes.SelectedRows.Count > 0)
                {
                    this.CambiarEstado(EstadoMantenimiento.Borrar);

                    Cliente oCliente = this.dgvClientes.SelectedRows[0].DataBoundItem as Cliente;
                    if (MessageBox.Show($"¿Seguro que desea borrar el registro {oCliente.Identificacion.Trim()} {oCliente.Nombre.Trim()}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _IBLLCliente.DeleteCliente(oCliente.Identificacion);
                        this.CargarDatos();
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione el registro !", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de aceptar.
        /// Guarda los datos del cliente (nuevo o editado) en la base de datos.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Cliente cliente = null;
            IBLLCliente _IBLLCliente = new BLLCliente();

            try
            {
                // Validaciones
                if (string.IsNullOrEmpty(txtIdentificacion.Text))
                {
                    MessageBox.Show("La identificación no puede estar vacía!", "Atención");
                    return;
                }

                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("El nombre no puede estar vacío!", "Atención");
                    return;
                }

                if (string.IsNullOrEmpty(txtApellido1.Text) || string.IsNullOrEmpty(txtApellido2.Text))
                {
                    MessageBox.Show("Ambos apellidos son obligatorios!", "Atención");
                    return;
                }

                if (!rbtMasculino.Checked && !rbtFemenino.Checked)
                {
                    MessageBox.Show("Debe seleccionar un sexo!", "Atención");
                    return;
                }

                if (string.IsNullOrEmpty(mskTelefono.Text.Replace("-", "").Trim()))
                {
                    MessageBox.Show("El teléfono no puede estar vacío!", "Atención");
                    return;
                }

                if (string.IsNullOrEmpty(txtCorreo.Text))
                {
                    MessageBox.Show("El correo no puede estar vacío!", "Atención");
                    return;
                }

                if (!int.TryParse(cmbProvincia.SelectedValue?.ToString(), out int idProvincia))
                {
                    MessageBox.Show("Debe seleccionar una provincia válida!", "Atención");
                    return;
                }
                if (this.pbFoto.Tag == null)
                {
                    MessageBox.Show("La Imagen  es un dato requerido !", "Atención");
                    return;
                }

                // Crear el cliente
                cliente = new Cliente
                {
                    Identificacion = txtIdentificacion.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido1 = txtApellido1.Text.Trim(),
                    Apellido2 = txtApellido2.Text.Trim(),
                    Sexo = rbtMasculino.Checked ? 'M' : 'F',
                    Telefono = mskTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Direccion = txtDireccionExacta.Text.Trim(),
                    IdProvincia = idProvincia,
                    Fotografia = (byte[])this.pbFoto.Tag
                };

                cliente = _IBLLCliente.SaveCliente(cliente);

                if (cliente != null)
                {
                    MessageBox.Show("Cliente guardado exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos(); // Si tienes una función para refrescar los datos
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en la imagen del PictureBox.
        /// Permite seleccionar y cargar una nueva imagen para el cliente.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void pbFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog opt = new OpenFileDialog();

            if (opt.ShowDialog(this) == DialogResult.OK)
            {
                // Cargar imagen original
                using (Image originalImage = Image.FromFile(opt.FileName))
                {
                    // Redimensionar la imagen a un tamaño adecuado para el dgv (ej: 80x80)
                    Image resizedImage = ResizeImage(originalImage, 80, 80);

                    pbFoto.Image = resizedImage;
                    pbFoto.SizeMode = PictureBoxSizeMode.StretchImage;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        resizedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        pbFoto.Tag = ms.ToArray(); // Guardamos la imagen en bytes
                    }
                }
            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de imagen.
        /// Permite seleccionar y cargar una nueva imagen para el cliente.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog opt = new OpenFileDialog();

            if (opt.ShowDialog(this) == DialogResult.OK)
            {
                // Cargar imagen original
                using (Image originalImage = Image.FromFile(opt.FileName))
                {
                    // Redimensionar la imagen a un tamaño adecuado para el dgv (ej: 80x80)
                    Image resizedImage = ResizeImage(originalImage, 80, 80);

                    pbFoto.Image = resizedImage;
                    pbFoto.SizeMode = PictureBoxSizeMode.StretchImage;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        resizedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        pbFoto.Tag = ms.ToArray(); // Guardamos la imagen en bytes
                    }
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
