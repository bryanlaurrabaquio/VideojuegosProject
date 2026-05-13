using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideojuegosProject.Models;

namespace VideojuegosProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetPost()
        {
            var listaPost = new List<PostVideojuego>
            { new PostVideojuego {
                Id = 1,
                Titulo = "Analisis GTAV Lo que esperamos",
                Contenido = "El trailer nos quedo a deber....",
                Autor = "Bry",
                FechaPublicacion = "2026-05-06",
                Categoria = "News"
            },

                new PostVideojuego {
                    Id = 2,
                    Titulo = "Nos quedo a deber el CTR",
                    Contenido = "Naughty Dog no entrego para switch 2 el ....",
                    Autor = "Susana",
                    FechaPublicacion = "2026-05-06",
                    Categoria = "News"


                }
            };
            return Ok(listaPost);
        }
    }
}
