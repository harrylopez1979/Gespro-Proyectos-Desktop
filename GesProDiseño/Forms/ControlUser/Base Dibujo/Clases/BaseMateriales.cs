using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
    public class BaseMateriales
    {
        public int id_Material { get; set; }
        public string descripcionCma { get; set; }
        public string descripcionTekla { get; set; }
        public double peso_m { get; set; }
        public int longitud { get; set; }
        public string undMedidad { get; set; }
        public int calidadMaterial { get; set; }
        public int tipoPerfil { get; set; }
        public int corte { get; set; }

       

    }

    public class CategoriaBaseMateriales
    {
        public int id_Material { get; set; }
        public string descripcionCma { get; set; }
        public List<CategoriaBaseMateriales> CalidadMateriales { get; set; }
    }

    public class ParametrosCorte
    {
        private int idCorte;
        public int IdCorte
        {
            get { return idCorte; }
            set { idCorte = value; }
        }

        private int despunte;
        public int Despunte
        {
            get { return despunte; }
            set { despunte = value; }
        }

        private int espesor;
        public int Espesor
        {
            get { return espesor; }
            set { espesor = value; }
        }

    }
}
