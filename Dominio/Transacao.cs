using Dominio.Entity;
using Dominio.Enun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Transacao :EntityBase
    {
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; } 
      
        public TipoTransacao Tipo { get; set; }
      
        public int CategoriaId { get;private set; }
        public Categoria Categoria { get;private set; } = null!;
    
        public int PessoaId { get;private set; }
        public Pessoa Pessoa { get; private set; } = null!;

        public void AdiconarTransacao(string descricao, decimal valor,int categoriaId,int pessoaId, TipoTransacao tipoTransacao)
        {
            Descricao = descricao;
            Valor = valor;
            Tipo = tipoTransacao;
            CategoriaId = categoriaId;
            PessoaId = pessoaId;
        }

        public void AtualizarTransacao(string descricao,decimal valor,int categoriaId,TipoTransacao tipoTransacao)
        {
            Descricao = descricao;
            Valor = valor;
            Tipo = tipoTransacao;
            CategoriaId= categoriaId;
        }
    }
}
