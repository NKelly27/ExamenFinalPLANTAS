<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="inicio.aspx.cs" Inherits="ExamenFinalPLANTAS.CapaVistas.inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" integrity="sha512-..." crossorigin="anonymous" referrerpolicy="no-referrer" />
    <title></title>
</head>
<body>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            font-family: Arial;
            padding: 10px;
            background: #f1f1f1;
        }

        /* Header/Blog Title */
        .header {
            padding: 30px;
            text-align: center;
            background: white;
        }

            .header h1 {
                font-size: 50px;
            }

        /* Style the top navigation bar */
        .topnav {
            overflow: hidden;
            background-color: #333;
        }

            /* Style the topnav links */
            .topnav a {
                float: left;
                display: block;
                color: #f2f2f2;
                text-align: center;
                padding: 14px 16px;
                text-decoration: none;
            }

                /* Change color on hover */
                .topnav a:hover {
                    background-color: #ddd;
                    color: black;
                }

        /* Create two unequal columns that floats next to each other */
        /* Left column */
        .leftcolumn {
            float: left;
            width: 75%;
        }

        /* Right column */
        .rightcolumn {
            float: left;
            width: 25%;
            background-color: #f1f1f1;
            padding-left: 20px;
        }

        /* Fake image */
        .fakeimg {
            background-color: #aaa;
            width: 100%;
            padding: 20px;
        }

        /* Add a card effect for articles */
        .card {
            background-color: white;
            padding: 20px;
            margin-top: 20px;
        }

        /* Clear floats after the columns */
        .row::after {
            content: "";
            display: table;
            clear: both;
        }

        /* Footer */
        .footer {
            padding: 20px;
            text-align: center;
            background: #ddd;
            margin-top: 20px;
        }

        /* Responsive layout - when the screen is less than 800px wide, make the two columns stack on top of each other instead of next to each other */
        @media screen and (max-width: 800px) {
            .leftcolumn, .rightcolumn {
                width: 100%;
                padding: 0;
            }
        }

        /* Responsive layout - when the screen is less than 400px wide, make the navigation links stack on top of each other instead of next to each other */
        @media screen and (max-width: 400px) {
            .topnav a {
                float: none;
                width: 100%;
            }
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

        <div class="row">
            <div class="leftcolumn">
                <div class="card">
                    <h2>Nuestra Historia: 50 Años Cuidando los Ecosistemas</h2>
                    <h5>Agosto 8, 2025</h5>
                    <img src="/Imagenes/imagen1.png" alt="Foto del vivero" style="height: 601px; width: 100%; object-fit: cover;">
                    <p>
                        En el corazón del exuberante paisaje costarricense, donde el aire huele a tierra fértil y el canto de las aves es la banda sonora diaria, floreció hace más de medio siglo un sueño familiar: Vivero UH. Fundado con la visión de un apasionado jardinero y el arduo trabajo de sus seres queridos, este rincón verde comenzó como un modesto semillero, cultivando con esmero las primeras esperanzas que echarían raíces profundas en la comunidad.

A lo largo de los años, Vivero UH se convirtió en un legado transmitido de generación en generación. Cada miembro de la familia aportó su amor por la naturaleza y su dedicación al cuidado de las plantas, aprendiendo los secretos de la tierra y perfeccionando el arte de la jardinería. Las risas de los niños correteando entre los almácigos se mezclaron con los consejos sabios de los mayores, creando un ambiente de calidez y tradición que aún hoy se respira en cada rincón del vivero.
                    </p>
                    <p>
                        Testigo del crecimiento de la región, Vivero UH ha acompañado a innumerables familias en la creación de sus propios paraísos verdes, ofreciendo no solo una amplia variedad de plantas ornamentales, frutales y de follaje, sino también el conocimiento y la experiencia acumulada durante más de 50 años. Cada hoja, cada flor, cada árbol que sale de sus puertas lleva consigo la historia de una familia comprometida con la calidad y el amor por la naturaleza.

Hoy, Vivero UH sigue siendo un punto de encuentro para los amantes de las plantas, un lugar donde la tradición se une a la innovación para ofrecer las mejores opciones para embellecer hogares y jardines. Al cruzar sus puertas, los visitantes no solo encuentran una gran diversidad de especies, sino también la calidez de una familia que ha dedicado su vida a cultivar la belleza y a compartir la alegría de ver crecer la vida. Vivero UH: más que un vivero, un pedazo de historia familiar floreciendo en Costa Rica.



                    </p>
                </div>
            </div>
            <div class="rightcolumn">
                <div class="card">
                    <h2>Contactenos</h2>
                    <img src="/Imagenes/imagen2.png" alt="Logo del vivero" style="height: 368px; width: 384px;">
                    <br />
                    <p><i class="fa-solid fa-user"></i>@ViveroUH</p>
                    <p><i class="fa-solid fa-phone"></i>+506 8793 6900</p>
                    <p><i class="fa-solid fa-envelope"></i>vivero@uh.com</p>
                </div>
            </div>
        </div>

        <div class="footer">
            <h2>Contactenos, estamos para servirle</h2>
        </div>

    </body>
</style>

</html>