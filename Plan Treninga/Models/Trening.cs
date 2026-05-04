using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Plan_Treninga.Models
{
    public class Trening
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv vežbe je obavezan")]
        [Display(Name = "Naziv vežbe")]
        public string NazivVezbe { get; set; }

        [Required(ErrorMessage = "Izaberite kategoriju")]
        public string Kategorija { get; set; }

        [Range(1, 500, ErrorMessage = "Težina mora biti između 1 i 500kg")]
        public int Tezina { get; set; }

        [Required(ErrorMessage = "Unesite broj ponavljanja")]
        [Display(Name = "Ponavljanja")]
        public int BrojPonavljanja { get; set; }
    }
}