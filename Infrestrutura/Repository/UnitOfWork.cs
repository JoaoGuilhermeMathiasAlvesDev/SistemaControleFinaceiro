using Dominio;
using Infrestrutura.Context;
using Infrestrutura.Interface;
using Microsoft.EntityFrameworkCore.Storage;

public class UnitOfWork : IUnitOfWork
{
    private readonly SistemaContexto _context;
    private IDbContextTransaction _transaction;

    public IRepositoryBase<Pessoa> Pessoas { get; }
    public IRepositoryBase<Categoria> Categorias { get; }
    public IRepositoryBase<Transacao> Transacoes { get; }

    public UnitOfWork(
        SistemaContexto context,
        IRepositoryBase<Pessoa> pessoaRepo,
        IRepositoryBase<Categoria> categoriaRepo,
        IRepositoryBase<Transacao> transacaoRepo)
    {
        _context = context;
        Pessoas = pessoaRepo;
        Categorias = categoriaRepo;
        Transacoes = transacaoRepo;
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        await _context.SaveChangesAsync();
        await _transaction.CommitAsync();
    }

    public async Task RollbackAsync()
    {
        await _transaction.RollbackAsync();
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}