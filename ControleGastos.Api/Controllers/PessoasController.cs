using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/pessoas")]
    public class PessoasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PessoasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            return Ok(await _context.Pessoas.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();
            return Ok(pessoa);
        }

        [HttpGet("totais")]
        public async Task<IActionResult> ObterTotais(int pessoaId)
        {
            var pessoas = await _context.Pessoas
                .Include(p => p.Transacoes)
                .ToListAsync();

            var totaisPorPessoa = pessoas.Select(p => new TotaisPorPessoaDto
            {
                PessoaId = p.Id,
                Nome = p.Nome,
                TotalReceitas = p.Transacoes
                    .Where(t => t.Tipo == Transacao.TipoTransacao.Receita)
                    .Sum(t => t.Valor),

                TotalDespesas = p.Transacoes
                    .Where(t => t.Tipo == Transacao.TipoTransacao.Despesa)
                    .Sum(t => t.Valor)
            }).ToList();

            var totaisGerais = new TotaisGeraisDto
            {
                TotalReceitas = totaisPorPessoa.Sum(t => t.TotalReceitas),
                TotalDespesas = totaisPorPessoa.Sum(t => t.TotalDespesas)
            };

            return Ok(new
            {
                Pessoas = totaisPorPessoa,
                TotalGeral = totaisGerais
            });
        }
    }
}