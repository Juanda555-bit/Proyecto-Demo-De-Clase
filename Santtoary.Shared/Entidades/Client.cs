using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Santtooary.Shared.Entidades
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }
        public string MedicalNotes { get; set; }
        public string Document { get; set; }

        public ICollection<Appointment> Appointments { get; set; }
    }
}
