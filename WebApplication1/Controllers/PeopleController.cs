using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PeopleController : Controller
    {
        // --- Método auxiliar para obtener o crear la lista en Session ---
        private List<PersonModel> GetPeopleFromSession()
        {
            // Si la sesión no existe, crearla
            if (Session["People"] == null)
            {
                Session["People"] = new List<PersonModel>
                {
                    new PersonModel { Id = 1, FirstName = "John", LastName = "Doe" },
                    new PersonModel { Id = 2, FirstName = "Jane", LastName = "Smith" },
                    new PersonModel { Id = 3, FirstName = "Michael", LastName = "Johnson" }
                };
            }

            return (List<PersonModel>)Session["People"];
        }

        // GET: People
        public ActionResult Index()
        {
            var people = GetPeopleFromSession();
            return View(people);
        }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // GET: People/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        public ActionResult Create(PersonModel model)
        {
            try
            {
                var people = GetPeopleFromSession();

                // Asignar un nuevo Id automáticamente
                model.Id = people.Any() ? people.Max(p => p.Id) + 1 : 1;

                people.Add(model);
                Session["People"] = people;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // POST: People/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PersonModel model)
        {
            try
            {
                var people = GetPeopleFromSession();
                var person = people.FirstOrDefault(p => p.Id == id);
                if (person == null)
                    return HttpNotFound();

                person.FirstName = model.FirstName;
                person.LastName = model.LastName;

                Session["People"] = people;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            var people = GetPeopleFromSession();
            var person = people.FirstOrDefault(p => p.Id == id);
            if (person == null)
                return HttpNotFound();

            return View(person);
        }

        // POST: People/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var people = GetPeopleFromSession();
                var person = people.FirstOrDefault(p => p.Id == id);

                if (person != null)
                    people.Remove(person);

                Session["People"] = people;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
