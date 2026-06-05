using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace _Catalogo_de_Produtos
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            List<string> nomes = new List<string>
            {
                "Teclado Mecânico",
                "Mouse",
                "Mousepad",
                "Cabo HDMI",
                "Headset"
            };

            List<double> precos = new List<double>
            {
                350.00,
                220.00,
                45.90,
                30.90,
                230.00
            };

            ViewBag.NomesProdutos = nomes;
            ViewBag.PrecosProdutos = precos;

            return View();
        }
    }
}