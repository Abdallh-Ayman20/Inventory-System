using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IProduct
    {
        public ICollection<VwProduct> GetAll();
        public Product GetById(int id);
        public bool Delete(int id);
        public bool Save(Product product);
    }
    public class ClsProduct : IProduct
    {
        ProjectContext context;
        public ClsProduct(ProjectContext context)
        {
            this.context = context;
        }
        public bool Delete(int id)
        {
            try
            {
                var product = context.Products.Find(id);
                context.Products.Remove(product);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Product GetById(int id)
        {
            try
            {
                var product = context.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
                return product;
            }
            catch
            {
                return new Product();
            }
        }

        public ICollection<VwProduct> GetAll()
        {
            try
            {
                var products = context.Products
                                .Join
                                (context.Categories,
                                p => p.CategoryId,
                                c => c.CategoryId,
                                (p, c) => new VwProduct
                                {
                                    ProductId = p.ProductId,
                                    Title = p.Title,
                                    Price = p.Price,
                                    Quantity = p.Quantity,
                                    Image = p.ImagePath,
                                    CategoryName = p.Category.Name
                                }
                    ).ToList();
                return products;
            }
            catch
            {
                return new List<VwProduct>();
            }
        }

        public bool Save(Product product)
        {
            try
            {
                if (product.ProductId == 0)
                {
                    //product not exist
                    //add
                    //product.ImagePath = "~/Images/Product";
                    context.Products.Add(product);
                }
                else
                {
                    //product exist
                    //update
                    //tracking
                    //product.ImagePath = "~/Images/Product";
                    context.Entry(product).State = EntityState.Modified;
                }
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
