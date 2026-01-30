using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cidenet.GetionEmpleados.Dominio;
using Cidenet.GetionEmpleados.Negocio;

namespace Cidenet.GetionEmpleados.UI
{
    /// <summary>
    /// Ventana principal del sistema de gestión de empleados.
    /// Permite listar, agregar, editar, eliminar y paginar empleados.
    /// </summary>
    
    public partial class VentanaPrincipal : Form
    {
        // Lista completa de empleados cargados desde la capa de negocio
        private List<Empleado> listaEmpleados;
        // Empleado actualmente seleccionado en el DataGridView
        private Empleado empleadoSeleccionado = null;
        // Control de paginación
        private int paginaActual = 1;
        private int registrosPorPagina = 10;

        /// <summary> 
        /// Constructor de la ventana principal.
        /// </summary>
        public VentanaPrincipal()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Evento que se ejecuta al cargar la ventana principal. 
        /// Inicializa la lista de empleados. 
        /// </summary>
        private void VentanaPrincipal_Load(object sender, EventArgs e)
        {
            cargarVentana();
        }
        /// <summary> 
        /// Carga los empleados desde la capa de negocio y los muestra en el DataGridView.
        /// Aplica paginación y controla habilitación de botones.
        /// </summary>
        private void cargarVentana()
        {
            EmpleadoNegocio listar = new EmpleadoNegocio();
            listaEmpleados = listar.listaNegocio();
            try
            {
                DgvLista.DataSource = listaEmpleados;
                DgvLista.Columns["Id"].Visible = false;
                int inicio = (paginaActual - 1) * registrosPorPagina;
                int fin = Math.Min(inicio + registrosPorPagina, listaEmpleados.Count);

                DgvLista.DataSource = listaEmpleados.GetRange(inicio, fin - inicio);
                lblPagina.Text = $"Página {paginaActual}";
                if (DgvLista.Rows.Count == 0)
                {
                    MessageBox.Show("No hay empleados registrados.");
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;
                    return;
                }
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /// <summary>
        /// Abre la ventana para registrar un nuevo empleado.
        /// </summary>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Ventana2 ventana2 = new Ventana2();
            ventana2.Text = "Registrar Empleado";
            ventana2.ShowDialog();
            cargarVentana();
        }
        /// <summary> 
        /// Abre la ventana para editar el empleado seleccionado.
        /// </summary>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Ventana2 ventana2 = new Ventana2(empleadoSeleccionado);
            ventana2.Text = "Editar Empleado";
            ventana2.ShowDialog();
            cargarVentana();
        }
        /// <summary>
        /// Evento que se dispara al cambiar la selección en el DataGridView.
        /// Actualiza la referencia al empleado seleccionado.
        /// </summary>
        private void DgvLista_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (DgvLista.CurrentRow != null && DgvLista.CurrentRow.DataBoundItem != null)
                { empleadoSeleccionado = (Empleado)DgvLista.CurrentRow.DataBoundItem; }
                else
                {
                    empleadoSeleccionado = null;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /// <summary> 
        /// Elimina el empleado seleccionado previa confirmación. 
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EmpleadoNegocio eliminar = new EmpleadoNegocio();
            DialogResult resultado;
            try
            {
                resultado = MessageBox.Show($"Estas seguro de eliminar al empleado: {empleadoSeleccionado.PrimerNombre} {empleadoSeleccionado.PrimerApellido}?", "Eliminando", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (resultado == DialogResult.OK)
                {

                    eliminar.eliminarAriculo(empleadoSeleccionado);
                    MessageBox.Show("Eliminado exitosamente!");
                    cargarVentana();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /// <summary> 
        /// Muestra la página anterior de empleados.
        /// </summary>
        private void btnAnterior_Click(object sender, EventArgs e)
        {

            if (paginaActual > 1)
            {
                paginaActual--;
                cargarVentana();
            }

        }

        /// <summary> 
        /// Muestra la página Siguiente de empleados.
        /// </summary>
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (paginaActual * registrosPorPagina < listaEmpleados.Count)
            {
                paginaActual++;
                cargarVentana();
            }
        }
    }
}
