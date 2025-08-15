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
using TravelXperience.Layers.Entities;
using TravelXperience.Layers.UI.Mantenimientos;
using TravelXperience.Layers.UI.Procesos;
using TravelXperience.Layers.UI.Reportes;
using TravelXperience.Layers.UI.Seguridad;
using TravelXperience.Patrones;

namespace TravelXperience.Layers.UI
{
    public partial class Main : Form

    {
        private readonly Usuario currentUser = SingletonUserSession.Instance.CurrentUser;
        private static readonly ILog _myLogControlEventos =
          log4net.LogManager.GetLogger("MyControlEventos");

        public Main()
        {
            InitializeComponent();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMantenimientoCliente oForm;

            try
            {
                oForm = new frmMantenimientoCliente();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void autobusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMantenimientoAutobus oForm;

            try
            {
                oForm = new frmMantenimientoAutobus();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ivaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMantenimientoIva oForm;

            try
            {
                oForm = new frmMantenimientoIva();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItemUsuarios_Click(object sender, EventArgs e)
        {
            frmSeguridad oForm;

            try
            {
                oForm = new frmSeguridad();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void excursionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMantenimientoExcursion oForm;

            try
            {
                oForm = new frmMantenimientoExcursion();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            if (currentUser.IdRol == 1)
            {
                clienteToolStripMenuItem.Visible = false;
                stpTxtRol.Text = "Administrador";
            }
            if (currentUser.IdRol == 2)
            {
                administracionToolStripMenuItem.Visible = false;
                clienteToolStripMenuItem.Visible = false;
                stpTxtRol.Text = "Vendedor";
            }
            if (currentUser.IdRol == 3)
            {
                administracionToolStripMenuItem.Visible = false;
                mantenimientosToolStripMenuItem.Visible = false;
                procesosToolStripMenuItem.Visible = false;
                reportesToolStripMenuItem.Visible = false;
                stpTxtRol.Text = "Reportes";
            }
            stpTxtUsuario.Text = $"{currentUser.NombreUsuario}";
        }

        private void facturacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProcesoFacturacion oForm;

            try
            {
                oForm = new frmProcesoFacturacion();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmReporteCliente oForm;

            try
            {
                oForm = new frmReporteCliente();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void graficoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGraficoVenta oForm;

            try
            {
                oForm = new frmGraficoVenta();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void facturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReporteFactura oForm;

            try
            {
                oForm = new frmReporteFactura();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void excursionesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReporteExcursiones oForm;

            try
            {
                oForm = new frmReporteExcursiones();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReporteExcursiones oForm;

            try
            {
                oForm = new frmReporteExcursiones();
                oForm.MdiParent = this;
                oForm.Show();
            }
            catch (Exception er)
            {
                string msg = "";
                _myLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
