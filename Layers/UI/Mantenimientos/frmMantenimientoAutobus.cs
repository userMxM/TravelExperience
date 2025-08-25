using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.UI.Mantenimientos
{
    public partial class frmMantenimientoAutobus : Form
    {

        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");

        /// <summary>
        /// Cambia el estado del formulario habilitando/deshabilitando controles según la operación.
        /// </summary>
        /// <param name="estado">Estado de mantenimiento a establecer</param>
        private void CambiarEstado(EstadoMantenimiento estado)
        {
            erp.Clear();
            this.txtDescripcion.Clear();
            this.txtPlaca.Clear();
            this.nudCantidadAsientos.Value = 0;
          

            this.txtPlaca.Enabled = false;
            this.txtDescripcion.Enabled = false;
            this.nudCantidadAsientos.Enabled = false;
            

            switch (estado)
            {
                case EstadoMantenimiento.Nuevo:
                    this.txtPlaca.Enabled = true;
                    this.txtDescripcion.Enabled = true;
                    this.nudCantidadAsientos.Enabled = true;
                    txtPlaca.Focus();
                    break;
                case EstadoMantenimiento.Editar:
                    this.txtPlaca.Enabled = false;
                    this.txtDescripcion.Enabled = true;
                    this.nudCantidadAsientos.Enabled = true;
                    txtPlaca.Focus();
                    break;
                case EstadoMantenimiento.Borrar:
                    break;
                case EstadoMantenimiento.Ninguno:
                    break;
            }
        }

        /// <summary>
        /// Carga todos los autobuses en el drid de datos y restablece el estado del formulario.
        /// </summary>

        private void CargarDatos()
        {
            this.CambiarEstado(EstadoMantenimiento.Ninguno);
            IBLLAutobus _IBLLAutobus = new BLLAutobus();

            dgvDatos.RowTemplate.Height = 80;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            this.dgvDatos.DataSource = _IBLLAutobus.GetAllAutobus();

          
        }
        public frmMantenimientoAutobus()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de borrar.
        /// Elimina el autobús seleccionado después de confirmación.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            IBLLAutobus _IBLLAutobus = new BLLAutobus();

            try
            {
                if (this.dgvDatos.SelectedRows.Count > 0)
                {
                    this.CambiarEstado(EstadoMantenimiento.Borrar);

                    Autobus oAutobus = this.dgvDatos.SelectedRows[0].DataBoundItem as Autobus;
                    if (MessageBox.Show($"¿Seguro que desea borrar el registro {oAutobus.IdAutobus.ToString().Trim()} {oAutobus.Descripcion.Trim()}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _IBLLAutobus.DeleteAutobus(oAutobus.IdAutobus);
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
        /// Evento que se ejecuta al hacer clic en el botón de nuevo.
        /// Prepara el formulario para ingresar un nuevo autobús.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.CambiarEstado(EstadoMantenimiento.Nuevo);
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de editar.
        /// Carga los datos del autobús seleccionado para su modificación.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Autobus oAutobus = null;
            try
            {
                if (dgvDatos.SelectedRows.Count > 0)
                {
                    // Cambiar de estado
                    this.CambiarEstado(EstadoMantenimiento.Editar);
                    oAutobus = this.dgvDatos.SelectedRows[0].DataBoundItem as Autobus;
                    this.txtPlaca.Text = oAutobus.IdAutobus.ToString();
                    this.txtDescripcion.Text = oAutobus.Descripcion;
                    this.nudCantidadAsientos.Value = (int) oAutobus.CantidadAsientos;
                 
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
        /// Evento que se ejecuta cuando cambia la selección en la grilla de datos.
        /// Actualiza los controles con los datos del autobús seleccionado.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                var autobus = dgvDatos.SelectedRows[0].DataBoundItem as Autobus;
                txtPlaca.Text = autobus.IdAutobus.ToString();
                txtDescripcion.Text = autobus.Descripcion;
                nudCantidadAsientos.Value = autobus.CantidadAsientos;
               
            }
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón de aceptar.
        /// Guarda los datos del autobús (nuevo o editado) en la base de datos.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Autobus oAutobus = null;
            IBLLAutobus _IBLLAutobus = new BLLAutobus();

            try
            {


                if (nudCantidadAsientos.Value <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor que cero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                // Validación del código
                if (!int.TryParse(txtPlaca.Text, out int codigo))
                {
                    MessageBox.Show("El código debe ser un valor numérico válido!", "Atención");
                    return;
                }

                oAutobus = new Autobus
                {
                    IdAutobus = codigo,
                    Descripcion = this.txtDescripcion.Text,
                    CantidadAsientos = (int)this.nudCantidadAsientos.Value,
                
                };

                oAutobus = _IBLLAutobus.SaveAutobus(oAutobus);

                if (oAutobus != null)
                {
                    CargarDatos();
                    MessageBox.Show("Autobus guardado exitosamente!", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmMantenimientoAutobus_Load(object sender, EventArgs e)
        {

        }

        private void tblContainerClientes_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
