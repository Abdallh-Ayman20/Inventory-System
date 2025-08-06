using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IUser
    {
        public ICollection<User> GetAll();
        public bool Delete(int id);
        public bool Login(User user);
        public bool Register(User user);
        public User CheckExist(string email);
        public bool Logout(int id);
    }
    public class ClsUser : IUser
    {
        ProjectContext context;
        public ClsUser(ProjectContext ctx)
        {
            context = ctx;
        }

        public User CheckExist(string email)
        {
            try
            {
                var exist = context.Users.FirstOrDefault(x => x.Email == email);
                return exist;
            }
            catch
            {
                return new User();
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var user = context.Users.Find(id);
                context.Users.Remove(user);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public ICollection<User> GetAll()
        {
            try
            {
                var users = context.Users.ToList();
                return users;
            }
            catch
            {
                return new List<User>();
            }
        }

        public bool Login(User user)
        {
            try
            {
                var exist = CheckExist(user.Email);
                if(exist.Password==user.Password)
                {
                    exist.isLogged=true;
                    //context.Entry(user).State=Microsoft.EntityFrameworkCore.EntityState.Modified;
                    context.SaveChanges();
                    return true;
                }                    
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool Register(User user)
        {
            try
            {
                context.Users.Add(user);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Logout(int id)
        {
            try
            {
                var user = context.Users.Find(id);
                if (user!=null)
                {
                    user.isLogged = false;
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
