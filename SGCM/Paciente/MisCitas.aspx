<%@ Page Title="Mis Citas - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="MisCitas.aspx.cs" Inherits="SGCM.Paciente.MisCitas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Mis Citas
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <asp:Label ID="lblBienvenida" runat="server" Font-Size="X-Large" Font-Bold="true"></asp:Label>
    
    <div class="actions-bar">
        <asp:Button ID="btnReservarNueva" runat="server" Text="Reservar Nueva Cita" CssClass="btn btn-primary" OnClick="btnReservarNueva_Click" />
    </div>

<h3>Próximas Citas</h3>
<asp:GridView ID="gvCitasFuturas" runat="server" AutoGenerateColumns="False" CssClass="grid-view" DataKeyNames="CitaID" OnRowCommand="gvCitasFuturas_RowCommand">
    <Columns>
        <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
        <asp:BoundField DataField="Medico" HeaderText="Médico" />
        <asp:BoundField DataField="Estado" HeaderText="Estado" />
        <asp:ButtonField CommandName="CancelarCita" Text="Cancelar" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-sm" />
    </Columns>
    <EmptyDataTemplate>
        <p>No tienes citas programadas.</p>
    </EmptyDataTemplate>
</asp:GridView>

    <h3>Citas Pasadas</h3>
    <asp:GridView ID="gvCitasPasadas" runat="server" AutoGenerateColumns="False" CssClass="grid-view" DataKeyNames="CitaID" OnRowCommand="gvCitasPasadas_RowCommand">
        <Columns>
            <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="Medico" HeaderText="Médico" />
            <asp:BoundField DataField="Estado" HeaderText="Estado" />
            <asp:ButtonField CommandName="VerHistorial" Text="Ver Historial" ButtonType="Button" ControlStyle-CssClass="btn btn-info btn-sm" />
        </Columns>
        <EmptyDataTemplate>
            <p>No tienes citas pasadas.</p>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>