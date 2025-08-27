using Microsoft.EntityFrameworkCore;
using NotesApi.Models;

namespace NotesApi.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) 
        {
            
        }

        public DbSet<Note> Notes { get; set; }  
    }
}
