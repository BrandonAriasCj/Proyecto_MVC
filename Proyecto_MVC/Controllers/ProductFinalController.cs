using Proyecto_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto_MVC.Controllers
{
    public class ProductFinalController : Controller
    {
        // GET: ProductFinal
        public ActionResult Index()
        {
            if (Session["products"] == null)
            {
                List<ProductModel> products = new List<ProductModel>();
                products.Add(new ProductModel { Id = 1, Name = "Laptop", Price = 999.99m });
                products.Add(new ProductModel { Id = 2, Name = "Smartphone", Price = 499.99m });
                products.Add(new ProductModel { Id = 3, Name = "Tablet", Price = 299.99m });
                Session["products"] = products;
            }
            return View((List<ProductModel>)Session["products"]);
        }

        // GET: ProductFinal/Details/5
        public ActionResult Details(int id)
        {
            List<ProductModel> products = (List<ProductModel>)Session["products"];
            ProductModel product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: ProductFinal/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductFinal/Create
        [HttpPost]
        public ActionResult Create(FormCollection model)
        {
            try
            {
                List<ProductModel> products = (List<ProductModel>)Session["products"];
                ((List<ProductModel>)Session["products"]).Add(new ProductModel
                {
                    Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1,
                    Name = model["Name"],
                    Price = decimal.Parse(model["Price"])
                });

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Edit/5
        public ActionResult Edit(int id)
        {
            List<ProductModel> products = (List<ProductModel>)Session["products"];
            ProductModel product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: ProductFinal/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                List<ProductModel> products = (List<ProductModel>)Session["products"];
                ProductModel product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    product.Name = collection["Name"];
                    product.Price = decimal.Parse(collection["Price"]);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductFinal/Delete/5
        public ActionResult Delete(int id)
        {
            List<ProductModel> products = (List<ProductModel>)Session["products"];
            ProductModel product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: ProductFinal/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                List<ProductModel> products = (List<ProductModel>)Session["products"];
                ProductModel product = products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    products.Remove(product);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
