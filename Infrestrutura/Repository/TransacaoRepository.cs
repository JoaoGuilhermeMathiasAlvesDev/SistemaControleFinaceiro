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
    public class TransacaoRepository:RepositoryBase<Transacao>,ITransacaoRepository
    {
        private readonly SistemaContexto _contexto;

        public TransacaoRepository(SistemaContexto contexto) : base(contexto) { 
        
           
        }
    }
}
