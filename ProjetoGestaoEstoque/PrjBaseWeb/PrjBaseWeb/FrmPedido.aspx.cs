using PrjCalculadoraWeb.Classes;
using PrjFaturamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PrjCalculadoraWeb
{
    public partial class FrmPedido : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Usuario usuario = new Usuario("Kauan", "478.720.338/01", "kauan.camilla", 'A');
                Session["usuario"] = usuario;

                if (Session["usuario"] == null)
                {
                    Response.Redirect("Login.aspx", true);
                    return;
                }

                usuario = (Usuario)Session["usuario"];

                // Carrega clientes
                List<Cliente> clientes = Cliente.Lista();
                List<string> cnpjs = clientes.Select(c => c.Cnpj).ToList();
                List<string> nomes = clientes.Select(c => c.NomeFantasia).ToList();
                Util.MontaCombo(comboClientes, cnpjs, nomes, "Selecione");

                // Carrega fornecedores
                Fornecedor fornecedor = new Fornecedor("", "", "", "", "");
                List<Fornecedor> fornecedores = fornecedor.Lista();
                List<string> cnpjsF = fornecedores.Select(f => f.Cnpj).ToList();
                List<string> nomesF = fornecedores.Select(f => f.NomeFantasia).ToList();
                Util.MontaCombo(comboFornecedores, cnpjsF, nomesF, "Selecione");
            }
        }

        protected void comboFornecedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cnpjSelecionado = comboFornecedores.SelectedValue;
            if (cnpjSelecionado == "0")
            {
                comboProdutos.Items.Clear();
                comboProdutos.Items.Add(new ListItem("Selecione um fornecedor", "0"));
                return;
            }

            // Carrega produtos do fornecedor selecionado
            List<Produto> produtos = Serializa.DesserializaProduto(Produto.nomeArquivo);
            List<Produto> produtosFornecedor = produtos
                .Where(p => p.fornecedor.Cnpj == cnpjSelecionado)
                .ToList();

            List<string> codigos = produtosFornecedor.Select(p => p.Codigo).ToList();
            List<string> nomes = produtosFornecedor.Select(p => p.Nome).ToList();

            Util.MontaCombo(comboProdutos, codigos, nomes, "Selecione");
        }
    }
}
