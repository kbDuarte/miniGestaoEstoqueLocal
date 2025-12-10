using PrjFaturamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrjCalculadoraWeb.Classes
{
        [Serializable]
    public class Pedido
    {
        public Cliente cliente { get; private set; }

        public Usuario Responsavel;

        public List<Item> Itens;

        public Pedido(Cliente cliente, Usuario responsavel)
        {
            Responsavel = responsavel;
            this.cliente = cliente;
            this.Itens = new List<Item>();
            
        }

        public void Add(Item item)
        {
            Itens.Add(item);
        }

        public bool Remove(Item item)
        {
            if(Itens != null)
            {
                return Itens.Remove(item);

            }

            return false;
        }

        public Decimal Total()
        {
            Decimal total = 0m;
            foreach(Item item in Itens)
            {
                total += item.produto.Preco * item.QuantidadeProduto;
            }

            return total;
        }


    }
}