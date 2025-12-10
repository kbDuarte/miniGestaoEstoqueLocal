using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrjCalculadoraWeb.Classes

{
    [Serializable]
    public class Item : IComparable<Item>
    {

        private static int contador = 0;
        public Item()
        {
            Codigo = (++contador).ToString("D6");
        }

        public String Codigo { get; private set; }
        public Produto produto { get; set; }

        public int QuantidadeProduto { get; set; }

        int IComparable<Item>.CompareTo(Item other)
        {
            return Codigo.CompareTo(other.Codigo);
        }

    }
}