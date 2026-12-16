using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Ex_ASP_NET_MVC.Models;
using Ex_ASP_NET_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Ex_ASP_NET_MVC.Controllers
{
    public class EventosController : Controller
    {

        private static List<Evento> _eventos = new()
        {
          new Evento {Id = 1, Nome = "CCXP", Descricao = "um evento focado na cultura geek", Local = "São Paulo", DataEvento = new DateTime(2026, 11, 25), QuantidadeVagas = 500, ValorIngresso = 13},
          new Evento {Id = 2, Nome = "MasterChef", Descricao = "um evento focado na culinaria regional da bahia", Local = "Bahia", DataEvento = new DateTime(2067,12,22), QuantidadeVagas = 600, ValorIngresso = 70}
        };

        public IActionResult Index()
        {
            return View(_eventos);
        }



        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Evento evento)
        {
            if (!ModelState.IsValid)
            {
                return View(evento); // retornar para a View de cadastro com erros de validação
            }

            evento.Id = _eventos.Any() ? _eventos.Max(a => a.Id) + 1 : 1;
            _eventos.Add(evento);

            return RedirectToAction("Index");
        }

         [HttpGet]
        public IActionResult Buscar()
        {
            return View(new BuscaEventoViewModel());
        }

       [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Buscar(BuscaEventoViewModel model)
        {
            var query = _eventos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.NomeBusca))
            {
                query = query.Where(e => e.Nome.Contains(model.NomeBusca, StringComparison.OrdinalIgnoreCase));
            }    

            model.Resultados = query.ToList();
            return View(model);
        }
    }
}