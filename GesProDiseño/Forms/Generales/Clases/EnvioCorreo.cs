using System;
using System.Collections.Generic;
using System.Linq;
using Outlook = Microsoft.Office.Interop.Outlook;
using System.Windows.Forms;
using System.Text;
using GesProDiseño.Forms.Proyectos.Clases;



namespace GesProDiseño.Forms.Generales.Clases
{
    class EnvioCorreo
    {
         string firma = "</span><span style'font-family: Arial; font-size: 10pt; color: Navy'><b><i><br></span>" +
            "<span style='font-family: Times New Roman; font-size: 10pt; color: 0'>" +
            "</span><span style='font-family: Arial; font-size: 10pt; color: Navy'>CMA INGENIERIA Y CONSTRUCCION<br></span>" +
            "<span style='font-family: Calibri; font-size: 10pt; color: 0'></b></i>" +
            "</span><span style='font-family: Arial; font-size: 9pt; color: Navy'><b><i>Tel: +571 4154572<br></span>" +
            "<span style='font-family: Arial; font-size: 9pt; color: 0'>" +
            "</span><span style='font-family: Arial; font-size: 9pt; color: Navy'>Fax: +571 4213250<br>Cra. 128 # 14B - 32<br>Bogotá - Colombia<br></span>" +
            "<span style='font-family: Calibri; font-size: 9pt; color: Navy'>" +
            "</span><span style='font-family: Arial; font-size: 9pt; color: Blue'></b></i>www.estructurasmetalicas.com.co<blocked::http://www.estructurasmetalicas.com.co/><br></span><span style=" +
            "font-family: Times New Roman; font-size: 9pt; color: 0'>" +
            "<br></span><span style='font-family: Calibri; font-size: 11pt; color: 0'>" +
            "</span><span style='font-family: Arial; font-size: 8pt; color: 0'><i>Esta(s) copia(s) de registro (incluyendo cualquier anexo) contiene información confidencial que se encuentra protegida por la Ley. La información que contiene, sólo puede ser utilizada por la persona o compañía a la cual está dirigido. Cualquier retención, difusión, distribución y/o copia así como la ejecución de cualquier acción basado en el contenido del mismo, se encuentra estrictamente prohibido, y esta amparado por la ley.<br><br>" +
            "This(Those) record(s) (including any attachments) contains confidential information intented for a specific individual and purpose, and is protected by law. Any disclosure, copying, or distribution of this(those) record(s), or the taking of any action based on it, is strictly prohibited.<br>" +
            "</span><span style='font-family: Calibri; font-size: 11pt; color: Black'></i></span>";

        public string ENVIAR_CORREo(string [] datos, string tipo)
        {
            string FECHASISA = null;
            FECHASISA = string.Format("{0:yy}", DateTime.Now);

            Outlook.Application m_OutLook = default(Outlook.Application);
            StringBuilder cadenaHtml = new StringBuilder();
            cadenaHtml.Append("<html><body>");
            cadenaHtml.Append("<table width=80% cellspacing='0' cellpadding='5' BORDER='4'>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#000000'  colspan='2' align='center' ><font color='White'> <b>Divulgación Inicio Proyecto:</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS COMERCIALES</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Código del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[0] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Cliente:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[1] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sigla:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[5] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Descripción:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[2] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Estado del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[3] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Tipo de Estructura:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[4] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Peso:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[6] + " Kgs</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Coordinador:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[15] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ALCANCE DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append(datos[7]);
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS CLIENTE</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Contacto Cliente: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[16] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sitio de Entrega: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri'>" + datos[17] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>FECHAS PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Inicio Proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[18] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Terminación proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[19] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ARCHIVOS DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Datos Adjuntos: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[20] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Ruta de Archivos: </b></td>");
            cadenaHtml.Append(@"<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[21] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS TECNICOS</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Acabado: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[22] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Observaciones: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[23] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("</table>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append(firma + "</body></html>");
            
            if(tipo.Equals("correo"))
            {

            try
            {
                Outlook.MailItem objMail = default(Outlook.MailItem);
                m_OutLook = new Outlook.Application();
                objMail = m_OutLook.CreateItem(Outlook.OlItemType.olMailItem);
                objMail.To = datos[24];
                objMail.Subject ="Inicio de Proyecto: "  + datos[0] + ", " + datos[2];
                objMail.HTMLBody = cadenaHtml.ToString();

                // Agregar archivos adjuntos al correo
                AgregarAdjuntos(objMail, datos);

                objMail.Display();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                m_OutLook = null;
            }
            }
            return cadenaHtml.ToString();
        }

        public string pruebacorreo(string[] datos)
        {
              string FECHASISA = null;
            FECHASISA = string.Format("{0:yy}", DateTime.Now);

            //Outlook.Application m_OutLook = default(Outlook.Application);
            StringBuilder cadenaHtml = new StringBuilder();
            cadenaHtml.Append("<html><body>");
            cadenaHtml.Append("<table width=80% cellspacing='0' cellpadding='5' BORDER='4'>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#000000'  colspan='2' align='center' ><font color='White'> <b>Buenas tardes, Divulgación Inicio Proyecto:</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS COMERCIALES</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Código del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'>" + datos[0] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Cliente:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[1] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sigla:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[5] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Descripción:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[2] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Estado del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[3] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Tipo de Estructura:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[4] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Peso:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[6] + " Kgs</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Coordinador:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[15] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ALCANCE DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Diseño:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[7] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Planos:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[8] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fabricación: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[9] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>CNC: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[10] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Transporte: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[11] + "</b></td>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Montaje: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[12] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Obra Civil: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[13] + "</b></td>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Obra Eléctrica: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[14] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS CLIENTE</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Contacto Cliente: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[16] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sitio de Entrega: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[17] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>FECHAS PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Inicio Proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[18] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Terminación proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[19] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ARCHIVOS DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Datos Adjuntos: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[20] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Ruta de Archivos: </b></td>");
            cadenaHtml.Append(@"<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[21] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS TECNICOS</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Acabado: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[22] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Observaciones: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><b>" + datos[23] + "</b></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("</table>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append(firma + "</body></html>");

            return cadenaHtml.ToString();
        }

        public string ENVIAR_CORREO_ADICION_PROYECTO(string[] datos, string proyectoInicial, string tipo)
        {
            string FECHASISA = null;
            FECHASISA = string.Format("{0:yy}", DateTime.Now);

            Outlook.Application m_OutLook = default(Outlook.Application);
            StringBuilder cadenaHtml = new StringBuilder();
            cadenaHtml.Append("<html><body>");
            cadenaHtml.Append("<table width=80% cellspacing='0' cellpadding='5' BORDER='4'>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#000000'  colspan='2' align='center' ><font color='White'> <b>Divulgación Adición Proyecto:" + proyectoInicial + "</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS COMERCIALES</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='32CD32'><b>Código del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[0] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Cliente:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[1] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sigla:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[5] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Descripción:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[2] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Estado del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[3] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Tipo de Estructura:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[4] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Peso:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[6] + " Kgs</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Coordinador:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[15] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ALCANCE DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Diseño:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[7] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Planos:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[8] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fabricación: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[9] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>CNC: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[10] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Transporte: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[11] + "</font></td>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Montaje: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[12] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Obra Civil: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[13] + "</font></td>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Obra Eléctrica: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[14] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS CLIENTE</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Contacto Cliente: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[16] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sitio de Entrega: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri'>" + datos[17] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>FECHAS PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Inicio Proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[18] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Fecha de Terminación proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[19] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ARCHIVOS DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Datos Adjuntos: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[20] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Ruta de Archivos: </b></td>");
            cadenaHtml.Append(@"<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[21] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS TECNICOS</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Acabado: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[22] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Observaciones: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[23] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("</table>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append(firma + "</body></html>");
            if (tipo.Equals("correo"))
            {

            try
            {
                Outlook.MailItem objMail = default(Outlook.MailItem);
                m_OutLook = new Outlook.Application();
                objMail = m_OutLook.CreateItem(Outlook.OlItemType.olMailItem);
                objMail.To = datos[24];
                objMail.Subject = "Adición de Proyecto: " + proyectoInicial + ", " + datos[2];
                objMail.HTMLBody = cadenaHtml.ToString();

                // Agregar archivos adjuntos al correo
                AgregarAdjuntos(objMail, datos);

                objMail.Display();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                m_OutLook = null;
            }
            }
            return  cadenaHtml.ToString();
        }

        public string ENVIAR_CORREO_MODIFICACION_PROYECTO(string[] datos, string[]color,  string proyectoInicial, string tipo)
        {
            string FECHASISA = null;
            FECHASISA = string.Format("{0:yy}", DateTime.Now);

            Outlook.Application m_OutLook = default(Outlook.Application);
            StringBuilder cadenaHtml = new StringBuilder();
            cadenaHtml.Append("<html><body>");
            cadenaHtml.Append("<table width=80% cellspacing='0' cellpadding='5' BORDER='4'>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#000000'  colspan='2' align='center' ><font color='White'> <b>Divulgación Modificación Proyecto:" + proyectoInicial + "</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS COMERCIALES</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Código del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[0] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[1] +"><b>Cliente:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[1] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Sigla:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[5] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[2] + "><b>Descripción:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[2] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='orange'><b>Descripción de la Actualilzación:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[25] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[3] + "><b>Estado del Proyecto:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[3] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[4] + "><b>Tipo de Estructura:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[4] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[6] + "><b>Peso:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[6] + " Kgs</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[15] + "><b>Coordinador:</b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[15] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ALCANCE DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append(datos[7]);
             cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS CLIENTE</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[16] + "><b>Contacto Cliente: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[16] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[17] + "><b>Sitio de Entrega: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri'>" + datos[17] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>FECHAS PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[18] + "><b>Fecha de Inicio Proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[18] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[19] + "><b>Fecha de Terminación proyecto: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[19] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>ARCHIVOS DEL PROYECTO</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Datos Adjuntos: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[20] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>Ruta de Archivos: </b></td>");
            cadenaHtml.Append(@"<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[21] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<td  height='20' align='left' bgcolor='#336699'  colspan='2' align='center' ><font color='White'> <b>DATOS TECNICOS</b></f></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[22] + "><b>Acabado: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[22] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("<tr>");
            cadenaHtml.Append("<td width='15%' height='20' align='left' bgcolor=" + color[23] + "><b>Observaciones: </b></td>");
            cadenaHtml.Append("<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >" + datos[23] + "</font></td>");
            cadenaHtml.Append("</tr>");
            cadenaHtml.Append("</table>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append("</br>");
            cadenaHtml.Append(firma + "</body></html>");

            if (tipo.Equals("correo"))
            {

                try
                {
                    Outlook.MailItem objMail = default(Outlook.MailItem);
                    m_OutLook = new Outlook.Application();
                    objMail = m_OutLook.CreateItem(Outlook.OlItemType.olMailItem);
                    objMail.To = datos[24];
                    objMail.Subject = "Modificacion de Proyecto: " + proyectoInicial + ", " + datos[2];
                    objMail.HTMLBody = cadenaHtml.ToString();

                    // Agregar archivos adjuntos al correo
                    AgregarAdjuntos(objMail, datos);

                    objMail.Display();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    m_OutLook = null;
                }
            }
            return cadenaHtml.ToString();
        }

        /// <summary>
        /// Agrega los archivos adjuntos del proyecto al correo de Outlook.
        /// Las rutas vienen en datos[26] separadas por '|'.
        /// </summary>
        private void AgregarAdjuntos(Outlook.MailItem objMail, string[] datos)
        {
            if (datos.Length <= 26 || string.IsNullOrEmpty(datos[26]))
                return;

            string[] rutas = datos[26].Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string ruta in rutas)
            {
                string rutaLimpia = ruta.Trim();
                if (System.IO.File.Exists(rutaLimpia))
                {
                    try
                    {
                        objMail.Attachments.Add(rutaLimpia, Outlook.OlAttachmentType.olByValue);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo adjuntar el archivo:\n" + rutaLimpia + "\n\n" + ex.Message,
                            "Advertencia adjuntos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }
    }


    class ConsultaCorreo
    {
        
    }

    
}
