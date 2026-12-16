using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Ex_ASP_NET_MVC.Models
{
    public class Evento
    {
        public int Id { get; set; }

        [StringLength(80, MinimumLength = 5, ErrorMessage = "Nome deve conter entre 5 a 80 caracteres.")]
        [Required(ErrorMessage = "O nome é obrigatorio")]
        public string Nome { get; set; } = string.Empty;
        [MinLength(10, ErrorMessage = "a descrição deve conter no minimo 10 caracteres")]
        [Required(ErrorMessage = "a descrição é obrigatoria")]
        public string Descricao { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 3, ErrorMessage = "o Local deve conter entre 3 a 100 caracteres.")]
        [Required(ErrorMessage = "O Local é obrigatorio")]
        public string Local { get; set; } = string.Empty;
        public DateTime DataEvento { get; set; }

        [Range(1, 1000, ErrorMessage = "a quantidade de vagas deve estar entre 1 e 1000")]
        public int QuantidadeVagas { get; set; }
        public decimal ValorIngresso { get; set; }
    }
}