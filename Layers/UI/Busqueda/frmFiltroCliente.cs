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
using TravelXperience.Extensions;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.UI.Busqueda
{
    public partial class frmFiltroCliente : Form
    {
        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");
        public Cliente Cliente { get; private set; } = null;
        public frmFiltroCliente()
        {
            InitializeComponent();
        }

        private void toolStripBtnNuevo_Click(object sender, EventArgs e)
        {
            this.txtFiltro.Clear();
            this.dgvDatos.DataSource = null;
            txtFiltro.Focus();
        }

        /// <summary>
        /// Evento que se ejecuta al hacer clic en el botón "Buscar" de la barra de herramientas.
        /// Realiza una búsqueda de clientes según el filtro especificado.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void toolStripBtnBuscar_Click(object sender, EventArgs e)
        {
            BLLCliente _BLLCliente = new BLLCliente();
            string filtro = string.Empty;
            try
            {
                filtro = this.txtFiltro.Text;
                filtro = filtro.Replace(' ', '%');
                filtro = "%" + filtro + "%";
                this.dgvDatos.AutoGenerateColumns = false;
                this.dgvDatos.Columns[0].DataPropertyName = "Cedula";
                this.dgvDatos.Columns[1].DataPropertyName = "Nombre";
                this.dgvDatos.Columns[2].DataPropertyName = "Primer_Apellido";
                this.dgvDatos.Columns[3].DataPropertyName = "Segundo_Apellido";
                this.dgvDatos.DataSource = _BLLCliente.GetClienteByFliter(filtro);

            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripBtnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario.
        /// Inicializa el grid con todos los clientes disponibles.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento.</param>
        /// <param name="e">Argumentos del evento.</param>
        private void frmFiltroCliente_Load(object sender, EventArgs e)
        {
            BLLCliente _BLLCliente = new BLLCliente();
            dgvDatos.AutoGenerateColumns = false;

            this.dgvDatos.Columns[0].DataPropertyName = "Cedula";
            this.dgvDatos.Columns[1].DataPropertyName = "Nombre";
            this.dgvDatos.Columns[2].DataPropertyName = "Primer_Apellido";
            this.dgvDatos.Columns[3].DataPropertyName = "Segundo_Apellido";
            this.dgvDatos.DataSource = _BLLCliente.GetAllClientes();
        }
        /// <summary>
        /// Evento que se ejecuta al hacer clic en una celda de la grilla de datos.
        /// Selecciona el cliente correspondiente y cierra el formulario con resultado OK.
        /// </summary>
        /// <param name="sender">Objeto que generó el evento.</param>
        /// <param name="e">Argumentos del evento que contienen información sobre la celda clickeada.</param>
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //this.dgvDatos.SelectionMode =   DataGridViewSelectionMode.FullRowSelect;
                if (dgvDatos.RowCount > 0 && dgvDatos.SelectedRows.Count > 0)
                {
                    if (dgvDatos.CurrentCell.Selected)
                    {
                        Cliente = dgvDatos.SelectedRows[0].DataBoundItem as Cliente;
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
