using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace SenacStoreAPI.DTOs
{
    public class InputProdutoDTO
    {
        [Required(ErrorMessage ="Nome Obrigatorio !!")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "Descrição!!")]

        public string? Descricao { get; set; }
        [Required(ErrorMessage = "Sua Nota deve ser de 1 a 5")]
        [Range(1 , 5, ErrorMessage = "Nota deve ser entre 0 e 5")]
        public int Nota { get; set; }
        [Required(ErrorMessage = "É um lançamento?")]
        public bool EhLancamento { get; set; }
        [Required(ErrorMessage = "Preço Obrigatório")]
        public string? Preco { get; set; }        
        public string? Categoria { get; set; }


    }
}
