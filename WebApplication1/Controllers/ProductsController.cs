using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        // --- Método auxiliar para obtener o crear la lista en sesión ---
        private List<ProductModel> GetProductsFromSession()
        {
            if (Session["Products"] == null)
            {
                Session["Products"] = new List<ProductModel>
                {
                    new ProductModel { Id = 1, Nombre = "Laptop", Descripcion = "Laptop Lenovo IdeaPad 3", Precio = 3500, Stock = 10, Categoria = "Electrónica" },
                    new ProductModel { Id = 2, Nombre = "Mouse", Descripcion = "Mouse inalámbrico Logitech", Precio = 80, Stock = 50, Categoria = "Accesorios" },
                    new ProductModel { Id = 3, Nombre = "Silla", Descripcion = "Silla ergonómica de oficina", Precio = 500, Stock = 5, Categoria = "Muebles" }
                };
            }

            return (List<ProductModel>)Session["Products"];
        }

        // GET: Products
        public ActionResult Index()
        {
            var products = GetProductsFromSession();
            return View(products);
        }

        // GET: Products/Details/5
        public ActionResult Details(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // GET: Products/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        public ActionResult Create(ProductModel model)
        {
            try
            {
                var products = GetProductsFromSession();

                // Asigna un nuevo ID automáticamente
                model.Id = products.Any() ? products.Max(p => p.Id) + 1 : 1;

                products.Add(model);
                Session["Products"] = products;

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Products/Edit/5
        public ActionResult Edit(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, ProductModel model)
        {
            try
            {
                var products = GetProductsFromSession();
                var product = products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return HttpNotFound();

                // Actualizar datos
                product.Nombre = model.Nombre;
                product.Descripcion = model.Descripcion;
                product.Precio = model.Precio;
                product.Stock = model.Stock;
                product.Categoria = model.Categoria;

                Session["Products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Products/Delete/5
        public ActionResult Delete(int id)
        {
            var products = GetProductsFromSession();
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var products = GetProductsFromSession();
                var product = products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                    products.Remove(product);

                Session["Products"] = products;
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
