namespace HostingPlatform.API.Models

    //  DTO para las acciones de instancias
    // con este DTO recibo el ID de la instancia que deseo detener o terminar
{
    public class InstanceActionRequest
    {
        public string InstanceId { get; set; }
    }
}
