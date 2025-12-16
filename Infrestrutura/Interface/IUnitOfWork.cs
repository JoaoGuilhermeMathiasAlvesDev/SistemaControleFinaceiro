using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrestrutura.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryBase<Pessoa> Pessoas { get; }
        IRepositoryBase<Categoria> Categorias { get; }
        IRepositoryBase<Transacao> Transacoes { get; }


        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
