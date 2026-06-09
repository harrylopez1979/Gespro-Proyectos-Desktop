using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
   public class Optimizacion
    {
        int id_utilizacion;
        int id_material;
        string pos_especifica;
        string descripcion;
        int id_Material_Utilizado;
        int cantidad;
        int longitud;
        int codigoAlmacen;

        public int Id_utilizacion
        {
            get { return id_utilizacion; }
            set { id_utilizacion = value; }
        }
        public int Id_material
        {
            get { return id_material; }
            set { id_material = value; }
        }
        public string Pos_especifica
        {
            get { return pos_especifica; }
            set { pos_especifica = value; }
        }
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        public int Id_Material_Utilizado
        {
            get { return id_Material_Utilizado; }
            set { id_Material_Utilizado = value; }
        }
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }
        public int Longitud
        {
            get { return longitud; }
            set { longitud = value; }
        }
        public int CodigoAlmacen
        {
            get { return codigoAlmacen; }
            set { codigoAlmacen = value; }
        }

        public Optimizacion(int id_uti, int id_mat,string posicion, string descri, int id_MateUt, int cant, int longi, int codAlm)
        {
            Id_utilizacion = id_uti;
            Id_material = id_mat;
            Pos_especifica = posicion;
            Descripcion = descri;
            Id_Material_Utilizado = id_MateUt;
            Cantidad = cant;
            Longitud = longi;
            CodigoAlmacen = codAlm;

        }

       public Optimizacion()
           {
   }


    }

   public class BaseRetalAlmacenCma
   {
       int id_Retal;
       int id_Material;
       string descripcion;
       int id_MaterialUtilizado;
       int longitud;
       int codigoAlmacen;

       
      

       public int Id_Retal
       {
           get { return id_Retal; }
           set { id_Retal = value; }
       }
       public int Id_Material
       {
           get { return id_Material; }
           set { id_Material = value; }
       }
       public string Descripcion
       {
           get { return descripcion; }
           set { descripcion = value; }
       }
       public int Id_MaterialUtilizado
       {
           get { return id_MaterialUtilizado; }
           set { id_MaterialUtilizado = value; }
       }
       public int Longitud
       {
           get { return longitud; }
           set { longitud = value; }
       }
       public int CodigoAlmacen
       {
           get { return codigoAlmacen; }
           set { codigoAlmacen = value; }
       }

       public int ultimo_dato_Retal(List<BaseRetalAlmacenCma> lista)
       {
           int id_lista;
           id_lista = lista.Count;
           return id_lista;
       }

       public BaseRetalAlmacenCma(int id_re, int id_ma, string descri, int mateUti, int longi, int codAlmacen)
       {
           Id_Retal = id_re;
           Id_Material = id_ma;
           Descripcion = descri;
           Id_MaterialUtilizado = mateUti;
           Longitud = longi;
           CodigoAlmacen = codAlmacen;
       }


   }

   public class MaterialUtilizacion
   {
       int id_Material;
       int idCodMaterial;
       int longitudMaterial;

       

       public int Id_Material
       {
           get { return id_Material; }
           set { id_Material = value; }
       }
       public int IdCodMaterial
       {
           get { return idCodMaterial; }
           set { idCodMaterial = value; }
       }
       public int LongitudMaterial
       {
           get { return longitudMaterial; }
           set { longitudMaterial = value; }
       }

       public MaterialUtilizacion(int idMate, int IdCod, int longi)
       {
           Id_Material = idMate;
           IdCodMaterial = IdCod;
           LongitudMaterial = longi;
       }

   }
}
