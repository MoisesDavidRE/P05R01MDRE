<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Rutas.aspx.cs" Inherits="TransportesWeb.Rutas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Gestión de Rutas</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; background-color: #f5f5f5; }
        .container { max-width: 1200px; margin: 0 auto; background-color: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
        h1 { color: #333; border-bottom: 3px solid #007bff; padding-bottom: 10px; }
        .filtros, .formulario { margin: 20px 0; padding: 15px; background-color: #f8f9fa; border-radius: 5px; }
        .filtros label, .formulario label { font-weight: bold; margin-right: 10px; display: block; margin-bottom: 5px; }
        .filtros select, .filtros input[type="button"], .filtros input[type="submit"] { padding: 8px 15px; border: 1px solid #ddd; border-radius: 4px; margin-right: 10px; }
        .filtros input[type="button"], .filtros input[type="submit"], .btn { background-color: #007bff; color: white; cursor: pointer; border: none; padding: 8px 15px; border-radius: 4px; }
        .btn:hover { background-color: #0056b3; }
        .btn-danger { background-color: #dc3545; }
        .btn-danger:hover { background-color: #c82333; }
        .btn-success { background-color: #28a745; }
        .btn-success:hover { background-color: #218838; }
        .gridview { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .gridview th { background-color: #007bff; color: white; padding: 12px; text-align: left; font-weight: bold; }
        .gridview td { padding: 10px; border-bottom: 1px solid #ddd; }
        .gridview tr:hover { background-color: #f8f9fa; }
        .gridview tr:nth-child(even) { background-color: #f9f9f9; }
        .badge { padding: 5px 10px; border-radius: 12px; font-size: 12px; font-weight: bold; }
        .badge-success { background-color: #28a745; color: white; }
        .badge-danger { background-color: #dc3545; color: white; }
        .info-mensaje { padding: 15px; margin: 20px 0; border-radius: 5px; text-align: center; }
        .info-mensaje.info { background-color: #d1ecf1; color: #0c5460; border: 1px solid #bee5eb; }
        .info-mensaje.error { background-color: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }
        .form-group { margin-bottom: 15px; }
        .form-control { width: 100%; padding: 8px; border: 1px solid #ccc; border-radius: 4px; box-sizing: border-box; }
        .acciones-col { white-space: nowrap; width: 150px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>🚛 Gestión de Rutas</h1>
            
            <asp:Panel ID="pnlListado" runat="server">
                <div class="filtros">
                    <label style="display:inline-block;">Filtrar por estado:</label>
                    <asp:DropDownList ID="ddlFiltro" runat="server">
                        <asp:ListItem Value="0" Selected="True">Todas</asp:ListItem>
                        <asp:ListItem Value="1">A Tiempo</asp:ListItem>
                        <asp:ListItem Value="2">Con Retraso</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Buscar" CssClass="btn" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn" OnClick="btnActualizar_Click" />
                    <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva Ruta" CssClass="btn btn-success" OnClick="btnNuevo_Click" style="float: right;" />
                </div>
                
                <asp:GridView ID="gvRutas" runat="server" 
                              CssClass="gridview" 
                              AutoGenerateColumns="False"
                              EmptyDataText="No se encontraron rutas registradas"
                              GridLines="None"
                              OnRowCommand="gvRutas_RowCommand"
                              DataKeyNames="IdRuta">
                    <Columns>
                        <asp:BoundField DataField="IdRuta" HeaderText="ID" />
                        <asp:BoundField DataField="IdChofer" HeaderText="ID Chofer" />
                        <asp:BoundField DataField="IdCamion" HeaderText="ID Camión" />
                        <asp:BoundField DataField="Origen" HeaderText="Origen" />
                        <asp:BoundField DataField="Destino" HeaderText="Destino" />
                        <asp:BoundField DataField="FechaSalida" HeaderText="Fecha Salida" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="FechaLlegada" HeaderText="Fecha Llegada" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class='badge <%# (bool)Eval("ATiempo") ? "badge-success" : "badge-danger" %>'>
                                    <%# (bool)Eval("ATiempo") ? "A tiempo" : "Con retraso" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha Registro" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="acciones-col">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("IdRuta") %>' CssClass="btn" />
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("IdRuta") %>' CssClass="btn btn-danger" OnClientClick="return confirm('¿Está seguro de eliminar esta ruta?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>

            <asp:Panel ID="pnlFormulario" runat="server" Visible="false" CssClass="formulario">
                <h2>Datos de la Ruta</h2>
                <asp:HiddenField ID="hdfIdRuta" runat="server" Value="0" />
                
                <div class="form-group">
                    <label>ID del Chofer:</label>
                    <asp:TextBox ID="txtIdChofer" runat="server" CssClass="form-control" TextMode="Number" required="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>ID del Camión:</label>
                    <asp:TextBox ID="txtIdCamion" runat="server" CssClass="form-control" TextMode="Number" required="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Origen:</label>
                    <asp:TextBox ID="txtOrigen" runat="server" CssClass="form-control" MaxLength="100" required="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Destino:</label>
                    <asp:TextBox ID="txtDestino" runat="server" CssClass="form-control" MaxLength="100" required="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Fecha y Hora de Salida:</label>
                    <asp:TextBox ID="txtFechaSalida" runat="server" CssClass="form-control" TextMode="DateTimeLocal" required="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Fecha y Hora de Llegada:</label>
                    <asp:TextBox ID="txtFechaLlegada" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                </div>
                <div class="form-group">
                    <asp:CheckBox ID="chkATiempo" runat="server" Text=" Llegó a tiempo" Checked="true" />
                </div>
                
                <div style="margin-top: 20px;">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn" OnClick="btnCancelar_Click" formnovalidate="true" />
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="info-mensaje">
                <asp:Label ID="lblMensaje" runat="server"></asp:Label>
            </asp:Panel>
        </div>
    </form>
</body>
</html>