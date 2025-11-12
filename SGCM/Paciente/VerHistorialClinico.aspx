<%@ Page Title="Historial Clínico - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="VerHistorialClinico.aspx.cs" Inherits="SGCM.Paciente.VerHistorialClinico" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Historial Clínico
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <h2>Historial de la Consulta</h2>

    <asp:Panel ID="pnlHistorial" runat="server" CssClass="info-panel">
        <div class="form-group">
            <label>Paciente:</label>
            <asp:Label ID="lblNombrePaciente" runat="server" Text="" Font-Bold="true"></asp:Label>
        </div>
        <div class="form-group">
            <label>Médico:</label>
            <asp:Label ID="lblNombreMedico" runat="server" Text="" Font-Bold="true"></asp:Label>
        </div>
        <div class="form-group">
            <label>Fecha y Hora de la Cita:</label>
            <asp:Label ID="lblFechaCita" runat="server" Text=""></asp:Label>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlObservaciones" runat="server" Visible="false">
        <h3>Observaciones del Médico</h3>
        <div class="form-group">
            <label for="lblDiagnostico">Diagnóstico:</label>
            <asp:Label ID="lblDiagnostico" runat="server" Text="" CssClass="historial-texto"></asp:Label>
        </div>
        <div class="form-group">
            <label for="lblTratamiento">Tratamiento:</label>
            <asp:Label ID="lblTratamiento" runat="server" Text="" CssClass="historial-texto"></asp:Label>
        </div>
        <div class="form-group">
            <label for="lblObservaciones">Observaciones Adicionales:</label>
            <asp:Label ID="lblObservaciones" runat="server" Text="" CssClass="historial-texto"></asp:Label>
        </div>
    </asp:Panel>

    <asp:Label ID="lblMensaje" runat="server" CssClass="error-message"></asp:Label>
    
    <br />
    <asp:Button ID="btnVolver" runat="server" Text="Volver a Mis Citas" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />

</asp:Content>