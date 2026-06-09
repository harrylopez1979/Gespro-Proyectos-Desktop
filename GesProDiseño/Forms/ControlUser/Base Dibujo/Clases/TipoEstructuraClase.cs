using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
    public class TipoEstructuraClase
    {
        private int id_TipoEstructura;
        public int Id_TipoEstructura
        {
            get { return id_TipoEstructura; }
            set { id_TipoEstructura = value; }
        }

        private string descripcion;
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        private string sigla;
        public string Sigla
        {
            get { return sigla; }
            set { sigla = value; }
        }
    }
}