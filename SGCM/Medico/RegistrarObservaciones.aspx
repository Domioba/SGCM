<%@ Page Title="Registrar Observaciones - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="RegistrarObservaciones.aspx.cs" Inherits="SGCM.Medico.RegistrarObservaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Registrar Observaciones
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <h2>Registrar Observaciones de la Consulta</h2>
    
    <div class="info-panel">
        <p><strong>Paciente:</strong> <asp:Label ID="lblNombrePaciente" runat="server" Text=""></asp:Label></p>
        <p><strong>Fecha y Hora de la Cita:</strong> <asp:Label ID="lblFechaCita" runat="server" Text=""></asp:Label></p>
    </div>

    <div class="form-group">
        <label for="txtDiagnostico">Diagnóstico:</label>
        <asp:TextBox ID="txtDiagnostico" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvDiagnostico" runat="server" ControlToValidate="txtDiagnostico" ErrorMessage="El diagnóstico es obligatorio." CssClass="field-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
    </div>

    <div class="form-group">
        <label for="txtTratamiento">Tratamiento:</label>
        <asp:TextBox ID="txtTratamiento" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvTratamiento" runat="server" ControlToValidate="txtTratamiento" ErrorMessage="El tratamiento es obligatorio." CssClass="field-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
    </div>

    <div class="form-group">
        <label for="txtObservaciones">Observaciones Adicionales:</label>
        <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Observaciones" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
    <asp:Button ID="btnVolver" runat="server" Text="Volver a la Agenda" CssClass="btn btn-secondary" OnClick="btnVolver_Click" CausesValidation="false" />
    <br /><br />
    <asp:Label ID="lblMensaje" runat="server" CssClass="error-message"></asp:Label>

</asp:Content>