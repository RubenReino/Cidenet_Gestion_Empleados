using Cidenet.GetionEmpleados.Dominio;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.GetionEmpleados.Negocio
{
    public class AreaNegocio
    {
        public List<Area> listaAreaNegocio()
        {
            List<Area>list = new List<Area>();
            AccesoDatos lectura = new AccesoDatos();
            try
            {
                lectura.setearConsulta("select Id, Nombre from Area");
                lectura.ejecutarLectura();
                while (lectura.Lector.Read())
                {
                    Area aux = new Area();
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
