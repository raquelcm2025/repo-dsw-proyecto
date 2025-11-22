using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication12.Models
{
    public enum EstadoProyecto
    {
        Pendiente,
        [Display(Name = "En Curso")]
        EnCurso, 
        Culminado
    }
    public class Proyecto
    {
        [Display(Name = "ID de Proyecto")]
        public int ProyectoID { get; set; }
        [Display(Name ="Código Interno")]
        [Required(ErrorMessage ="Este campo es obligatorio")]
        [Key] //único
        [RegularExpression("^[0-9A-Z]{6}$", ErrorMessage ="Solo se aceptan númerps y mayúsculas.")]
        public string CodigoInterno { get; set; }
        [Display(Name = "Presupuesto (S/.)")]
        [Required(ErrorMessage = "Este campo es obligatorio")]
        [Range(1000.00, 50000.00, ErrorMessage = "Permite valores entre 1000.00 y 50000.00")]
        public decimal Presupuesto { get; set; }
        [Display(Name = "Fecha de inicio")]
        [Required(ErrorMessage = "Este campo es obligatorio")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }
        [Display(Name = "Duración en semanas")]
        [Required(ErrorMessage = "Este campo es obligatorio")]
        [Range(4, 52, ErrorMessage = "Permite valores entre 4 y 52")]

        public int  DuracionSemanas { get; set; }
        [Required(ErrorMessage = "Este campo es obligatorio")]
        [Display(Name = "Estado")]
        public EstadoProyecto Estado { get; set; }

    }
}
