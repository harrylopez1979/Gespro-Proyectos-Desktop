using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
   public class CalidadMateriales
    {

        private string codigo;
        private string descrip;

        
        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
   

        public string Descrip
        {
            get { return descrip; }
            set { descrip = value; }
        }

        public CalidadMateriales(string cod, string desc)
        {
            Codigo = cod;
            Descrip = desc;
        }


        public CalidadMateriales(string desc)
        {
            Descrip = desc;
        }

        public CalidadMateriales()
        {
            // TODO: Complete member initialization
        }

    }

   public class CategoriaCalidadMateriales
   {
       public int id_Material { get; set; }
       public string descripcionCma { get; set; }
       public List<CategoriaCalidadMateriales> CalidadMateriales { get; set; }
   }
}
