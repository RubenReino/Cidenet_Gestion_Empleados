using Cidenet.GetionEmpleados.Dominio;
using Cidenet.GetionEmpleados.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cidenet.GetionEmpleados.UI
{
    public partial class Ventana2 : Form
    {
        private Empleado empleadoSeleccionado = null;

        public Ventana2()
        {
            InitializeComponent();
        }
        public Ventana2(Empleado seleccion)
        {
            InitializeComponent();
            this.empleadoSeleccionado = seleccion;
        }

        private void Ventana2_Load(object sender, EventArgs e)
        {
            cargarVentana();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            EmpleadoNegocio nuevoEmpleado = new EmpleadoNegocio();
            DialogResult ok;
            try
            {
                if (validarCampos())
                {
                    //agregar articulo
                    if (empleadoSeleccionado == null)
                    {

                        empleadoSeleccionado = new Empleado();
                        correoValidado();

                        empleadoSeleccionado.PrimerApellido = txtPrimerA.Text;
                        empleadoSeleccionado.SegundoApellido = txtSegundoA.Text;
                        empleadoSeleccionado.PrimerNombre = txtPrimerN.Text;
                        empleadoSeleccionado.OtrosNombres = txtOtrosN.Text;
                        empleadoSeleccionado.Pais = (Pais)cboPais.SelectedItem;
                        empleadoSeleccionado.TpIdentificacion = (TipoIdentificacion)cboTipoId.SelectedItem;
                        empleadoSeleccionado.NumeroIdentificacion = txtNumeroId.Text;
                        empleadoSeleccionado.Area = (Area)cboArea.SelectedItem;
                        empleadoSeleccionado.Correo = txtCorreo.Text;
                        empleadoSeleccionado.FechaIngreso = dtpFechaIngreso.Value;

                        ok = MessageBox.Show(
                            $"Nombre: {txtPrimerN.Text}\n" +
                            $"Apellido: {txtPrimerA.Text}\n" +
                            $"Correo: {txtCorreo.Text}\n" +
                            $"Pais: {cboPais.SelectedItem.ToString()}", "Confirmar Datos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                        if (ok == DialogResult.OK)
                        {
                            nuevoEmpleado.agregarEmpleado(empleadoSeleccionado);
                            MessageBox.Show("Empleado Registrado Exitosamente!");
                            this.Close();
                        }
                        else
                        {
                            empleadoSeleccionado = null;
                        }
                    }
                    else
                    {


                        if (empleadoSeleccionado.PrimerNombre != txtPrimerN.Text || empleadoSeleccionado.PrimerApellido != txtPrimerA.Text)
                        {
                            correoValidado();
                        }
                        else
                        {
                            txtCorreo.Text = empleadoSeleccionado.Correo;
                        }

                        ok = MessageBox.Show(
                            $"Nombre: {txtPrimerN.Text}\n" +
                            $"Apellido: {txtPrimerA.Text}\n" +
                            $"Correo: {txtCorreo.Text}\n" +
                            $"Pais: {cboPais.SelectedItem.ToString()}", "Confirmar Datos", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                        if (ok == DialogResult.OK)
                        {
                            empleadoSeleccionado.PrimerApellido = txtPrimerA.Text;
                            empleadoSeleccionado.SegundoApellido = txtSegundoA.Text;
                            empleadoSeleccionado.PrimerNombre = txtPrimerN.Text;
                            empleadoSeleccionado.OtrosNombres = txtOtrosN.Text;
                            empleadoSeleccionado.Pais = (Pais)cboPais.SelectedItem;
                            empleadoSeleccionado.TpIdentificacion = (TipoIdentificacion)cboTipoId.SelectedItem;
                            empleadoSeleccionado.NumeroIdentificacion = txtNumeroId.Text;
                            empleadoSeleccionado.Area = (Area)cboArea.SelectedItem;
                            empleadoSeleccionado.Correo = txtCorreo.Text;
                            empleadoSeleccionado.FechaEdicion = dtpFechaIngreso.Value;
                            nuevoEmpleado.editarEmpleado(empleadoSeleccionado);
                            MessageBox.Show("Empleado Editado Exitosamente!");
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboPais_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (empleadoSeleccionado == null)
            {

                correoValidado();
            }
            else
            {
                if (empleadoSeleccionado.Pais != cboPais.SelectedItem)
                {
                    correoValidado();
                }
                else
                {
                    txtCorreo.Text = empleadoSeleccionado.Correo;
                }
            }

        }

        private void cargarVentana()
        {
            PaisNegocio pais = new PaisNegocio();
            AreaNegocio area = new AreaNegocio();
            TpIdentificacionNegocio tipoId = new TpIdentificacionNegocio();
            dtpFechaIngreso.MaxDate = DateTime.Today;
            dtpFechaIngreso.MinDate = DateTime.Today.AddMonths(-1);
            dtpFechaIngreso.Value = DateTime.Today;

            try
            {

                cboPais.DataSource = pais.listaPais();
                cboPais.ValueMember = "Id";
                cboPais.DisplayMember = "Nombre";
                cboArea.DataSource = area.listaAreaNegocio();
                cboArea.ValueMember = "Id";
                cboArea.DisplayMember = "Nombre";
                cboTipoId.DataSource = tipoId.listaTpIdentificacionNegocio();
                cboTipoId.ValueMember = "Id";
                cboTipoId.DisplayMember = "Nombre";

                if (empleadoSeleccionado != null)
                {
                    lblHoraRegEd.Text = "Fecha de Edición:";
                    lblRegitroEdi.Text = "Edidar Empleado";
                    btnAceptar.Text = "Editar Empleado";
                    txtPrimerN.Text = empleadoSeleccionado.PrimerNombre;
                    txtOtrosN.Text = empleadoSeleccionado.OtrosNombres;
                    txtPrimerA.Text = empleadoSeleccionado.PrimerApellido;
                    txtSegundoA.Text = empleadoSeleccionado.SegundoApellido;
                    cboPais.SelectedValue = empleadoSeleccionado.Pais.Id;
                    cboTipoId.SelectedValue = empleadoSeleccionado.TpIdentificacion.Id;
                    txtNumeroId.Text = empleadoSeleccionado.NumeroIdentificacion;
                    cboArea.SelectedValue = empleadoSeleccionado.Area.Id;
                    txtCorreo.Text = empleadoSeleccionado.Correo;

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Inconveniente inesperado, por favor intente mas tarde");
            }
        }
        private void correoValidado()
        {
            EmpleadoNegocio correoEmpleado = new EmpleadoNegocio();
            string primerN = txtPrimerN.Text;
            string primerA = txtPrimerA.Text;
            string dominioCorreo;
            string correoBase;

            if (primerN != "" && primerA != "" && cboPais.Text == "Colombia")
            {
                dominioCorreo = "cidenet.com.co";
                correoBase = correoEmpleado.validarCorreo(primerN, primerA, dominioCorreo);
                txtCorreo.Text = correoBase;
            }
            else if (primerN != "" && primerA != "" && cboPais.Text == "Estados Unidos")
            {

                dominioCorreo = "cidenet.com.us";
                correoBase = correoEmpleado.validarCorreo(primerN, primerA, dominioCorreo);
                txtCorreo.Text = correoBase;
            }
        }
        private bool identificacionValidado(string numeroId)
        {
            EmpleadoNegocio correoEmpleado = new EmpleadoNegocio();
            bool idUnico;

            idUnico = correoEmpleado.validarId(numeroId);
            if (idUnico)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool validarCampos()
        {
            // 1. Campos obligatorios
            if (string.IsNullOrWhiteSpace(txtPrimerN.Text) ||
                string.IsNullOrWhiteSpace(txtPrimerA.Text) ||
                string.IsNullOrWhiteSpace(txtNumeroId.Text) ||
                string.IsNullOrWhiteSpace(txtSegundoA.Text) ||
                string.IsNullOrWhiteSpace(txtOtrosN.Text) ||
                cboPais.SelectedItem == null ||
                cboTipoId.SelectedItem == null ||
                cboArea.SelectedItem == null)
            {
                MessageBox.Show("Todos los campos son obligatorios y no debe hacer espacios entre caracteres", "Verificando", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            else if (txtPrimerN.Text.Length > 20 || txtOtrosN.Text.Length > 20 ||
                txtPrimerA.Text.Length > 20 || txtSegundoA.Text.Length > 20 ||
                txtNumeroId.Text.Length > 20)
            {
                MessageBox.Show("Uno o más campos exceden la longitud permitida, maximo 20 caracteres por campo", "Verificando", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else if (!txtPrimerN.Text.All(char.IsLetter) ||
                (!string.IsNullOrEmpty(txtOtrosN.Text) && !txtOtrosN.Text.All(char.IsLetter)) ||
                !txtPrimerA.Text.All(char.IsLetter) ||
                (!string.IsNullOrEmpty(txtSegundoA.Text) && !txtSegundoA.Text.All(char.IsLetter)))
            {
                MessageBox.Show("Los nombres y apellidos deben contener solo letras.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFechaRegistro.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        }
    }
}
