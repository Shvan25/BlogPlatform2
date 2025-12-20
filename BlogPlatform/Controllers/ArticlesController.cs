using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Data.Interfaces;
using BlogPlatform.Data.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogPlatform.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ITagService _tagService;

        public ArticlesController(IArticleService articleService, ITagService tagService)
        {
            _articleService = articleService;
            _tagService = tagService;
        }

        // 7. Просмотр всех статей - GET: /Articles
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var articles = await _articleService.GetAllArticlesWithTagsAsync();
            return View(articles);
        }

        // 3. Просмотр конкретной статьи - GET: /Articles/Details/{id}
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
                return NotFound();

            // Увеличиваем счетчик просмотров
            await _articleService.IncrementViewCountAsync(id);

            return View(article);
        }

        // 3. Добавление статьи - GET: /Articles/Create
        [HttpGet("Create")]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var tags = await _tagService.GetAllTagsAsync();
            ViewBag.Tags = tags;
            return View();
        }

        // 3. Редактирование статьи - GET: /Articles/Edit/{id}
        [HttpGet("Edit/{id}")]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (article.AuthorId != userId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
                return Forbid();

            var tags = await _tagService.GetAllTagsAsync();
            ViewBag.Tags = tags;

            var model = new UpdateArticleDTO
            {
                Title = article.Title,
                Content = article.Content,
                Excerpt = article.Excerpt,
                CoverImageUrl = article.CoverImageUrl,
                IsPublished = article.IsPublished,
                TagIds = article.Tags.Select(t => t.Id).ToList()
            };

            ViewBag.Article = article;
            return View(model);
        }

        // 3. Удаление статьи - GET: /Articles/Delete/{id}
        [HttpGet("Delete/{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (article.AuthorId != userId && !User.IsInRole("Admin"))
                return Forbid();

            return View(article);
        }

        // POST: /Articles/Create
        [HttpPost("Create")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateArticleDTO articleDto)
        {
            if (!ModelState.IsValid)
            {
                var tags = await _tagService.GetAllTagsAsync();
                ViewBag.Tags = tags;
                return View(articleDto);
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var article = await _articleService.CreateArticleAsync(articleDto, userId);

            return RedirectToAction(nameof(Details), new { id = article.Id });
        }

        // POST: /Articles/Edit/{id}
        [HttpPost("Edit/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateArticleDTO articleDto)
        {
            if (!ModelState.IsValid)
            {
                var tags = await _tagService.GetAllTagsAsync();
                ViewBag.Tags = tags;
                return View(articleDto);
            }

            var existingArticle = await _articleService.GetArticleByIdAsync(id);
            if (existingArticle == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (existingArticle.AuthorId != userId && !User.IsInRole("Admin") && !User.IsInRole("Moderator"))
                return Forbid();

            var article = await _articleService.UpdateArticleAsync(id, articleDto);
            return RedirectToAction(nameof(Details), new { id = article.Id });
        }

        // POST: /Articles/Delete/{id}
        [HttpPost("Delete/{id}")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (article.AuthorId != userId && !User.IsInRole("Admin"))
                return Forbid();

            await _articleService.DeleteArticleAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}