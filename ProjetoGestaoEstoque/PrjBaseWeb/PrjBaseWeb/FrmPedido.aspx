<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FrmPedido.aspx.cs" Inherits="PrjCalculadoraWeb.FrmPedido" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Pedido Loja de Bebidas XPTO</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table style="width: 700px">
                <tr>
                    <td colspan="2"><hr /></td>
                </tr>

                <tr>
                    <td colspan="2" style="text-align: center">
                        <asp:Label ID="lbtitulo" runat="server" style="font-size: x-large"
                            Text="Pedido Loja de Bebidas XPTO"></asp:Label>
                        <hr />
                    </td>
                </tr>

                <tr>
                    <td style="width: 20%">
                        <asp:Label ID="lbCliente" runat="server" Text="Cliente:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="comboClientes" runat="server" Width="200px"></asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lbFornecedor" runat="server" Text="Fornecedor:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="comboFornecedores" runat="server" Width="200px"
                            AutoPostBack="true" OnSelectedIndexChanged="comboFornecedores_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lbProduto" runat="server" Text="Produto:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="comboProdutos" runat="server" Width="250px"></asp:DropDownList>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
