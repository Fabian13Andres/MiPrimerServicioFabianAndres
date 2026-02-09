using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Diagnostics;

namespace MiPrimerServicio
{
    internal class Servidor
    {
        private Socket socketServidor;
        private bool servidorEncendido = true;
        private string rutaLog;

        public Servidor()
        {
            // Definimos ruta completa para el archivo log
            rutaLog = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "servidor.log");
        }

        public void IniciarServidor(int puerto)
        {
            try
            {
                socketServidor = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socketServidor.Bind(new IPEndPoint(IPAddress.Any, puerto));
                socketServidor.Listen(5);

                EventLog.WriteEntry("MiPrimerServicio", "Servidor escuchando en puerto " + puerto);

                while (servidorEncendido)
                {
                    Socket cliente = socketServidor.Accept();
                    Thread hilo = new Thread(() => AtenderCliente(cliente));
                    hilo.IsBackground = true;
                    hilo.Start();
                }
            }
            catch (SocketException sockEx) // Errpr con el Socket
            {
                GuardarLog("ERROR SocketException: " + sockEx.Message);
                EventLog.WriteEntry("MiPrimerServicio", "Error de socket iniciando servidor", EventLogEntryType.Error);
            }
            catch (ObjectDisposedException objEx) // Error de cerrado de Socker (mientras se usa)
            {
                GuardarLog("ERROR: " + objEx.Message);
                EventLog.WriteEntry("MiPrimerServicio", "Socket cerrado inesperadamente", EventLogEntryType.Error);
            }
            catch (Exception ex) // Error general
            {
                GuardarLog("ERROR inesperado: " + ex.Message);
                EventLog.WriteEntry("MiPrimerServicio", "Error inesperado iniciando servidor", EventLogEntryType.Error);
            }
        }

        public void DetenerServidor()
        {
            servidorEncendido = false;
            socketServidor?.Close();
            EventLog.WriteEntry("MiPrimerServicio", "Servidor detenido");
        }

        private void AtenderCliente(Socket cliente)
        {
            using (cliente)
            using (NetworkStream ns = new NetworkStream(cliente))
            using (StreamReader sr = new StreamReader(ns))
            using (StreamWriter sw = new StreamWriter(ns))
            {
                sw.AutoFlush = true;

                string comando = sr.ReadLine();
                string ip = ((IPEndPoint)cliente.RemoteEndPoint).Address.ToString();
                int puerto = ((IPEndPoint)cliente.RemoteEndPoint).Port;

                GuardarLog($"[{DateTime.Now:yyyy/MM/dd HH:mm:ss}-@{ip}:{puerto}] {comando}");

                DateTime ahora = DateTime.Now;

                if (comando == "time")
                {
                    sw.WriteLine(ahora.ToString("HH:mm:ss"));
                }
                else if (comando == "date")
                {
                    sw.WriteLine(ahora.ToString("dd/MM/yyyy"));
                }
                else if (comando == "all")
                {
                    sw.WriteLine(ahora.ToString("dd/MM/yyyy HH:mm:ss"));
                }
                else
                {
                    sw.WriteLine("ERROR: Comando no válido");
                    EventLog.WriteEntry("MiPrimerServicio", "Comando no válido: " + comando);
                }
            }
        }

        private void GuardarLog(string texto)
        {
            try
            {
                File.AppendAllText(rutaLog, texto + Environment.NewLine);
            }
            catch (UnauthorizedAccessException uaEx) // Excepción por falta de permisos
            {
                EventLog.WriteEntry("MiPrimerServicio",
                    ":ERROR de permiso denegado: " + uaEx.Message,
                    EventLogEntryType.Error);
            }
            catch (IOException ioEx) // Error con el disco
            {
                EventLog.WriteEntry("MiPrimerServicio",
                    "ERROR de disco: " + ioEx.Message,
                    EventLogEntryType.Error);
            }
            catch (Exception ex) // Cualquier otra cosa (mi progrma no puede fallar jamás)
            {
                EventLog.WriteEntry("MiPrimerServicio",
                    "ERROR inesperado: " + ex.Message,
                    EventLogEntryType.Error);
            }
        }


    }
}

// Entregar