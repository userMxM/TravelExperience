using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TravelXperience.Util
{
    public class EnviarCorreo
    {
        private string Contraseña = "czfc ltnp uxye kwhy";

        private string Email = "wildrider2025@gmail.com";

        // Método para enviar correo con adjunto
        public void EnviarCorreoConAdjunto(string asunto, string mensaje, string destinatario, byte[] archivoAdjunto, string nombreArchivo)
        {
            try
            {
                // Configuración del cliente SMTP
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(Email, Contraseña),
                    EnableSsl = true
                };

                // Crear el mensaje
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(Email),
                    Subject = asunto,
                    Body = mensaje,
                    IsBodyHtml = false // Cambiar a false si el cuerpo no es HTML
                };

                mailMessage.To.Add(destinatario);

                if (archivoAdjunto != null && archivoAdjunto.Length > 0)
                {
                    MemoryStream ms = new MemoryStream(archivoAdjunto);
                    ms.Position = 0; // Asegurarse de que el stream esté al principio
                    Attachment adjunto = new Attachment(ms, nombreArchivo, "application/pdf");
                    mailMessage.Attachments.Add(adjunto);
                }

                // Enviar el correo
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
            }
        }
        public void EnviarCorreoConAdjuntos(
            string asunto,
            string mensaje,
            string destinatario,
            byte[] archivoPdf,
            string nombreArchivoPdf,
            string archivoXml,
            string nombreArchivoXml)
        {
            try
            {
                // Configuración del cliente SMTP
                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(Email, Contraseña),
                    EnableSsl = true
                };

                // Crear el mensaje
                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(Email),
                    Subject = asunto,
                    Body = mensaje,
                    IsBodyHtml = false // Cambiar a true si el cuerpo es HTML
                };

                mailMessage.To.Add(destinatario);

                // Adjuntar el PDF
                if (archivoPdf != null && archivoPdf.Length > 0)
                {
                    MemoryStream msPdf = new MemoryStream(archivoPdf);
                    msPdf.Position = 0; // Asegurarse de que el stream esté al principio
                    Attachment adjuntoPdf = new Attachment(msPdf, nombreArchivoPdf, "application/pdf");
                    mailMessage.Attachments.Add(adjuntoPdf);
                }

                // Adjuntar el XML
                if (!string.IsNullOrEmpty(archivoXml))
                {
                    MemoryStream msXml = new MemoryStream(Encoding.UTF8.GetBytes(archivoXml));
                    msXml.Position = 0; // Asegurarse de que el stream esté al principio
                    Attachment adjuntoXml = new Attachment(msXml, nombreArchivoXml, "text/xml");
                    mailMessage.Attachments.Add(adjuntoXml);
                }

                // Enviar el correo
                smtpClient.Send(mailMessage);
                Console.WriteLine("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar el correo: {ex.Message}");
            }
        }

    }
}
