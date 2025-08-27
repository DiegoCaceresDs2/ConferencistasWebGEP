using ConferencistasWeb.Clases;

namespace ConferencistasWeb.Servicios
{
    public class ContactoService
    {
        private readonly ILogger<ContactoService> _logger;

        public ContactoService(ILogger<ContactoService> logger)
        {
            _logger = logger;
        }

        public Task EnviarMensajeAsync(Contacto contacto)
        {
            // Aquí puedes conectarte a tu BD o API
            _logger.LogInformation($"📩 Mensaje recibido de {contacto.Nombre} ({contacto.Correo}): {contacto.Mensaje}");

            return Task.CompletedTask;
        }
    }
}