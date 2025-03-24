// HostingPlatform.API/Models/TimeResponse.cs
// Este modelo se usará únicamente para mapear el resultado de una consulta y no se creará una tabla en la base de datos
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HostingPlatform.API.Models
{
    //[NotMapped]
    [Keyless]
    public class TimeResponse
    {
        public DateTime CurrentTime { get; set; }
    }
}
