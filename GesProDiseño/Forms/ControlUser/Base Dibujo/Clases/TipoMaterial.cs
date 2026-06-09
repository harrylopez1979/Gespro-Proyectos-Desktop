using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
   public class TipoMaterial
    {
        private string nomenclatura;

        private string descripcion;

        public string Nomenclatura
        {
            get { return nomenclatura; }
            set { nomenclatura = value; }
        }

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        public TipoMaterial(string nomen, string descri)
        {
            Nomenclatura = nomen;
            Descripcion = descri;
        }

        public TipoMaterial()
        {
            // TODO: Complete member initialization
        }
    }


   public class TipoPerfil
   {
       public int Id_Tipo_Perfil { get; set; }
       public string Nomenclatura { get; set; }
       public List<TipoPerfil> TipoPerf { get; set; }
   }
}
