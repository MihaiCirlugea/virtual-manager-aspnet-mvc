using System.ComponentModel.DataAnnotations;

namespace PAW_PROJECT.Models
{
    public class Eticheta
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Denumire { get; set; } = string.Empty;

        public virtual ICollection<Activitate> Activitati { get; set; } = new List<Activitate>();
    }
}