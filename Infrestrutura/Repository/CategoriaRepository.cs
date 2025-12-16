using Dominio;
using Infrestrutura.Context;
using Infrestrutura.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrestrutura.Repository
{
    public class CategoriaRepository : RepositoryBase<Categoria>, ICategoriaRepository
    {
        private readonly SistemaContexto _contexto;

        public CategoriaRepository(SistemaContexto contexto) : base (contexto)
        {
            
        }
    }
}
