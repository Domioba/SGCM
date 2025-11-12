<%@ Page Title="Reservar Cita - SGCM" Language="C#" MasterPageFile="~/MasterPages/Site.master" AutoEventWireup="true" CodeBehind="ReservarCita.aspx.cs" Inherits="SGCM.Paciente.ReservarCita" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" Runat="Server">
    Reservar Cita
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" Runat="Server">
    <h2>Reservar Nueva Cita</h2>

    <div class="form-group">
        <label for="ddlEspecialidades">1. Seleccione una Especialidad:</label>
        <asp:DropDownList ID="ddlEspecialidades" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlEspecialidades_SelectedIndexChanged">
            <asp:ListItem Text="-- Seleccione --" Value=""></asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="form-group">
        <label for="ddlMedicos">2. Seleccione un Médico:</label>
        <asp:DropDownList ID="ddlMedicos" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMedicos_SelectedIndexChanged" Enabled="false">
            <asp:ListItem Text="-- Primero seleccione una especialidad --" Value=""></asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="form-group">
        <label for="calFechaCita">3. Seleccione una Fecha:</label>
        <asp:Calendar ID="calFechaCita" runat="server" OnSelectionChanged="calFechaCita_SelectionChanged" CssClass="calendar-control"></asp:Calendar>
    </div>

    <div class="form-group">
        <label for="ddlHorasDisponibles">4. Seleccione una Hora Disponible:</label>
        <asp:DropDownList ID="ddlHorasDisponibles" runat="server" CssClass="form-control" Enabled="false">
            <asp:ListItem Text="-- Seleccione médico y fecha --" Value=""></asp:ListItem>
        </asp:DropDownList>
    </div>
    
    <div class="form-group">
        <label for="txtMotivo">Motivo de la cita (opcional):</label>
        <asp:TextBox ID="txtMotivo" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
    </div>

    <asp:Button ID="btnReservar" runat="server" Text="Confirmar Reserva" CssClass="btn btn-primary" OnClick="btnReservar_Click" />
    <br /><br />
    <asp:Label ID="lblMensaje" runat="server" CssClass="error-message"></asp:Label>

</asp:Content>