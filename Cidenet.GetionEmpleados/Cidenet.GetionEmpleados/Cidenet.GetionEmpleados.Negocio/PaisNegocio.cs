using Cidenet.GetionEmpleados.Dominio;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.GetionEmpleados.Negocio
{
    public class PaisNegocio
    {
        public List<Pais> listaPais()
        {
            List<Pais>list = new List<Pais>();
            AccesoDatos lectura = new AccesoDatos();
            try
            {
                lectura.setearConsulta("select Id, Nombre from Pais");
                lectura.ejecutarLectura();
                while (lectura.Lector.Read())
                {
                    Pais aux = new Pais();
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
