using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using tarefa5.Models;

namespace tarefa5.Controllers
{
    public class HomeController : Controller
    {
        private static List<ComentarioSeguro> comentarios = new List<ComentarioSeguro>();

        public IActionResult Index()
        {
            return View(comentarios);
        }

        [HttpPost]
        public IActionResult Adicionar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return RedirectToAction("Index");
            }

            string textoSeguro = WebUtility.HtmlEncode(texto);

            comentarios.Add(new ComentarioSeguro
            {
                ConteudoSeguro = textoSeguro
            });

            return RedirectToAction("Index");
        }
    }
}