using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blog.APIs.Models;
using Blog.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure.Data
{
    public class RDbContext : DbContext
    {
        public RDbContext(DbContextOptions<RDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Category> Categories { get; set; }
        


        }
    }

