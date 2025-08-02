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
    public partial class frmMantenimientoIva : Form
    {
        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");


        private void CambiarEstado(EstadoMantenimiento estado)
        {
            erp.Clear();
            this.txtPorcentaje.Clear();



            this.txtPorcentaje.Enabled = false;
            this.dtpFecha.Enabled = false;
         


            switch (estado)
            {
                case EstadoMantenimiento.Nuevo:
                    this.txtPorcentaje.Enabled = true;
                    this.dtpFecha.Enabled = true;
                    
                    dtpFecha.Focus();
                    break;
                case EstadoMantenimiento.Editar:
                    this.dtpFecha.Enabled = false;
                    this.txtPorcentaje.Enabled = true;
                    
                    dtpFecha.Focus();
                    break;
                case EstadoMantenimiento.Borrar:
                    break;
                case EstadoMantenimiento.Ninguno:
                    break;
            }
        }
        private void CargarDatos()
        {
            this.CambiarEstado(EstadoMantenimiento.Ninguno);
            IBLLIva _IBLLIva = new BLLIva();

            dgvDatos.RowTemplate.Height = 80;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            this.dgvDatos.DataSource = _IBLLIva.GetAllIva();


        }
        public frmMantenimientoIva()
        {
            InitializeComponent();
        }

        private void tstPrincipal_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tblContainerClientes_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmMantenimientoIva_Load(object sender, EventArgs e)
        {
            CambiarEstado(EstadoMantenimiento.Ninguno);
            CargarDatos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            IBLLIva _IBLLIva = new BLLIva();

            try
            {
                if (this.dgvDatos.SelectedRows.Count > 0)
                {
                    this.CambiarEstado(EstadoMantenimiento.Borrar);

                    Iva oIva = this.dgvDatos.SelectedRows[0].DataBoundItem as Iva;
                    if (MessageBox.Show($"¿Seguro que desea borrar el registro {oIva.Fecha.ToString().Trim()} {oIva.Porcentaje.ToString().Trim()}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _IBLLIva.DeleteIva(oIva.Fecha);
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

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.CambiarEstado(EstadoMantenimiento.Nuevo);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Iva oIva = null;
            try
            {
                if (dgvDatos.SelectedRows.Count > 0)
                {
                    // Cambiar de estado
                    this.CambiarEstado(EstadoMantenimiento.Editar);
                    oIva = this.dgvDatos.SelectedRows[0].DataBoundItem as Iva;
                    this.txtPorcentaje.Text = oIva.Porcentaje.ToString();
                    this.dtpFecha.Value = oIva.Fecha;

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
                var iva = dgvDatos.SelectedRows[0].DataBoundItem as Iva;
                txtPorcentaje.Text = iva.Porcentaje.ToString();
                dtpFecha.Value = iva.Fecha;
               

            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Iva oIva = null;
            IBLLIva _IBLLIva = new BLLIva();

            try
            {


                if (dtpFecha.Value == null)
                {
                    MessageBox.Show("La cantidad debe ser mayor que cero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                // Validación del código
                if (!int.TryParse(txtPorcentaje.Text, out int porcentaje))
                {
                    MessageBox.Show("El código debe ser un valor numérico válido!", "Atención");
                    return;
                }

                oIva = new Iva
                {
                    Fecha = dtpFecha.Value,
                    Porcentaje = porcentaje,
                };

                oIva = _IBLLIva.SaveIva(oIva);

                if (oIva != null)
                {
                    CargarDatos();
                    MessageBox.Show("Producto guardado exitosamente!", "Éxito",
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
    }
}
