//definir codsas model y collection generic
using WebApplication12.Models;
using System.Collections.Generic;

namespace WebApplication12.Data
{
    public interface IProyectoDAO
    {
        List<Proyecto> Listar(); 
        void Insertar (Proyecto p);
    }
}
