using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;

namespace GesProDiseño.Forms.Gestion_Produccion.Clases
{
    class GestionProduccion
    {
    }

    public class ContratistaClase
    {
        string nitContratista;
        public string NitContratista
        {
          get { return nitContratista; }
          set { nitContratista = value; }
        }

        string razon_SocialContra;
        public string Razon_SocialContra
        {
            get { return razon_SocialContra; }
            set { razon_SocialContra = value; }
        }

        string direccion;
        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        string telefono;
        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        string email;
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        string sigla;
        public string Sigla
        {
            get { return sigla; }
            set { sigla = value; }
        }

        public ContratistaClase(string nit, string raz_so, string direcc, string tel, string em, string sig)
        {
            NitContratista = nit;
            Razon_SocialContra = raz_so;
            Direccion = direcc;
            Telefono = tel;
            Email = em;
            Sigla = sig;
        }

    }

    
}
