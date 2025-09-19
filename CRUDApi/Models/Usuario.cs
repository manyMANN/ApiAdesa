using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUDApi.Models
{
    public class Usuario : IdentityUser
    {
        public string Nombre { get; set; }
        //Reacion con la tabla Puesto
        [ForeignKey("Puesto")]
        public string PuestoId { get; set; }
        public Puesto Puesto { get; set; }
    }
}
