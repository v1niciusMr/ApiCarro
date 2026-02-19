using Microsoft.EntityFrameworkCore;
using MinhaApi.ApiModels;

namespace MinhaApi.Data;

    public class PersonContext : DbContext    
    {
        public DbSet<CarroModels> People { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Carro.sqlite");
        base.OnConfiguring(optionsBuilder); 
    }
}