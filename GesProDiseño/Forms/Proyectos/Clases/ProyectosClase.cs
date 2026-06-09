using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.Proyectos.Clases
{
    public class ProyectosClase
    {
        private int id_Proyecto;
        public int Id_Proyecto
        {
            get { return id_Proyecto; }
            set { id_Proyecto = value; }
        }

        private int id_ot;
        public int Id_ot
        {
            get { return id_ot; }
            set { id_ot = value; }
        }

        private string descripcion;
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        private int id_Contacto;
        public int Id_Contacto
        {
            get { return id_Contacto; }
            set { id_Contacto = value; }
        }

        private int id_Alcance;
        public int Id_Alcance
        {
            get { return id_Alcance; }
            set { id_Alcance = value; }
        }

        private int cantidad;
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        private int id_TipoEstructura;
        public int Id_TipoEstructura
        {
            get { return id_TipoEstructura; }
            set { id_TipoEstructura = value; }
        }

        private int id_SitioEntrega;
        public int Id_SitioEntrega
        {
            get { return id_SitioEntrega; }
            set { id_SitioEntrega = value; }
        }

        private string acabado;
        public string Acabado
        {
            get { return acabado; }
            set { acabado = value; }
        }

        private string observaciones;
        public string Observaciones
        {
            get { return observaciones; }
            set { observaciones = value; }
        }

        private double peso;
        public double Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        private string estado;
        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }

        private int codProyecto;
        public int CodProyecto
        {
            get { return codProyecto; }
            set { codProyecto = value; }
        }

        private string codProyeLetras;
        public string CodProyeLetras
        {
            get { return codProyeLetras; }
            set { codProyeLetras = value; }
        }

        private int coordinador;
        public int Coordinador
        {
            get { return coordinador; }
            set { coordinador = value; }
        }

        private string comentario;
        public string Comentario
        {
            get { return comentario; }
            set { comentario = value; }
        }

        private int idUsuario;
        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        private DateTime fechaModificacion;
        public DateTime FechaModificacion
        {
            get { return fechaModificacion; }
            set { fechaModificacion = value; }
        }

        private string motivo_modificacion;
        public string Motivo_modificacion
        {
            get { return motivo_modificacion; }
            set { motivo_modificacion = value; }
        }

        private int revision;
        public int Revision
        {
            get { return revision; }
            set { revision = value; }
        }


        private int idFechas;
        public int IdFechas
        {
            get { return idFechas; }
            set { idFechas = value; }
        }

        private int idSitio;
        public int IdSitio
        {
            get { return idSitio; }
            set { idSitio = value; }
        }

        private int idCorreo;
        public int IdCorreo
        {
            get { return idCorreo; }
            set { idCorreo = value; }
        }

        public ProyectosClase(string descripcion, string estado, string motivo, int tipoEstructura, int contacto, 
           string acabado, string observaciones, double peso, int coordinador )
        {
            Descripcion = descripcion;
            Estado = estado;
            Motivo_modificacion = motivo;
            Id_TipoEstructura = tipoEstructura;
            Id_Contacto = contacto;
            Observaciones = observaciones;
            Acabado = acabado;
            Peso = peso;
            Coordinador = coordinador;
        }

        public ProyectosClase()
        {
        }

    }

    public class OtClase
    {
        private int id_ot;
        public int Id_ot
        {
            get { return id_ot; }
            set { id_ot = value; }
        }

        private int id_FechasProyecto;
        public int Id_FechasProyecto
        {
            get { return id_FechasProyecto; }
            set { id_FechasProyecto = value; }
        }

        private int id_Alcance;
        public int Id_Alcance
        {
            get { return id_Alcance; }
            set { id_Alcance = value; }
        }

        private int cliente;
        public int Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }

        private string cotizacion;
        public string Cotizacion
        {
            get { return cotizacion; }
            set { cotizacion = value; }
        }

        private string no_Contrato;
        public string No_Contrato
        {
            get { return no_Contrato; }
            set { no_Contrato = value; }
        }


        private int director;
        public int Director
        {
            get { return director; }
            set { director = value; }
        }

        public OtClase(int cliente, string cotizacion, string contrato, int director)
        {
            Cliente = cliente;
            Cotizacion = cotizacion;
            No_Contrato = contrato;
            Director = director;
        }

        public OtClase()
        {
        }


    }

    public class ObrasProyectoClase
    {
        private int id_Obra;
        public int Id_Obra
        {
            get { return id_Obra; }
            set { id_Obra = value; }
        }

        private int id_Proyecto;
        public int Id_Proyecto
        {
            get { return id_Proyecto; }
            set { id_Proyecto = value; }
        }

        private int consecutivo;
        public int Consecutivo
        {
            get { return consecutivo; }
            set { consecutivo = value; }
        }

        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        private int id_FechasProyecto;
        public int Id_FechasProyecto
        {
            get { return id_FechasProyecto; }
            set { id_FechasProyecto = value; }
        }

        private int id_Alcance;
        public int Id_Alcance
        {
            get { return id_Alcance; }
            set { id_Alcance = value; }
        }

        private int id_SitioEntrega;
        public int Id_SitioEntrega
        {
            get { return id_SitioEntrega; }
            set { id_SitioEntrega = value; }
        }

        private double peso;
        public double Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        public ObrasProyectoClase()
        {
        }
    }

    public class AlcanceProyectoClase
    {

        int id_AlcancePro;
        public int Id_AlcancePro
        {
            get { return id_AlcancePro; }
            set { id_AlcancePro = value; }
        }

        int id_Proyecto;
        public int Id_Proyecto
        {
            get { return id_Proyecto; }
            set { id_Proyecto = value; }
        }

        string servicio;
        public string Servicio
        {
            get { return servicio; }
            set { servicio = value; }
        }

        DateTime fecha_Inc;
        public DateTime Fecha_Inc
        {
            get { return fecha_Inc; }
            set { fecha_Inc = value; }
        }

        DateTime fecha_Fin;
        public DateTime Fecha_Fin
        {
            get { return fecha_Fin; }
            set { fecha_Fin = value; }
        }

        int dias;
        public int Dias
        {
            get { return dias; }
            set { dias = value; }
        }

        
        public AlcanceProyectoClase(int idPro, string servicio, DateTime fecha_in, DateTime fecha_fin, int dias)
        {
            Id_Proyecto = idPro;
            Servicio = servicio;
            Fecha_Inc = fecha_in;
            Fecha_Fin = fecha_fin;
            Dias = dias;
        }

        public AlcanceProyectoClase()
        {
        }

        
    }

    public class FechasProyectoClase
    {
        private int id_FechasProyecto;
        public int Id_FechasProyecto
        {
            get { return id_FechasProyecto; }
            set { id_FechasProyecto = value; }
        }

        private DateTime fechaInicial;
        public DateTime FechaInicial
        {
            get { return fechaInicial; }
            set { fechaInicial = value; }
        }

        private DateTime fechaFinal;
        public DateTime FechaFinal
        {
            get { return fechaFinal; }
            set { fechaFinal = value; }
        }

        private DateTime fechaInDiseño;
        public DateTime FechaInDiseño
        {
            get { return fechaInDiseño; }
            set { fechaInDiseño = value; }
        }

        private DateTime fechaFinDiseño;
        public DateTime FechaFinDiseño
        {
            get { return fechaFinDiseño; }
            set { fechaFinDiseño = value; }
        }

        private DateTime fechaInFabricacion;
        public DateTime FechaInFabricacion
        {
            get { return fechaInFabricacion; }
            set { fechaInFabricacion = value; }
        }

        private DateTime fechaFInFabricacion;
        public DateTime FechaFInFabricacion
        {
            get { return fechaFInFabricacion; }
            set { fechaFInFabricacion = value; }
        }

        private DateTime fechaInDespachos;
        public DateTime FechaInDespachos
        {
            get { return fechaInDespachos; }
            set { fechaInDespachos = value; }
        }

        private DateTime fechaFinDespachos;
        public DateTime FechaFinDespachos
        {
            get { return fechaFinDespachos; }
            set { fechaFinDespachos = value; }
        }

        public FechasProyectoClase(DateTime fechaInicial, DateTime fechaFinal, DateTime fechaInDiseño, DateTime fechaFinDiseño,
            DateTime fechaInFabricacion, DateTime fechaFInFabricacion, DateTime fechaInDespachos, DateTime fechaFinDespachos)
        {
            FechaInicial = fechaInicial;
            FechaFinal = fechaFinal;
            FechaInDiseño = fechaInDiseño;
            FechaFinDiseño = fechaFinDiseño;
            FechaInFabricacion = fechaInFabricacion;
            FechaFInFabricacion = fechaFInFabricacion;
            FechaInDespachos = fechaInDespachos;
            FechaFinDespachos = fechaFinDespachos;
        }

        public FechasProyectoClase()
        {
        }
    }

    public class SitioEntregaClase
    {
        private int id_SitioEntrega;
        public int Id_SitioEntrega
        {
            get { return id_SitioEntrega; }
            set { id_SitioEntrega = value; }
        }

        private string pais;
        public string Pais
        {
            get { return pais; }
            set { pais = value; }
        }

        private string departamento;
        public string Departamento
        {
            get { return departamento; }
            set { departamento = value; }
        }

        private string ciudad;
        public string Ciudad
        {
            get { return ciudad; }
            set { ciudad = value; }
        }

        private string acceso;
        public string Acceso
        {
            get { return acceso; }
            set { acceso = value; }
        }

        private string direccion;
        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        public SitioEntregaClase(string pais, string depto, string ciuda, string acceso, string direccion)
        {
            Pais = pais;
            Departamento = depto;
            Ciudad = ciuda;
            Acceso = acceso;
            Direccion = direccion;
        }

        public SitioEntregaClase()
        {
        }
    }



}
