using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
   public class ListadoGenPartes
    {
        int id;
        string posicion;
        double ancho;
        double longitud;
        double area;
        int cantidad;
        double peso;
        double pesoSolda;
        int tipo;
        string plano;
        private int id_Listado;

        private List<ListadoGenPartes> datosListado;


        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Plano
        {
            get { return plano; }
            set { plano = value; }
        }

        public string Posicion
        {
            get { return posicion; }
            set { posicion = value; }
        }

        public double Ancho
        {
            get { return ancho; }
            set { ancho = value; }
        }

        public double Longitud
        {
            get { return longitud; }
            set { longitud = value; }
        }

        public double Area
        {
            get { return area; }
            set { area = value; }
        }

        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        public double Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        public double PesoSolda
        {
            get { return pesoSolda; }
            set { pesoSolda = value; }
        }
        public int Tipo
        {
          get { return tipo; }
          set { tipo = value; }
        }

        public int Id_Listado
        {
            get { return id_Listado; }
            set { id_Listado = value; }
        } 


        

        public List<ListadoGenPartes> DatosListado
        {
            get { return datosListado; }
            set { datosListado = value; }
        }

        public ListadoGenPartes(int id_base, string plan, string pos, double anch, double longi, double are, int cant, double pes, double pesSol, int tip  )
        {
            Id = id_base;
            Plano = plan;
            Posicion = pos;
            Ancho = anch;
            Longitud = longi;
            Area = are;
            Cantidad = cant;
            Peso = pes;
            PesoSolda = pesSol;
            Tipo = tip;
        }

        public ListadoGenPartes()
        {
            // TODO: Complete member initialization
        }
        
    }


   public class descripList
   {

       int posCon;
       string posicion;
       string descripcion;
       double ancho;
       double largo;
       double area;
       int cantUnid;
       double pesoUnit;
       int cantTotal;
       double pesoTotal;
       private int id_Elemento;

        public int PosCon
        {
          get { return posCon; }
          set { posCon = value; }
        }      
        public string Posicion
        {
            get { return posicion; }
            set { posicion = value; }
        }
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        public double Ancho
        {
            get { return ancho; }
            set { ancho = value; }
        }
        public double Largo
        {
            get { return largo; }
            set { largo = value; }
        }
        public double Area
        {
            get { return area; }
            set { area = value; }
        }
        public int CantUnid
        {
            get { return cantUnid; }
            set { cantUnid = value; }
        }
        public double PesoUnit
        {
            get { return pesoUnit; }
            set { pesoUnit = value; }
        }
        public int CantTotal
        {
            get { return cantTotal; }
            set { cantTotal = value; }
        }
        public double PesoTotal
        {
            get { return pesoTotal; }
            set { pesoTotal = value; }
        }
        public int Id_Elemento
        {
            get { return id_Elemento; }
            set { id_Elemento = value; }
        }

       public descripList(int posIni,string pos, string descri, double anch, double larg, double are, int canIN, double pesoUn,
                                                            int canT, double pesTotal)
       {
           PosCon = posIni;
           Posicion = pos;
           Descripcion = descri;
           Ancho = anch;
           Largo = larg;
           Area = are;
           CantUnid = canIN;
           PesoUnit = pesoUn;
           CantTotal = canT;
           PesoTotal = pesTotal;

       }
       public descripList(int posIni, string pos, string descri, double anch, double larg, double are, int canIN, double pesoUn,
                                                           int canT, double pesTotal, int idElemento)
       {
           PosCon = posIni;
           Posicion = pos;
           Descripcion = descri;
           Ancho = anch;
           Largo = larg;
           Area = are;
           CantUnid = canIN;
           PesoUnit = pesoUn;
           CantTotal = canT;
           PesoTotal = pesTotal;
           Id_Elemento = id_Elemento;

       }


       public descripList()
       {
           // TODO: Complete member initialization
       }

   }


   public class ControlListados
   {
       private int idListado;
       public int IdListado
       {
           get { return idListado; }
           set { idListado = value; }
       }

       private int idProyecto;
       public int IdProyecto
       {
           get { return idProyecto; }
           set { idProyecto = value; }
       }

       private DateTime fecha_inicio;
       public DateTime Fecha_inicio
       {
           get { return fecha_inicio; }
           set { fecha_inicio = value; }
       }

       private DateTime fecha_tramite;
       public DateTime Fecha_tramite
       {
           get { return fecha_tramite; }
           set { fecha_tramite = value; }
       }

       private string estado;
       public string Estado
       {
           get { return estado; }
           set { estado = value; }
       }

       private double peso_total;
       public double Peso_total
       {
           get { return peso_total; }
           set { peso_total = value; }
       }

       public ControlListados(int id, int idPro, DateTime fechaIn, DateTime fechaFin, string estado, double peso)
       {
           IdListado = id;
           IdProyecto = idPro;
           Fecha_inicio = fechaIn;
           Fecha_tramite = fechaFin;
           Estado = estado;
           Peso_total = peso;
       }

       public ControlListados()
       {

       }


   }




   
        
}
