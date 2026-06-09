using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
    public class BaseRetalAlmacen
    {

        private int id_retal;
        private string descripMasterial;
        private int longMaterial;

        public int Id_retal
        {
            get { return id_retal; }
            set { id_retal = value; }
        }
        public string DescripMasterial
        {
            get { return descripMasterial; }
            set { descripMasterial = value; }
        }
        public int LongMaterial
        {
            get { return longMaterial; }
            set { longMaterial = value; }
        }


        public BaseRetalAlmacen(int id, string descrip, int longitud)
        {
            Id_retal = id;
            DescripMasterial = descrip;
            LongMaterial = longitud;
        }

    }
}
