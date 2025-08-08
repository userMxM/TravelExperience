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
    public partial class frmMantenimientoExcursion : Form
    {
        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");
        public frmMantenimientoExcursion()
        {
            InitializeComponent();

        }
        private void CargarDatos()
        {
            this.CambiarEstado(EstadoMantenimiento.Ninguno);
            IBLLExcursion _IBLLExcursion = new BLLExcursion();
            IBLLAutobus _IBLLAutobus = new BLLAutobus();
         

            dgvDatos.RowTemplate.Height = 80;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvDatos.DataSource = _IBLLExcursion.GetAllExcursiones();

            cmbAutobus.DataSource = _IBLLAutobus.GetAllAutobus();
            cmbAutobus.ValueMember = "IdAutobus";
            cmbAutobus.DisplayMember = "Descripcion";

        
        }
        private void CambiarEstado(EstadoMantenimiento estado)
        {
            erp.Clear();
            this.txtCodigo.Clear();
            this.txtDescripcion.Clear();
            txtCantidadAsientos.Clear();
            txtPrecio.Clear();

            this.txtCodigo.Enabled = false;
            this.txtDescripcion.Enabled = false;
            this.dtpFechaRegreso.Enabled = false;
            this.dtpFechaSalida.Enabled = false;
            this.cmbAutobus.Enabled = false;
        
            this.btnAceptar.Enabled = false;
  


            switch (estado)
            {
                case EstadoMantenimiento.Nuevo:
                    this.txtCodigo.Enabled = true;
                    this.txtDescripcion.Enabled = true;
                    this.dtpFechaRegreso.Enabled = true;
                    this.dtpFechaSalida.Enabled = true;
                    this.cmbAutobus.Enabled = true;
                    txtCantidadAsientos.Enabled = true;
                    txtPrecio.Enabled = true;
                    this.btnAceptar.Enabled = true;
           
                    txtCodigo.Focus();
                    break;
                case EstadoMantenimiento.Editar:
                    this.txtCodigo.Enabled = false;
                    this.txtDescripcion.Enabled = true;
                    this.dtpFechaRegreso.Enabled = true;
                    this.dtpFechaSalida.Enabled = true;
                    this.cmbAutobus.Enabled = true;
                    txtCantidadAsientos.Enabled = true;
                    txtPrecio.Enabled = true;
                    this.btnAceptar.Enabled = true;
                 
                    txtCodigo.Focus();
                    break;
                case EstadoMantenimiento.Borrar:
                    break;
                case EstadoMantenimiento.Ninguno:
                    break;
            }
        }

        private void frmMantenimientoExcursion_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.CambiarEstado(EstadoMantenimiento.Nuevo);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Excursion oExcursion = null;
            try
            {
                if (dgvDatos.SelectedRows.Count > 0)
                {

                    this.CambiarEstado(EstadoMantenimiento.Editar);
                    oExcursion = this.dgvDatos.SelectedRows[0].DataBoundItem as Excursion;
                    this.txtCodigo.Text = oExcursion.IdExcursion.ToString();
                    this.txtDescripcion.Text = oExcursion.Descripcion;
                    this.cmbAutobus.SelectedValue = oExcursion.IdExcursion;
                    this.dtpFechaRegreso.Value = oExcursion.FechaRegreso;
                    this.dtpFechaSalida.Value = oExcursion.FechaSalida;
                    this.txtPrecio.Text = oExcursion.Precio.ToString();
                    this.txtCantidadAsientos.Text = oExcursion.CantidadAsientos.ToString();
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

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Excursion oExcursion = null;
            IBLLExcursion _IBLLExcursion = new BLLExcursion();
            try
            {
                if (string.IsNullOrEmpty(txtCodigo.Text))
                {
                    MessageBox.Show("La identificación no puede estar vacía!", "Atención");
                    return;
                }
                if (string.IsNullOrEmpty(txtDescripcion.Text))
                {
                    MessageBox.Show("El nombre no puede estar vacío!", "Atención");
                    return;
                }

                 oExcursion = new Excursion
                {
                    IdExcursion = int.Parse(txtCodigo.Text),
                    IdAutobus = (int)cmbAutobus.SelectedValue,
                    Descripcion = txtDescripcion.Text,
                    FechaSalida = dtpFechaSalida.Value,
                    FechaRegreso = dtpFechaRegreso.Value,
                    Precio = Convert.ToDecimal(txtPrecio.Text),
                    CantidadAsientos = int.Parse(txtCantidadAsientos.Text),
                 };

                oExcursion = _IBLLExcursion.SaveExcursion(oExcursion);
                if (oExcursion != null)
                {
                    CargarDatos();
                    MessageBox.Show("Excursion guardada exitosamente!", "Éxito",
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

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            IBLLExcursion _IBLLExcursion = new BLLExcursion();

            try
            {
                if (this.dgvDatos.SelectedRows.Count > 0)
                {
                    this.CambiarEstado(EstadoMantenimiento.Borrar);

                    Excursion oExcursion = this.dgvDatos.SelectedRows[0].DataBoundItem as Excursion;
                    if (MessageBox.Show($"¿Seguro que desea borrar el registro {oExcursion.IdExcursion.ToString().Trim()} {oExcursion.Descripcion.Trim()}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _IBLLExcursion.DeleteExcursion(oExcursion.IdExcursion);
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

        private void dgvDatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                var excursion = dgvDatos.SelectedRows[0].DataBoundItem as Excursion;
                txtCodigo.Text = excursion.IdExcursion.ToString();
                txtDescripcion.Text = excursion.Descripcion;
                cmbAutobus.SelectedValue = excursion.IdAutobus;
                dtpFechaRegreso.Value = excursion.FechaRegreso;
                dtpFechaSalida.Value = excursion.FechaSalida;
                this.txtPrecio.Text = excursion.Precio.ToString();
                this.txtCantidadAsientos.Text = excursion.CantidadAsientos.ToString();


            }
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
