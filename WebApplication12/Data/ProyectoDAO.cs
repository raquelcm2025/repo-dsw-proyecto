using WebApplication12.Models;
//implementar mas cosas
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace WebApplication12.Data
{
    public class ProyectoDAO : IProyectoDAO
    {

        //almaceno cadena de conexion
        private readonly string _cn; //almacena cadena d conexion
        public ProyectoDAO(IConfiguration configuration)
        {
            //lo q usas en tu proyecto de cibertec
            _cn = configuration.GetConnectionString("cnProyecto")!;
        }

        public void Insertar(Proyecto p)
        {
            using (SqlConnection cn = new SqlConnection(_cn))
            {
                cn.Open();
                string sql = @"INSERT INTO Proyecto (CodigoInterno, Presupuesto, FechaInicio, DuracionSemanas, Estado)
                                VALUES (@cod, @pre, @fec, @dur, @est)"; 
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@cod", p.CodigoInterno);
                cmd.Parameters.AddWithValue("@pre", p.Presupuesto);
                cmd.Parameters.AddWithValue("@fec", p.FechaInicio);
                cmd.Parameters.AddWithValue("@dur", p.DuracionSemanas);
                cmd.Parameters.AddWithValue("@est", (int)p.Estado);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Proyecto> Listar()
        {
        var lista = new List<Proyecto>();
            using (SqlConnection cn = new SqlConnection(_cn))
            {
                cn.Open();
                string sql = @"SELECT ProyectoID, CodigoInterno, Presupuesto, FechaInicio, DuracionSemanas, Estado FROM Proyecto";
                SqlCommand cmd = new SqlCommand(sql, cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Proyecto
                    {
                        ProyectoID = (int)dr["ProyectoID"],
                        CodigoInterno = dr["CodigoInterno"].ToString()!,
                        Presupuesto = (decimal)dr["Presupuesto"],
                        FechaInicio = (DateTime)dr["FechaInicio"],
                        DuracionSemanas = (int)dr["DuracionSemanas"],
                        Estado = (EstadoProyecto)(int)dr["Estado"]
                    });
                }

            }
            return lista;
        }
    }
}
