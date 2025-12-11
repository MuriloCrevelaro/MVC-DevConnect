using System.Threading.Tasks;
using DevConnect.Contexts;
using DevConnect.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastroAluno.Controllers
{
    public class FeedController : Controller
    {
        private readonly DevConnectContext _context;
        private readonly ILogger<FeedController> _logger;

        public FeedController(ILogger<FeedController> logger, DevConnectContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            
            //São todas as publicacaos
            List<TbPublicacao> publicacaos = await _context.TbPublicacao.ToListAsync();
            //listar as publis
            return View(publicacaos);
        }

        [HttpPost]
        public async Task<IActionResult> Index(IFormCollection form)
        {
            // Console.WriteLine($"{form["NomeCompleto"]}");
            // Console.WriteLine($"{form.Files[0].FileName}");

            TbPublicacao novaPostagem = new TbPublicacao
            {
                Descricao = form["Descricao"].ToString(),
                ImagemUrl = form["ImagemUrl"].ToString(),
            };

            if (form.Files.Count > 0)
            {
                var file = form.Files[0];
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");


                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                var path = Path.Combine(folder, file.FileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                ;

                novaPostagem.ImagemUrl = file.FileName;
            }
            try
            {
                List<TbPublicacao> publicacaos = await _context.TbPublicacao.Include(p => p.IdUsuarioNavigation).ToListAsync();
                _context.TbPublicacao.Add(novaPostagem);

                await _context.SaveChangesAsync();
                ViewBag.novaPostagemCadastrada = "Cadastrado";

                return View();
            }
            catch (System.Exception)
            {
                ViewBag.novaPostagemCadastrada = "Nao cadastrado";
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}