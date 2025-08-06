using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface ICategory
    {
        public List<Category> GetAll();
        public Category GetById(int id);
        public bool Save(Category category);
        public bool Delete(int id);
    }
    public class ClsCategory:ICategory
    {
        ProjectContext context;
        public ClsCategory(ProjectContext ctx)
        {
            context = ctx;
        }
        public List<Category> GetAll()
        {
            try
            {
                var categorey = context.Categories.ToList();
                
                return categorey;
            }
            catch
            {             
                return new List<Category>();
            }
        }
        public Category GetById(int id)
        {
            try
            {
                var category = context.Categories.Find(id);
                return category;
            }
            catch
            {
                return new Category();
            }
        }
        public bool Save(Category category)
        {
            try
            {
                if (category.CategoryId == 0)
                {
                   
                    context.Categories.Add(category);
                }
                else
                {                    
                    context.Entry(category).State = EntityState.Modified;
                }
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                var category = context.Categories.Find(id);
                context.Categories.Remove(category);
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
