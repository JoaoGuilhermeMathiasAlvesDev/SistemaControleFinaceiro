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
    public class PessoaRepository :RepositoryBase<Pessoa> ,IPessoaRepository
    {
        private readonly SistemaContexto _Contexto;

        public PessoaRepository(SistemaContexto contexto) : base(contexto)
        { 
        } 
    }
}
