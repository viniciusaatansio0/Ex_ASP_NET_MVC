using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Threading.Tasks;
using Ex_ASP_NET_MVC.Models;

namespace Ex_ASP_NET_MVC.ViewModels
{
    public class BuscaEventoViewModel
    {
        internal string termoPersquisado;

        public string? NomeBusca { get; set; }

        public string? LocalBusca { get; set; }
        public DateTime? DataInicial { get; set; }
        public List<Evento> Resultados { get; set; }
    }
}