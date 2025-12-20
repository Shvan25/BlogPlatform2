using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;

namespace BlogPlatform.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            ViewData["StatusCode"] = statusCode;
            ViewData["Title"] = "Ошибка";

            switch (statusCode)
            {
                case 403:
                    ViewData["Title"] = "Доступ запрещен";
                    return View("AccessDenied");
                case 404:
                    ViewData["Title"] = "Страница не найдена";
                    return View("NotFound");
                case 401:
                    ViewData["Title"] = "Неавторизованный доступ";
                    return View("Unauthorized");
                default:
                    ViewData["Title"] = "Ошибка";
                    return View("Error");
            }
        }

        [Route("Error")]
        public IActionResult Error()
        {
            var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            ViewData["Title"] = "Что-то пошло не так";
            ViewData["ErrorMessage"] = exceptionHandlerPathFeature?.Error?.Message;
            ViewData["Path"] = exceptionHandlerPathFeature?.Path;
            ViewData["StackTrace"] = exceptionHandlerPathFeature?.Error?.StackTrace;

            // Логирование ошибки (в реальном проекте лучше использовать ILogger)
            if (exceptionHandlerPathFeature?.Error != null)
            {
                Console.WriteLine($"Ошибка: {exceptionHandlerPathFeature.Error.Message}");
                Console.WriteLine($"Путь: {exceptionHandlerPathFeature.Path}");
                Console.WriteLine($"Stack Trace: {exceptionHandlerPathFeature.Error.StackTrace}");
            }

            return View("Error");
        }

        [Route("AccessDenied")]
        public IActionResult AccessDenied()
        {
            ViewData["Title"] = "Доступ запрещен";
            ViewData["StatusCode"] = 403;
            return View();
        }

        [Route("NotFound")]
        public IActionResult NotFoundPage()
        {
            ViewData["Title"] = "Страница не найдена";
            ViewData["StatusCode"] = 404;
            return View();
        }

        [Route("Unauthorized")]
        public IActionResult UnauthorizedAccess()
        {
            ViewData["Title"] = "Неавторизованный доступ";
            ViewData["StatusCode"] = 401;
            return View();
        }
    }
}