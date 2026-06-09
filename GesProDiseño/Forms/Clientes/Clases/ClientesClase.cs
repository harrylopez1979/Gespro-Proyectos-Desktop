using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.Clientes.Clases
{
    class ClientesClase
    {
        private int codCliente;
        private string nomCLiente;
        private string direccion;
        private string pais;
        private string ciudad;
        private string email;
        private byte[] logo;
        private string telefono;
        private string sigla;
        private string nit;

       public int CodCliente
       {
           get { return codCliente; }
           set { codCliente = value; }
       }
       public string NomCLiente
       {
           get { return nomCLiente; }
           set { nomCLiente = value; }
       }
       public string Direccion
       {
           get { return direccion; }
           set { direccion = value; }
       }
       public string Pais
       {
           get { return pais; }
           set { pais = value; }
       }
       public string Ciudad
       {
           get { return ciudad; }
           set { ciudad = value; }
       }
       public string Email
       {
           get { return email; }
           set { email = value; }
       }
       public byte[] Logo
       {
           get { return logo; }
           set { logo = value; }
       }
       public string Telefono
       {
           get { return telefono; }
           set { telefono = value; }
       }
       public string Sigla
       {
           get { return sigla; }
           set { sigla = value; }
       }

       
       public string Nit
       {
           get { return nit; }
           set { nit = value; }
       }

       public ClientesClase(int cod, string raSocial, string dire, string pai, string ciud, string tel,string email, byte[] imag, string sigl, string nitCliente)
       {
           CodCliente = cod;
           NomCLiente = raSocial;
           Direccion = dire;
           Pais = pai;
           Ciudad = ciud;
           Telefono = tel;
           Email = email;
           Logo = imag;
           Sigla = sigl;
           Nit = nitCliente;
       }

       public ClientesClase()
       {
       }
       
    
    }
}
