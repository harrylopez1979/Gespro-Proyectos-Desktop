using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GesProDiseño.Forms.Clientes.Clases
{
    class COntactoClienteClase
    {
        private int id;
        private int codCliente;
        private string nomCliente;
        private string documento;
        private string apellido;
        private string nombre;
        private string celular;
        private int codEmpresa;
        private string cargo;
        private string email;
        private Byte[] foto;
        private string estado;

        

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public int CodCliente
        {
            get { return codCliente; }
            set { codCliente = value; }
        }
        public string NomCliente
        {
            get { return nomCliente; }
            set { nomCliente = value; }
        }
        public string Documento
        {
            get { return documento; }
            set { documento = value; }
        }
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Celular
        {
            get { return celular; }
            set { celular = value; }
        }
        public int CodEmpresa
        {
            get { return codEmpresa; }
            set { codEmpresa = value; }
        }
        public string Cargo
        {
            get { return cargo; }
            set { cargo = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public Byte[] Foto
        {
            get { return foto; }
            set { foto = value; }
        }
        public string Estado
        {
            get { return estado; }
            set { estado = value; }
        }

    }
}
