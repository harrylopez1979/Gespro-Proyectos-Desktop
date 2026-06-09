using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
  public  class ListadoResumen
    {
        int referencia;
        string descripcion;
        int longitud;
        string uniMedida;
        int cant;
        double pesoTotal;
        string calidad;
        string tipoPerfil;

        public int Referencia
        {
            get { return referencia; }
            set { referencia = value; }
        }
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        public int Longitud
        {
            get { return longitud; }
            set { longitud = value; }
        }
        public string UniMedida
        {
            get { return uniMedida; }
            set { uniMedida = value; }
        }
        public int Cant
        {
            get { return cant; }
            set { cant = value; }
        }
        public double PesoTotal
        {
            get { return pesoTotal; }
            set { pesoTotal = value; }
        }
        public string Calidad
        {
            get { return calidad; }
            set { calidad = value; }
        }
        public string TipoPerfil
        {
            get { return tipoPerfil; }
            set { tipoPerfil = value; }
        }


        public ListadoResumen(int refe, string descri, int longi, string unid, int canti, double pesoT, string cali, string tipo)
        {
            Referencia = refe;
            Descripcion = descri;
            Longitud = longi;
            UniMedida = unid;
            Cant = canti;
            PesoTotal = pesoT;
            Calidad = cali;
            TipoPerfil = tipo;
        }

        private static List<ListadoResumen> datos;

        public ListadoResumen( string descri)
        {
           
            Descripcion = descri;
        }

        public static List<ListadoResumen> Instance()
        {
            if (datos == null)
            {
                datos = new List<ListadoResumen>();
            }

            return datos;
        }

        public List<ListadoResumen> Dato1 { get; set; }

    }
}
