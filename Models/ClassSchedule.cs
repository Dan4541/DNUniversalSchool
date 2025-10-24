using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNUniversalSchool.Models
{
    public class ClassSchedule
    {
        public int ClassScheduleId { get; set; }

        [Required]
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        [Required(ErrorMessage = "El Día es Obligatorio.")]
        [StringLength(12)]
        public string Day { get; set; }

        [Required(ErrorMessage = "La Hora de Inicio es Obligatoria.")]
        [DataType(DataType.Time)]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "La Hora de Fin es Obligatoria.")]
        [DataType(DataType.Time)]
        public DateTime EndTime { get; set; }

        [Required(ErrorMessage = "El Aula es Obligatoria.")]
        [StringLength(20)]
        public string Classroom { get; set; }

        [StringLength(20)]
        public string Period { get; set; } // e.g., "2025 - 1"
        public bool IsActive { get; set; } = true;
    }
}
