<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reporte.aspx.cs" Inherits="ExamenFinalPLANTAS.CapaVistas.Reporte" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="/css/Estilos.css" rel="stylesheet" />
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f8f9fb;
            padding: 20px;
        }

        h1 {
            text-align: center;
            color: #2c3e50;
        }

        .btn {
            display: inline-block;
            background: #3498db;
            color: white;
            padding: 10px 15px;
            text-decoration: none;
            border-radius: 6px;
            margin-bottom: 15px;
        }

        .btn:hover {
            background: #2980b9;
        }

        .styled-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .styled-grid th, .styled-grid td {
            border: 1px solid #ccc;
            padding: 10px;
            text-align: left;
        }

        .styled-grid th {
            background-color: #3498db;
            color: white;
        }
    </style>
</head>
<body>
     <div class="header">
     <h1>Vivero UH</h1>
     <p>Más de 50 años en el mercado siendo los mejores, destacandonos siempre por nuestro servicio y calidad. </p>
 </div>

 <div class="topnav">

     <a href="inicio.aspx">Inicio</a>
     <a href="Plantas.aspx">Plantas</a>
     <a href="Categorias.aspx">Categorias</a>
     <a href="Reporte.aspx">Reporte</a>

 </div>
    <form id="form1" runat="server">
        <h1>Reporte de Categorías y Cantidad de Plantas</h1>

        <asp:GridView ID="GridView1" runat="server" CssClass="styled-grid" AutoGenerateColumns="true"></asp:GridView>
    </form>
</body>
</html>
