using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TB4.MvcApp.Models;

namespace TB4.MvcApp.Controllers;

public class BlogResponseModel
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class CommentResponseModel
{
    public string UserName { get; set; } = string.Empty;
    public string CommentText { get; set; } = string.Empty;
    public DateTime PostedAt { get; set; }
}

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        //string name = "Mg Mg";
        //return View("Index", name);

        try
        {
            //throw new Exception("Simulated exception for testing purposes.");

            BlogResponseModel model = new BlogResponseModel();
            model.Title = "Introducing .NET 8";
            model.Author = "Mg Mg";
            model.Content = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

            var comments = new List<CommentResponseModel>
{
    new CommentResponseModel
    {
        UserName = "Aung Aung",
        CommentText = "Great introduction to .NET 8!",
        PostedAt = DateTime.Now.AddMinutes(-120)
    },
    new CommentResponseModel
    {
        UserName = "Su Su",
        CommentText = "Very informative article.",
        PostedAt = DateTime.Now.AddMinutes(-95)
    },
    new CommentResponseModel
    {
        UserName = "Kyaw Kyaw",
        CommentText = "Looking forward to trying these new features.",
        PostedAt = DateTime.Now.AddMinutes(-80)
    },
    new CommentResponseModel
    {
        UserName = "Hla Hla",
        CommentText = "Thanks for sharing this blog.",
        PostedAt = DateTime.Now.AddMinutes(-70)
    },
    new CommentResponseModel
    {
        UserName = "Moe Moe",
        CommentText = "The performance improvements sound amazing.",
        PostedAt = DateTime.Now.AddMinutes(-60)
    },
    new CommentResponseModel
    {
        UserName = "Ko Ko",
        CommentText = "Can you write more about ASP.NET Core updates?",
        PostedAt = DateTime.Now.AddMinutes(-45)
    },
    new CommentResponseModel
    {
        UserName = "Nandar",
        CommentText = "Clear and easy to understand explanation.",
        PostedAt = DateTime.Now.AddMinutes(-30)
    },
    new CommentResponseModel
    {
        UserName = "Zaw Zaw",
        CommentText = "Nice overview for beginners.",
        PostedAt = DateTime.Now.AddMinutes(-25)
    },
    new CommentResponseModel
    {
        UserName = "May Thu",
        CommentText = "This helped me a lot, thank you!",
        PostedAt = DateTime.Now.AddMinutes(-15)
    },
    new CommentResponseModel
    {
        UserName = "Than Than",
        CommentText = "Waiting for the next blog post 👍",
        PostedAt = DateTime.Now.AddMinutes(-5)
    }
};

            ViewData["Comments"] = comments;
            ViewBag.CommentCount = comments.Count;
            ViewBag.Comments = comments;
            TempData["LastUpdated"] = DateTime.Now.ToString("g");

            return View(model);
        }
        catch (Exception ex)
        {
            ViewBag.ErrorMessage = ex.Message;
            ViewData["ErrorMessage"] = ex.Message;
            TempData["ErrorMessage"] = ex.Message;
            return Redirect("/Home/TestError");
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult TestError()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
