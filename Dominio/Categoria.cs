using Dominio.Entity;
using Dominio.Enun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Categoria : EntityBase
    {
        public string Descricao { get;private set; } = string.Empty;

        // Enum para Finalidade: Despesa, Receita, Ambas
        public Finalidade Finalidade { get;private set; }

        public void AdiconarOuAtualizarCategoria(string descricao, Finalidade finalidade)
        {
            Descricao = descricao;
            Finalidade = finalidade;
        }
       
    }
}
