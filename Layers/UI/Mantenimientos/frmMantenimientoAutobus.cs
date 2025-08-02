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
    }
}
