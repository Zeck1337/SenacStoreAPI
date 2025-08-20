using System.ComponentModel.DataAnnotations;

namespace SenacStoreAPI.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        [Display(Name = "Nome do Produto")]
        public string? Nome { get; set; }
        [Required]
        [StringLength(200)]        
        public string? Descricao { get; set; }
        public int Nota { get; set; }
        public bool EhLancamento { get; set; }
        public double? Preco { get; set; }
        public string? Categoria { get; set; }



    }
}
