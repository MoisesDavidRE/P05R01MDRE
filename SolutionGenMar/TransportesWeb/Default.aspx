<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="TransportesWeb._Default" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle">Sistema de Transportes</h1>
            <p class="lead">Bienvenido al sistema. Seleccione el módulo que desea gestionar.</p>
        </section>

        <div class="row">
            <section class="col-md-4" aria-labelledby="camionesTitle">
                <h2 id="camionesTitle">Camiones</h2>
                <p>
                    Administre el registro, estado y mantenimiento del parque vehicular.
                </p>
                <p>
                    <a class="btn btn-default" href="Camiones.aspx">Ir a Camiones &raquo;</a>
                </p>
            </section>
            <section class="col-md-4" aria-labelledby="rutasTitle">
                <h2 id="rutasTitle">Rutas</h2>
                <p>
                    Consulte y asigne los trayectos y destinos disponibles para los viajes.
                </p>
                <p>
                    <a class="btn btn-default" href="Rutas.aspx">Ir a Rutas &raquo;</a>
                </p>
            </section>
            <section class="col-md-4" aria-labelledby="choferesTitle">
                <h2 id="choferesTitle">Choferes</h2>
                <p>
                    Controle la información, licencias y disponibilidad de los conductores.
                </p>
                <p>
                    <a class="btn btn-default" href="Choferes.aspx">Ir a Choferes &raquo;</a>
                </p>
            </section>
        </div>
    </main>
</asp:Content>