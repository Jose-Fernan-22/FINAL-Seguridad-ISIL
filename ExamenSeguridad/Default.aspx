<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ExamenSeguridad.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Bienvenido al Sistema de Seguridad</h2>
    <p>Seleccione una zona para ingresar:</p>
    <hr />

    <a href="Admin/InicioAdmin.aspx" style="margin-right: 20px;">Ir a Zona Admin</a>
    <a href="Cliente/InicioCliente.aspx">Ir a Zona Cliente</a>
</asp:Content>
