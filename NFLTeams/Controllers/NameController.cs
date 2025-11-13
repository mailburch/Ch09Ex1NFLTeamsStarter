using Microsoft.AspNetCore.Mvc;
using NFLTeams.Models;

namespace NFLTeams.Controllers
{
    public class NameController : Controller
    {
        // GET: /Name
        [HttpGet]
        public ViewResult Index()
        {
            // Use session wrapper
            var session = new NFLSession(HttpContext.Session);

            // Build the model (same as Favorites/Index but includes Username)
            var model = new TeamsViewModel
            {
                ActiveConf = session.GetActiveConf(),
                ActiveDiv = session.GetActiveDiv(),
                Teams = session.GetMyTeams(),
                Username = session.GetName()
            };

            return View(model);
        }

        // POST: /Name/Change
        [HttpPost]
        public RedirectToActionResult Change(TeamsViewModel model)
        {
            var session = new NFLSession(HttpContext.Session);

            // Save username to session
            session.SetName(model.Username);

            // Redirect back to Name/Index
            return RedirectToAction("Index");
        }
    }
}
