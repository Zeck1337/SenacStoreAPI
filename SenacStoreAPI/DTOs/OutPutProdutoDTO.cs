using System.ComponentModel.DataAnnotations;

namespace SenacStoreAPI.DTOs
{
    public class OutPutProdutoDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public int Nota { get; set; }
        public bool EhLancamento { get; set; }
        public double? Preco { get; set; }
        public string? Categoria { get; set; }

    }
}
