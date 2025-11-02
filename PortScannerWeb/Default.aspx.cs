using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Net;
using System.Text;

namespace PortScannerWeb
{
    public partial class Default : System.Web.UI.Page
    {
        // Puertos comunes a escanear si se activa la opción
        private static readonly int[] CommonPorts = { 80, 443, 22, 3389 };

        protected void Page_Load(object sender, EventArgs e)
        {
            // No se requiere lógica adicional en Page_Load
        }

        /// <summary>
        /// Maneja el clic en el botón "Verificar Puerto"
        /// </summary>
        protected void btnScan_Click(object sender, EventArgs e)
        {
            try
            {           
                string ipOrHost = txtIP.Value.Trim();
                string portInput = txtPort.Value.Trim();

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(ipOrHost))
                {
                    ShowResult("ERROR: La dirección IP o dominio no puede estar vacía.", "error");
                    return;
                }

                if (!chkCommon.Checked && string.IsNullOrWhiteSpace(portInput))
                {
                    ShowResult("ERROR: Debe ingresar un puerto o seleccionar 'Escanear puertos comunes'.", "error");
                    return;
                }

                if (chkCommon.Checked)
                {
                    ScanCommonPorts(ipOrHost);
                }
                else
                {
                    if (!int.TryParse(portInput, out int port) || port < 1 || port > 65535)
                    {
                        ShowResult("ERROR: El puerto debe ser un número entre 1 y 65535.", "error");
                        return;
                    }

                    string result = CheckPort(ipOrHost, port);
                    ShowResult(result, GetResultClass(result));
                }
            }
            catch (Exception ex)
            {

                ShowResult("ERROR:"+ex.Message, "error");
            }
        }

        /// <summary>
        /// Escanea los puertos comunes y muestra resultados concatenados
        /// </summary>
        private void ScanCommonPorts(string host)
        {
            StringBuilder sb = new StringBuilder();
            foreach (int port in CommonPorts)
            {
                string result = CheckPort(host, port);
                string status = result.Contains("ABIERTO") ? "ABIERTO" : result.Contains("CERRADO") ? "CERRADO" : "ERROR";
                sb.AppendLine($"Puerto {port}: <strong>{status}</strong>");
                if (result.Contains("ms"))
                {
                    // Extraer tiempo de respuesta si está presente
                    int msIndex = result.IndexOf('(');
                    if (msIndex > 0)
                    {
                        string timePart = result.Substring(msIndex);
                        sb.Replace("</strong>", $" {timePart}</strong>");
                    }
                }
            }
            lblResult.Text = sb.ToString().Replace("\n", "<br />");
            lblResult.CssClass = "result-label";
            lblResult.Visible = true;
        }

        /// <summary>
        /// Verifica si un puerto está abierto en una IP o dominio dado
        /// </summary>
        private string CheckPort(string host, int port)
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var stopwatch = Stopwatch.StartNew();
                    var connectTask = client.ConnectAsync(host, port);
                    if (connectTask.Wait(3000)) // Timeout de 3 segundos
                    {
                        stopwatch.Stop();
                        if (client.Connected)
                        {
                            return $"ABIERTO ({stopwatch.ElapsedMilliseconds} ms)";
                        }
                        else
                        {
                            return "CERRADO";
                        }
                    }
                    else
                    {
                        return "CERRADO (timeout)";
                    }
                }
            }
            catch (SocketException ex)
            {
                // Tipos comunes de errores de socket
                if (ex.SocketErrorCode == SocketError.HostNotFound ||
                    ex.SocketErrorCode == SocketError.HostUnreachable)
                {
                    return "ERROR: Host no encontrado o inaccesible.";
                }
                else if (ex.SocketErrorCode == SocketError.TimedOut)
                {
                    return "CERRADO (timeout)";
                }
                else
                {
                    return $"ERROR: {ex.Message}";
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

        /// <summary>
        /// Muestra el resultado con clase CSS adecuada
        /// </summary>
        private void ShowResult(string message, string cssClass)
        {
            lblResult.Text = message;
            lblResult.CssClass = $"result-label {cssClass}";
            lblResult.Visible = true;
        }

        /// <summary>
        /// Determina la clase CSS según el resultado
        /// </summary>
        private string GetResultClass(string result)
        {
            if (result.StartsWith("ABIERTO")) return "open";
            if (result.StartsWith("CERRADO")) return "closed";
            return "error";
        }

        /// <summary>
        /// Limpia los campos y el resultado
        /// </summary>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtIP.Value = string.Empty;
            txtPort.Value = string.Empty;
            chkCommon.Checked = false;
            lblResult.Visible = false;
        }
    }
}