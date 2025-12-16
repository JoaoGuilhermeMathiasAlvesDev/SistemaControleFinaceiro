using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrestrutura.Interface
{
    public interface IRepositoryBase<T> where T : class

    {
        Task AdicionarAsync(T entity);
        Task AtualizarAsync(T entity);
        Task<T?> ObterPorIdAsync(int id);
        Task<List<T>> ObterTodosAsync(int pagina, int tamanhoPagina);
        Task RemoverAsync(T entity);

    }
}
