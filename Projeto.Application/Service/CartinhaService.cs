using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Application.Service
{
    public class CartinhaService : ICartinhaService
    {
        private readonly ICartinhaRepository _cartinhaRepository;

        public CartinhaService(ICartinhaRepository cartinhaRepository)
        {
            _cartinhaRepository = cartinhaRepository;
        }
        public void Adicionar(Cartinha cartinha)
        {
            _cartinhaRepository.Adicionar(cartinha);
        }

        public List<Cartinha> ObterTodos()
        {
            var listaCartinha = _cartinhaRepository.ObterTodos();

            if (listaCartinha.Count == 0)
                throw new Exception("Nenhum aluno encontrado.");

            return _cartinhaRepository.ObterTodos();
        }
    }
}
