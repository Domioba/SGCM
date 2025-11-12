<%@ Page Title="Confirmar Citas - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="ConfirmarCitas.aspx.cs" Inherits="SGCM.Administrativo.ConfirmarCitas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Confirmar Citas
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <asp:Label ID="lblBienvenida" runat="server" Font-Size="X-Large" Font-Bold="true"></asp:Label>
    
    <h2>Todas las Citas del Sistema</h2>
    <p>Desde aquí puedes confirmar o cancelar las citas programadas por los pacientes.</p>
    
    <asp:GridView ID="gvCitas" runat="server" AutoGenerateColumns="False" CssClass="grid-view" DataKeyNames="CitaID" OnRowCommand="gvCitas_RowCommand">
        <Columns>
            <asp:BoundField DataField="CitaID" HeaderText="ID Cita" />
            <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
            <asp:BoundField DataField="Medico" HeaderText="Médico" />
            <asp:BoundField DataField="Estado" HeaderText="Estado" />
            <asp:ButtonField CommandName="ConfirmarCita" Text="Confirmar" ButtonType="Button" ControlStyle-CssClass="btn btn-success btn-sm" />
            <asp:ButtonField CommandName="CancelarCita" Text="Cancelar" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-sm" />
        </Columns>
        <EmptyDataTemplate>
            <p>No hay citas registradas en el sistema.</p>
        </EmptyDataTemplate>
    </asp:GridView>
    <br />
    <!-- Etiqueta para mostrar mensajes de éxito o error -->
    <asp:Label ID="lblMensajeAdmin" runat="server" CssClass="error-message"></asp:Label>

</asp:Content>