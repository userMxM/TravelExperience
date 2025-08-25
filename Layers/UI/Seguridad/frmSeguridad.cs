using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;
using TravelXperience.Enums;
using TravelXperience.Extensions;
using TravelXperience.Interfaces.BLL;
using TravelXperience.Layers.BLL;
using TravelXperience.Layers.Entities;

namespace TravelXperience.Layers.UI.Seguridad
{
    public partial class frmSeguridad : Form
    {
        private static readonly ILog _MyLogControlEventos = log4net.LogManager.GetLogger("MyControlEventos");
        public frmSeguridad()
        {
            InitializeComponent();
        }

        private void LlenarUsuarios()
        {
            IBLLUsuario _BLLUsuario = new BLLUsuario();
            IEnumerable<Usuario> lista;
            TreeNode raizAdmin, raizVendedores, raizReportes;

            try
            {
                this.trvUsuarios.Invoke((MethodInvoker)delegate
                {
                    trvUsuarios.Nodes.Clear();

                    lista = _BLLUsuario.GetAllLogin();

                    // Crear nodos raíz
                    raizAdmin = trvUsuarios.Nodes.Add("Administradores", "Administradores", 0, 0);
                    raizVendedores = trvUsuarios.Nodes.Add("Vendedores", "Vendedores", 0, 0);
                    raizReportes = trvUsuarios.Nodes.Add("Reportes", "Reportes", 0, 0);

                    // Insertar cada usuario en el nodo correspondiente
                    foreach (var item in lista)
                    {
                        TreeNode nodo = new TreeNode(item.NombreUsuario + " - " + item.Nombre + " " + item.Apellidos, 1, 1);
                        nodo.Tag = item;

                        switch (item.IdRol) // aquí depende de cómo manejes los IdRol
                        {
                            case 1: // Administrador
                                raizAdmin.Nodes.Add(nodo);
                                break;

                            case 2: // Vendedor
                                raizVendedores.Nodes.Add(nodo);
                                break;

                            case 3: // Reportes
                                raizReportes.Nodes.Add(nodo);
                                break;

                            default:
                                // Si no está clasificado lo dejo en Usuarios
                                trvUsuarios.Nodes.Add(nodo);
                                break;
                        }
                    }

                    trvUsuarios.ExpandAll();
                });
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaskBarMensaje()
        {
            ntfMensaje.Visible = true;
            ntfMensaje.BalloonTipIcon = ToolTipIcon.Info;
            ntfMensaje.BalloonTipText = "Usuario creado correctamente";
            ntfMensaje.BalloonTipTitle = "Atención";
            //ntfMensaje.Icon = Properties.Resources.Exito;
            ntfMensaje.Text = "";
            ntfMensaje.ShowBalloonTip(3000);
            ntfMensaje.Visible = false;
        }

        private void Paralelo()
        {
            try
            {
                Parallel.Invoke(
                                () => TaskBarMensaje(),
                                () => LlenarUsuarios()
                                );
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void frmSeguridad_Load(object sender, EventArgs e)
        {
            IBLLRol _BLLRol;
            List<Rol> listaRol;
            try
            {

                _BLLRol = new BLLRol();

                listaRol = _BLLRol.GetAllRol();
                foreach (var item in listaRol)
                {
                    this.cmbRol.Items.Add(item);
                }
                cmbEstado.DataSource = Enum.GetValues(typeof(Estados));
                if (cmbRol.Items.Count > 0)
                    this.cmbRol.SelectedIndex = 0;

                LlenarUsuarios();

            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void toolStripBtnNuevo_Click(object sender, EventArgs e)
        {
            this.mskContrasena.Clear();
            this.txtNombreUsuario.Clear();
            this.txtNombre.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            cmbRol.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            txtNombreUsuario.Focus();
        }

        private void toolStripBtnSalvarUsuario_Click(object sender, EventArgs e)
        {
            IBLLUsuario _BLLUsuario = new BLLUsuario();
            try
            {
                if (string.IsNullOrEmpty(txtNombreUsuario.Text))
                {
                    epError.SetError(txtNombreUsuario, "Usuario  Requerido");
                    txtNombreUsuario.Focus();
                    return;
                }

                // Validar datos requeridos 
                if (string.IsNullOrEmpty(mskContrasena.Text))
                {
                    epError.SetError(mskContrasena, "Contrasena Requerida");
                    mskContrasena.Focus();
                    return;
                }

                Usuario oUsuario = new Usuario();
                oUsuario.NombreUsuario = txtNombreUsuario.Text;
                oUsuario.Nombre = txtNombre.Text;
                oUsuario.Contrasena = mskContrasena.Text;
                oUsuario.IdRol = (cmbRol.SelectedItem as Rol).IdRol;
                oUsuario.Estado = cmbEstado.SelectedItem.Equals(Estados.Activo);
                oUsuario.Apellidos = txtApellidos.Text;
                oUsuario.Correo = txtCorreo.Text;   
                //Salvar
                oUsuario = _BLLUsuario.SaveUsuario(oUsuario);

                // Crear hilo y enviar el Method que se ejecuta procesos paralelos.
                Thread thread = new Thread(Paralelo);
                thread.Start();

                this.mskContrasena.Clear();
                this.txtNombreUsuario.Clear();
                this.txtNombre.Clear();
                cmbRol.SelectedIndex = 0;
                txtNombreUsuario.Focus();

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
            Close();
        }

        private void trvUsuarios_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Usuario oUsuario = null;
            try
            {
                if (e.Action == TreeViewAction.ByMouse)
                {
                    // no hay nada seleccionado
                    if (e.Node == null || e.Node.Tag == null)
                        return;
                    //Extrae el Objeto que se encuentra en el Tag
                    oUsuario = e.Node.Tag as Usuario;

                    txtNombreUsuario.Text = oUsuario.NombreUsuario;
                    txtNombre.Text = oUsuario.Nombre;
                    mskContrasena.Text = Cryptography.DecrypthAES(oUsuario.Contrasena);
                    cmbRol.SelectedIndex = cmbRol.FindString(oUsuario.IdRol.ToString());
                    txtApellidos.Text = oUsuario.Apellidos;
                    txtCorreo.Text = oUsuario.Correo;
                    
                }
            }
            catch (Exception er)
            {
                string msg = "";
                _MyLogControlEventos.ErrorFormat("Error {0}", msg.ToExceptionDetail(er, MethodBase.GetCurrentMethod()));
                MessageBox.Show("Se ha producido el siguiente error: " + er.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void borrarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            IBLLUsuario bllUsuario = new BLLUsuario();
            try
            {
                TreeNode nodo = trvUsuarios.SelectedNode;
                // Validar que no borre el nodo raiz
                if (nodo.Text.Equals("usuarios", StringComparison.CurrentCultureIgnoreCase))
                    return;

                if (nodo.IsSelected)
                {
                    DialogResult result = MessageBox.Show($"Desea borrar el usuario {nodo.Text}", "Atención", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        if (bllUsuario.DeleteUsuario((nodo.Tag as Usuario).NombreUsuario))
                        {
                            nodo.Remove();
                            toolStripBtnNuevo_Click(null, null);
                        }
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

        private void tplPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void spcContenedor_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sttBarraInferior_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
