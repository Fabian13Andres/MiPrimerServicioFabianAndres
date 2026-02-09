using System;
using System.IO;
using System.ServiceProcess;
using System.Threading;
using System.Diagnostics;

namespace MiPrimerServicio
{
    public partial class Service1 : ServiceBase
    {
        private Thread hiloServidor;
        private Servidor servidor;

        public Service1()
        {
            // Configuramos propiedades básicas del servicio Windows
            InitializeComponent();
            AutoLog = false; // evitamos logs que no son nuestros
            CanPauseAndContinue = false; // NO se par (requisito obligatorio)
            CanStop = true; // pero sí desde el panel de servicios
        }

        protected override void OnStart(string[] args) // al empezar
        {
            int puerto = LeerPuerto();

            servidor = new Servidor();
            hiloServidor = new Thread(() => servidor.IniciarServidor(puerto));
            hiloServidor.IsBackground = true;
            hiloServidor.Start();
        }

        protected override void OnStop() // Al parar
        {
            servidor.DetenerServidor();
        }

        private int LeerPuerto() // Leemos puerto de archivo ".txt"
        {
            try
            {
                string ruta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "puerto.txt");

                if (!File.Exists(ruta))
                    return 5000;

                return int.Parse(File.ReadAllText(ruta).Trim());
            }
            catch
            {
                EventLog.WriteEntry("MiPrimerServicio", "Error leyendo puerto.txt");
                return 5000;
            }
        }

        //protected override void OnPause()
        //{
        //}

        //protected override void OnContinue()
        //{
        //}

    }
}

// Entregar