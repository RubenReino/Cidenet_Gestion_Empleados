using Cidenet.GetionEmpleados.Dominio;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.GetionEmpleados.Negocio
{
    public class TpIdentificacionNegocio
    {
        public List<TipoIdentificacion> listaTpIdentificacionNegocio()
        {
            List<TipoIdentificacion>list = new List<TipoIdentificacion>();
            AccesoDatos lectura = new AccesoDatos();
            try
            {
                lectura.setearConsulta("select Id, Nombre from TipoIdentificacion");
                lectura.ejecutarLectura();
                while (lectura.Lector.Read())
                {
                    TipoIdentificacion aux = new TipoIdentificacion();
                    aux.Id = (int)lectura.Lector["Id"];
                    aux.Nombre = lectura.Lector["Nombre"].ToString();
                    list.Add(aux);
                }
                return list;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                lectura.cerrarConexion();
            }
        }
    }
}
