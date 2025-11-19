
using MeuPrimeiroMvc.Contexts;
using MeuPrimeiroMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeuPrimeiroMvc.Controllers
{
    [Route("[controller]")]
    public class JogadorController : Controller
    {
        ProjetoTesteContext context = new ProjetoTesteContext();

        public IActionResult Index()
        {

            //forma de listar todos os itens da tabela de (equipe)
            var listajogador = context.Jogadors.Include("IdEquipeNavigation").ToList();
            // passar a tela 
            ViewBag.listajogador = listajogador;

            //forma de listar todos os itens da tabela de (equipe)
            var listaEquipes = context.Equipes.ToList();
            // passar a tela 
            ViewBag.ListaEquipes = listaEquipes;


            return View();
        }

        [Route("cadastrar")]
        public IActionResult CadastrarJogador(Jogador jogador)
        {
            //armazenar a equipe no banco de dados
            context.Add(jogador);
            // Registrar as alterações no banco de dados  
            context.SaveChanges();

            return RedirectToAction("Index");

        }

        [Route("ExcluirJogador/{idEquipe}")]
        public IActionResult ExcluirJogador(int idEquipe)
        {
            // pegar o id de refe=rencia e vou procurar a equipe no banco de dados 
            Jogador jogador = context.Jogadors.FirstOrDefault(x => x.Id == idEquipe);
            // select *from Equipe where id == (valor da equipe da tabela)
            context.Remove(jogador);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Route("Atualizar/{id}")]
        public IActionResult Atualizar(int id)
        {
           Jogador jogador = context.Jogadors.FirstOrDefault(x => x.Id == id);

            ViewBag.Jogadors = jogador;

            return View();
        }

        [Route("AtualizarJogador")]
        public IActionResult AtualizarJogador(Jogador jogador)
        {
            context.Jogadors.Update(jogador);

            context.SaveChanges();
            
            return RedirectToAction("Index");
        }
    }
}