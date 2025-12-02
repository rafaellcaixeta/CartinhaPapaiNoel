using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces
{
    public interface ICartinhaService
    {
        public void Adicionar(Cartinha cartinha);
        public List<Cartinha> ObterTodos();

    }
}
