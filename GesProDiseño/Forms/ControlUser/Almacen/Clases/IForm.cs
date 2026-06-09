using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing.Imaging;
namespace GesProDiseño.Forms.ControlUser.Almacen.Clases
{
    public interface IForm
    {
        #region proyecto
        //void cambiarCliente(string cliente);
        //void cambiarProyecto(string proyecto);
        //void cambiarCodigoCliente(string codCliente);
        //void cambiarCodigoProyecto(string CodProyecto);
        //void cambiarOt(string ot, string datos);
        void recibirDatosretal(string cliente, string codCliente, string proyecto, string codPro, string ot, string codProyec);
        void codCliente(string cod, string tipo);
        void datosContacto(string cod, string nombre, string apellido, string cargo, string telefono, string email);
        void datosTipoEstructura(string cod, string descri, string sigla);
        void datosCoordinador(string id, string nombre, string tipo);
        void ActualizarProyecto(string codigoProyecto, string tipo);
        void AsignarMaterial(string id, string desCma, string desTek, string peso, string longi, string uni, string materia, string perfil, string esquema);
        void TrazDivulgacioProyecto(string codiProyecto);


        #endregion
    }

}


