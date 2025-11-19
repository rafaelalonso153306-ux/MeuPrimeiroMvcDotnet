
using MeuPrimeiroMvc.Contexts;
using MeuPrimeiroMvc.Models;
using MeuPrimeiroMvc.Views;
using Microsoft.AspNetCore.Mvc;


namespace MeuPrimeiroMvc.Controllers
{
    [Route("[controller]")]
    public class EquipeController : Controller
    {
        // criar uma (instância) sobre a comunicação do meu banco de dados
        ProjetoTesteContext context = new ProjetoTesteContext();
        public IActionResult Index()
        {
            //forma de listar todos os itens da tabela de (equipe)
            var listaEquipes = context.Equipes.ToList();
            // passar a tela 
            ViewBag.listaEquipes = listaEquipes;
            return View();
        }

        [Route("cadastrar")]
        public IActionResult CadastrarEquipe(IFormCollection formEquipe) //recebendo dados no padrão formdata para trablhar com arvuivos
        {
            if (formEquipe.Files.Count > 0)
            {
                var arvuivoAnexado = formEquipe.Files[0];

                var pastaArmazenamento = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/equipe");
                //  Directory.GetCurrentDirectory(), função para pegar a localização da psta do projeto 
                //Criar a pasta wwwroot é o local configurado para aceessar arquivos no navegador

                if (!Directory.Exists(pastaArmazenamento))
                {
                    // Caso nao exista o projeto fica responsavel por criar essa pasta
                    Directory.CreateDirectory(pastaArmazenamento);
                }

                //passando a localizaçao da pasta  de armazenamento + o m=nome do arquivo aser salvo
                var arquivoArmazenado = Path.Combine(pastaArmazenamento, arvuivoAnexado.FileName);

                //chamamos uma funcao do c# para criaçao de arquivo dento da pasta de armazenamento
                using (var stream = new FileStream(arquivoArmazenado, FileMode.Create))
                {
                    // Para esse arquivo copiamos o conteudo do arquivo anexado
                    arvuivoAnexado.CopyTo(stream);
                }

                //criando o objeto equipe para cadastro
                Equipe equipe = new Equipe()
                {
                    Nome = formEquipe["Nome"],
                    Imagem = arvuivoAnexado.FileName,
                };

                //armazenar a equipe no banco de dados
                context.Add(equipe);
            }
            else
            {

                Equipe equipe = new Equipe()
                {
                    Nome = formEquipe["Nome"],
                    Imagem = "padrãosss.jpg",
                };

                //armazenar a equipe no banco de dados
                context.Add(equipe);
            }

            // Registrar as alterações no bancode dados  
            context.SaveChanges();

            return RedirectToAction("Index");
        }
        //Na rota de excluir, vamos capturar o id que vem na url
        [Route("ExcluirEquipe/{idEquipe}")]
        public IActionResult ExcluirEquipe(int idEquipe)


        {
            List<Jogador> listaJogadores = context.Jogadors.Where(x => x.IdEquipe == idEquipe).ToList();
            if (listaJogadores.Count > 0)
            {
                foreach (Jogador jogador in listaJogadores)
                {
                    context.Remove(jogador);
                }
                context.SaveChanges();
            }
            // pegar o id de refe=rencia e vou procurar a equipe no banco de dados 
            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);
            // select *from Equipe where id == (valor da equipe da tabela)
            context.Remove(equipe);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        [Route("Atualizar/{idEquipe}")]
        public IActionResult Atualizar(int idEquipe)
        {
            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);

            ViewBag.Equipe = equipe;
            return View();
        }
        [Route("AtualizarEquipe")]
        public IActionResult AtualizarEquipe(Equipe equipe)
        {
            context.Equipes.Update(equipe);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}