using MailKit.Net.Smtp;
using MimeKit;
using RR.Models;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RR.Services
{
    public static class EmailService
    {
        private static readonly string SenderEmail = "e1722469119@uisrael.edu.ec";
        private static readonly string SenderPassword = "scrgpscocgqnssic"; // Contraseña de aplicación
        public static async Task<bool> EnviarCorreoRestablecimientoAsync(string destinatario, string token)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Mi Tienda", SenderEmail));
                message.To.Add(MailboxAddress.Parse(destinatario));
                message.Subject = "Restablecer contraseña";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $"<p>Se ha solicitado restablecer su contraseña.</p>" +
                               $"<p>Use el siguiente código para restablecerla: <strong>{token}</strong></p>" +
                               $"<p>Este código expirará en 1 hora.</p>"
                };

                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(SenderEmail, SenderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static async Task<bool> EnviarFacturaAsync(string destinatario, Venta venta, List<VentaDetalle> carrito)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Mi Tienda", SenderEmail));
                message.To.Add(MailboxAddress.Parse(destinatario));
                message.Subject = $"Factura de su compra #{venta.Id}";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = GenerarCuerpoFactura(venta, carrito)
                };

                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(SenderEmail, SenderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string GenerarCuerpoFactura(Venta venta, List<VentaDetalle> carrito)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<h2>Gracias por su compra!</h2>");
            sb.AppendLine($"<p>Venta ID: {venta.Id}</p>");
            sb.AppendLine($"<p>Fecha: {venta.Fecha}</p>");
            sb.AppendLine("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.AppendLine("<tr><th>Producto</th><th>Cantidad</th><th>Precio Unitario</th><th>Subtotal</th></tr>");

            foreach (var detalle in carrito)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{detalle.Producto.Nombre}</td>");
                sb.AppendLine($"<td>{detalle.Cantidad}</td>");
                sb.AppendLine($"<td>{detalle.PrecioUnitario:C}</td>");
                sb.AppendLine($"<td>{detalle.Subtotal:C}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");
            sb.AppendLine($"<p><strong>Total: {venta.Total:C}</strong></p>");
            sb.AppendLine("<p>¡Esperamos verlo pronto!</p>");
            return sb.ToString();
        }
    }
}
