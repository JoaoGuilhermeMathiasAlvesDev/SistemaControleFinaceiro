using Dominio.Entity;
using System.Collections.Generic;

namespace Dominio
{
    public class Pessoa : EntityBase
    {
        public string Nome { get; private set; }

        public int Idade { get; private set; }

        public ICollection<Transacao> Transacao { get; set; }

        public void AdicionarPessoa(string nome, int idade)
        {
            this.Nome = nome;
            this.Idade = idade;

            this.Transacao = new List<Transacao>();
        }

        public string AdicionarTransacoes(List<Transacao> transacaos)
        {
            if (transacaos == null || transacaos.Count == 0)
                return ("Você precisa informa  uma transação realizada .");

            foreach (var transacao in transacaos)
            {
                Transacao.Add(transacao);
            }

            return ("Transações realizada com sucesso!");
        }

        public void AtualizarPessoa(string nome, int idade)
        {
            this.Nome = nome;
            this.Idade = idade;
        }
    }
}
