using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ExamenFinalPLANTAS.CapaDatos
{
    public class Planta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public string Descripcion { get; set; }
        public string Imagen { get; set; }

        public int CategoriaId { get; set; }           
        public string CategoriaNombre { get; set; }    
    }
}