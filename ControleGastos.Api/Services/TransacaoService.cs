using ControleGastos.Api.Data;
using ControleGastos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services
{
    public class TransacaoService
    {
        private readonly AppDbContext _context;

        public TransacaoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CriarAsync(Transacao transacao)
        {
            var pessoa = await _context.Pessoas.FindAsync(transacao.PessoaId)
                ?? throw new Exception("Pessoa não encontrada.");

            var categoria = await _context.Categorias.FindAsync(transacao.CategoriaId)
                ?? throw new Exception("Categoria não encontrada.");

            if (pessoa.Idade < 18 && transacao.Tipo == Transacao.TipoTransacao.Receita)
                throw new Exception("Menores de idade só podem registrar despesas.");

            if (categoria.Finalidade == Categoria.FinalidadeCategoria.Despesa &&
                transacao.Tipo == Transacao.TipoTransacao.Receita)
                throw new Exception("Categoria não permite receitas.");

            if (categoria.Finalidade == Categoria.FinalidadeCategoria.Receita &&
                transacao.Tipo == Transacao.TipoTransacao.Despesa)
                throw new Exception("Categoria não permite despesas.");

            if (transacao.Valor <= 0)
                throw new Exception("O valor da transação deve ser positivo.");

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();
        }
    }
}
