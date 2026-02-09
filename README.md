Servidor de Fecha y Hora - Servicio de Windows

Autor: Fabian Andres

Aplicación que implementa un servidor TCP multihilo que responde a los comandos TIME, DATE y ALL. El servidor se ejecuta como un servicio de Windows y no puede cerrarse mediante comandos del cliente, únicamente desde el panel de Servicios.

==================================================
		INSTALACIÓN
==================================================

Leer "InstalacionGuiada.txt".

==================================================
INICIO DEL SERVICIO
==================================================

sc start ServicioHora

==================================================
PARADA DEL SERVICIO
==================================================

sc stop ServicioHora

==================================================
DESINSTALACIÓN
==================================================

sc delete ServicioHora

==================================================
COMANDOS VÁLIDOS
==================================================

TIME  -> devuelve la hora
DATE  -> devuelve la fecha
ALL   -> devuelve fecha y hora

"otro" -> error
