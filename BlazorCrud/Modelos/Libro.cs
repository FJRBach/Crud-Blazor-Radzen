using System.ComponentModel.DataAnnotations;

namespace BlazorCrud.Modelos
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "El Título es obligatorio")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "La Descripción es obligatoria")]
        public string Descripcion { get; set; }
        [Required(ErrorMessage = "El Autor es obligatorio")]
        public string Autor { get; set; }
        [Required(ErrorMessage = "La Cantidad de Páginas es obligatoria")]
        public int Paginas { get; set; }
        [Required(ErrorMessage = "El Precio es obligatorio")]
        public int Precio { get; set; }        
        public DateTime FechaCreacion { get; set; }

    }
}
