using Infrestrutura.Context;
using Infrestrutura.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrestrutura.Repository
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class

    {
        private readonly SistemaContexto _contexto;

        public RepositoryBase(SistemaContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task AdicionarAsync(T entity)
        {
            await _contexto.Set<T>().AddAsync(entity);
        }

        public Task AtualizarAsync(T entity)
        {
            _contexto.Set<T>().Update(entity);
            return Task.CompletedTask;
        }

        public async Task<T?> ObterPorIdAsync(int id)
        {
            return await _contexto.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> ObterTodosAsync(int pagina, int tamanhoPagina)
        {
            return await _contexto.Set<T>()
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
        }

        public Task RemoverAsync(T entity)
        {
            _contexto.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }

    }
}
