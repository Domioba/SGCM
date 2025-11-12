<%@ Page Title="Agenda Médica - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="AgendaMedica.aspx.cs" Inherits="SGCM.Medico.AgendaMedica" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Agenda Médica
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <asp:Label ID="lblBienvenida" runat="server" Font-Size="X-Large" Font-Bold="true"></asp:Label>
    
    <h2>Mi Agenda de Citas</h2>
    <p>Aquí puedes ver tus citas programadas y registrar las observaciones de cada consulta.</p>
    
    <asp:GridView ID="gvAgenda" runat="server" AutoGenerateColumns="False" CssClass="grid-view" DataKeyNames="CitaID,PacienteID" OnRowCommand="gvAgenda_RowCommand">
        <Columns>
            <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
            <asp:BoundField DataField="Estado" HeaderText="Estado" />
            <asp:ButtonField CommandName="RegistrarObservaciones" Text="Registrar / Ver Observaciones" ButtonType="Button" ControlStyle-CssClass="btn btn-primary btn-sm" />
        </Columns>
        <EmptyDataTemplate>
            <p>No tienes citas programadas.</p>
        </EmptyDataTemplate>
    </asp:GridView>

</asp:Content>