using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;

namespace GesProDiseño.Forms.Gestion_Produccion.Clases
{
    class SqlContratistas
    {
        #region Variables Globales
        string sentenciaSql= "";
        #endregion
        public void insertarContratistas(ContratistaClase contra)
        {
            sentenciaSql = @"insert into ";
        }
    }
}
