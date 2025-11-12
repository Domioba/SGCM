<%@ Page Title="Gestionar Horarios - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="GestionarHorarios.aspx.cs" Inherits="SGCM.Administrativo.GestionarHorarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Gestión de Horarios
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <asp:Label ID="lblBienvenida" runat="server" Font-Size="X-Large" Font-Bold="true"></asp:Label>
    
    <h2>Gestión de Horarios Médicos</h2>
    <p>Administra los horarios de atención de los médicos del centro.</p>

    <asp:Button ID="btnMostrarPanelNuevo" runat="server" Text="Añadir Nuevo Horario" CssClass="btn btn-primary" OnClick="btnMostrarPanelNuevo_Click" />
    <br /><br />

    <!-- Panel para añadir un nuevo horario -->
    <asp:Panel ID="pnlNuevoHorario" runat="server" CssClass="form-panel" Visible="false">
        <h3>Añadir Nuevo Horario</h3>
        <div class="form-group-inline">
            <label>Médico:</label>
            <asp:DropDownList ID="ddlMedicoNuevo" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="form-group-inline">
            <label>Día:</label>
            <asp:DropDownList ID="ddlDiaNuevo" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="form-group-inline">
            <label>Hora Inicio:</label>
            <asp:TextBox ID="txtHoraInicioNuevo" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
        </div>
        <div class="form-group-inline">
            <label>Hora Fin:</label>
            <asp:TextBox ID="txtHoraFinNuevo" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
        </div>
        <div class="form-group-inline">
            <label>Intervalo (min):</label>
            <asp:TextBox ID="txtIntervaloNuevo" runat="server" CssClass="form-control" TextMode="Number">30</asp:TextBox>
        </div>
        <asp:Button ID="btnGuardarNuevo" runat="server" Text="Guardar Horario" CssClass="btn btn-success" OnClick="btnGuardarNuevo_Click" />
        <asp:Button ID="btnCancelarNuevo" runat="server" Text="Cancelar" CssClass="btn btn-secondary" OnClick="btnCancelarNuevo_Click" CausesValidation="false" />
    </asp:Panel>

    <h3>Horarios Existentes</h3>
    <asp:GridView ID="gvHorarios" runat="server" AutoGenerateColumns="False" CssClass="grid-view" DataKeyNames="HorarioID,DiaSemana" OnRowEditing="gvHorarios_RowEditing" OnRowCancelingEdit="gvHorarios_RowCancelingEdit" OnRowUpdating="gvHorarios_RowUpdating" OnRowDeleting="gvHorarios_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Medico" HeaderText="Médico" ReadOnly="True" />
            <asp:TemplateField HeaderText="Día Semana">
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlDiaEditar" runat="server" CssClass="form-control"></asp:DropDownList>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblDia" runat="server" Text='<%# Eval("DiaSemanaNombre") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Hora Inicio">
                <EditItemTemplate>
                    <asp:TextBox ID="txtHoraInicioEditar" runat="server" CssClass="form-control" TextMode="Time" Text='<%# Eval("HoraInicio", "{0:HH:mm}") %>'></asp:TextBox>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblHoraInicio" runat="server" Text='<%# Eval("HoraInicio", "{0:HH:mm}") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Hora Fin">
                <EditItemTemplate>
                    <asp:TextBox ID="txtHoraFinEditar" runat="server" CssClass="form-control" TextMode="Time" Text='<%# Eval("HoraFin", "{0:HH:mm}") %>'></asp:TextBox>
                </EditItemTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblHoraFin" runat="server" Text='<%# Eval("HoraFin", "{0:HH:mm}") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="IntervaloMinutos" HeaderText="Intervalo (min)" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-sm" />
        </Columns>
    </asp:GridView>

</asp:Content>