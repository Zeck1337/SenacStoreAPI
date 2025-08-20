using Microsoft.AspNetCore.Mvc;
using SenacStoreAPI.DTOs;
using SenacStoreAPI.Interface;
using SenacStoreAPI.Models;
using SenacStoreAPI.Repositorio;

namespace SenacStoreAPI.Controllers
{
    public class ProdutoController:ControllerBase
    {
        //encadamento de dependência
        private readonly IProduto _produtoRepositorio;
        //construtor
        public ProdutoController(IProduto produtoRepositorio)
        {
            _produtoRepositorio = produtoRepositorio;
        }

        //Post /api/produto 
        [HttpPost("Post")]
        public async Task<ActionResult> Post([FromBody] InputProdutoDTO dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Nota = dto.Nota,
                EhLancamento = dto.EhLancamento,
                Preco = Convert.ToDouble(dto.Preco),
                Categoria = dto.Categoria
            };
            await _produtoRepositorio.AddAsync(produto);
            return Ok(produto);
        }

        //Get /api/produto  
        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAllAsync()
        {
            var produtos = await _produtoRepositorio.GetAllAsync();
            var resultado = new List<OutPutProdutoDTO>();

            foreach (var produto in produtos)
            {
                resultado.Add(new OutPutProdutoDTO
                {
                    Id = produto.Id,
                    Nome = produto.Nome,
                    Descricao = produto.Descricao,
                    Nota = produto.Nota,
                    EhLancamento = produto.EhLancamento,
                    Preco = produto.Preco,
                    Categoria = produto.Categoria   
                });
            }
            return Ok(resultado);

        }
        // Get por Id no endpoint /api/produto/{id} 
     
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var produto = await _produtoRepositorio.GetByIdAsync(id);
            var resultado = new OutPutProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Nota = produto.Nota,
                EhLancamento = produto.EhLancamento,
                Preco = produto.Preco,
                Categoria = produto.Categoria
            };
            return Ok(resultado);
        }

     
        [HttpPut("Update")]
        public async Task<ActionResult> Put(int id, [FromBody] InputProdutoDTO dto)
        {
            // Busca o produto existente
            var produto = await _produtoRepositorio.GetByIdAsync(id);
            if (produto == null)
            {
                return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." });
            }

            // Atualiza os campos
            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;
            produto.Nota = dto.Nota;
            produto.EhLancamento = dto.EhLancamento;
            produto.Preco = Convert.ToDouble(dto.Preco);
            produto.Categoria = dto.Categoria;

            // Salva as alterações
            await _produtoRepositorio.UpdateAsync(produto);

            return Ok(produto);
        }

        //Delete /api/produto/{id}
        
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _produtoRepositorio.DeleteAsync(id);
            return Ok();
        }


    }
}
