using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cidenet.GetionEmpleados.Dominio;

namespace Cidenet.GetionEmpleados.Negocio
{
    public class EmpleadoNegocio
    {
        public List<Empleado> listaNegocio()
        {
            List<Empleado>list = new List<Empleado>();
            AccesoDatos lectura = new AccesoDatos();
            try
            {
                lectura.setearConsulta("select E.Id, E.PrimerApellido, E.SegundoApellido, E.PrimerNombre, E.OtrosNombres, P.Id as PaisId, P.Nombre as Pais, T.Id as TipoIdentificacionId, T.Nombre as TipoIdenitificacion, E.NumeroIdentificacion, A.Id as AreaId, A.Nombre as Area, E.Correo, E.FechaIngreso, E.FechaRegistro, E.FechaEdicion, E.Estado from Empleado E, Pais P, TipoIdentificacion T, Area A where E.PaisId = P.Id and E.TipoIdentificacionId = T.Id and E.AreaId = A.Id");
                lectura.ejecutarLectura();
                    while (lectura.Lector.Read())
                {
                    Empleado aux = new Empleado();
                    aux.Id = (int)lectura.Lector["Id"];
                    aux.PrimerApellido = lectura.Lector["PrimerApellido"].ToString();
                    aux.SegundoApellido = lectura.Lector["SegundoApellido"].ToString();
                    aux.PrimerNombre = lectura.Lector["PrimerNombre"].ToString();
                    aux.OtrosNombres = lectura.Lector["OtrosNombres"].ToString();
                    aux.Pais = new Pais();
                    aux.Pais.Id = (int)lectura.Lector["PaisId"];
                    aux.Pais.Nombre = lectura.Lector["Pais"].ToString();
                    aux.TpIdentificacion = new TipoIdentificacion();
                    aux.TpIdentificacion.Id = (int)lectura.Lector["TipoIdentificacionId"];
                    aux.TpIdentificacion.Nombre = lectura.Lector["TipoIdenitificacion"].ToString();
                    aux.NumeroIdentificacion = lectura.Lector["NumeroIdentificacion"].ToString();
                    aux.Area = new Area();
                    aux.Area.Id = (int)lectura.Lector["AreaId"];
                    aux.Area.Nombre = lectura.Lector["Area"].ToString();
                    aux.Correo = lectura.Lector["Correo"].ToString();
                    aux.FechaIngreso = (DateTime)lectura.Lector["FechaIngreso"];
                    aux.FechaRegistro = (DateTime)lectura.Lector["FechaRegistro"];
                    if(lectura.Lector["FechaEdicion"] != DBNull.Value)
                    {
                    aux.FechaEdicion = (DateTime)lectura.Lector["FechaEdicion"];
                    }
                    else
                    {
                        aux.FechaEdicion = null;
                    }
                        aux.Estado = lectura.Lector["Estado"].ToString();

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
            public void agregarEmpleado(Empleado nuevoE)
        {
            AccesoDatos data = new AccesoDatos();
            try
            {
                data.setearConsulta("INSERT INTO Empleado (PrimerApellido,SegundoApellido,PrimerNombre,OtrosNombres,PaisId,TipoIdentificacionId,NumeroIdentificacion,AreaId,Correo,FechaIngreso) VALUES (@primerA,@segundoA,@primerN,@otrosN,@paisId,@tipoId,@numeroId,@areaId,@correo,@fechaI);");
                data.setearParametros("@primerA",nuevoE.PrimerApellido);
                data.setearParametros("@segundoA",nuevoE.SegundoApellido);
                data.setearParametros("@primerN",nuevoE.PrimerNombre);
                data.setearParametros("@otrosN",nuevoE.OtrosNombres);
                data.setearParametros("@paisId",nuevoE.Pais.Id);
                data.setearParametros("@tipoId",nuevoE.TpIdentificacion.Id);
                data.setearParametros("@numeroId",nuevoE.NumeroIdentificacion);
                data.setearParametros("areaId",nuevoE.Area.Id);
                data.setearParametros("@correo",nuevoE.Correo);
                data.setearParametros("@fechaI",nuevoE.FechaIngreso);
                data.ejecutarConsulta();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                data.cerrarConexion();  
            }
        }
            public void editarEmpleado(Empleado nuevoE)
        {
            AccesoDatos data = new AccesoDatos();
            try
            {
                data.setearConsulta("UPDATE Empleado SET PrimerNombre = @primerN, PrimerApellido = @primerA, OtrosNombres = @otrosN, SegundoApellido = @SegundoA, TipoIdentificacionId = @tipoId, NumeroIdentificacion = @numeroId, PaisId = @paisId, AreaId = @areaId, Correo = @correo, FechaIngreso = @fechaI, FechaEdicion = GETDATE() WHERE Id = @Id;");
                data.setearParametros("@Id",nuevoE.Id);
                data.setearParametros("@primerA",nuevoE.PrimerApellido);
                data.setearParametros("@segundoA",nuevoE.SegundoApellido);
                data.setearParametros("@primerN",nuevoE.PrimerNombre);
                data.setearParametros("@otrosN",nuevoE.OtrosNombres);
                data.setearParametros("@paisId",nuevoE.Pais.Id);
                data.setearParametros("@tipoId",nuevoE.TpIdentificacion.Id);
                data.setearParametros("@numeroId",nuevoE.NumeroIdentificacion);
                data.setearParametros("@areaId",nuevoE.Area.Id);
                data.setearParametros("@correo",nuevoE.Correo);
                data.setearParametros("@fechaI",nuevoE.FechaIngreso);
                data.ejecutarConsulta();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                data.cerrarConexion();  
            }
        }

        public string validarCorreo(string primerN,string primerA, string dominioCorreo)
        {
            AccesoDatos dataCorreo = new AccesoDatos();
            string correoBase = $"{primerN}.{primerA}%@%{dominioCorreo}";
            int contador = 0;
            
            try
            {
                dataCorreo.setearConsulta($"SELECT COUNT(*) as Cantidad FROM Empleado WHERE Correo LIKE '{correoBase}'");
                dataCorreo.ejecutarLectura();

                if (dataCorreo.Lector.Read())
                {
                    contador = (int)dataCorreo.Lector["Cantidad"];
                }
                if (contador > 0 && dominioCorreo == "cidenet.com.co")
                {
                    correoBase = $"{primerN}.{primerA}{contador}@cidenet.com.co";
                }
                else if(contador > 0 && dominioCorreo == "cidenet.com.us")
                {
                    correoBase = $"{primerN}.{primerA}{contador}@cidenet.com.us";
                }else if (dominioCorreo == "cidenet.com.co")
                {
                    correoBase = $"{primerN}.{primerA}@cidenet.com.co";
                }
                else
                {
                    correoBase = $"{primerN}.{primerA}@cidenet.com.us";
                }
                return correoBase;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                dataCorreo.cerrarConexion();
            }
        }
        public bool validarId(string numeroId)
        {
            AccesoDatos dataCorreo = new AccesoDatos();
            bool idUnico;
            int contador = 0;
            
            try
            {
                dataCorreo.setearConsulta($"SELECT COUNT(*) as Cantidad FROM Empleado WHERE NumeroIdentificacion = '{numeroId}'");
                dataCorreo.ejecutarLectura();

                if (dataCorreo.Lector.Read())
                {
                    contador = (int)dataCorreo.Lector["Cantidad"];
                }
                if (contador == 0 )
                {
                    return idUnico = true;
                }

                return idUnico = false;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                dataCorreo.cerrarConexion();
            }
        }
        public void eliminarAriculo(Empleado eliminar)
        {
            AccesoDatos data = new AccesoDatos();
            try
            {
                data.setearConsulta("DELETE from Empleado WHERE Id = @id");
                data.setearParametros("@id", eliminar.Id);
                data.ejecutarConsulta();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                data.cerrarConexion();
            }
        }
    }
}
