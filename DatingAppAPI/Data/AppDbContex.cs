using System;
using Microsoft.EntityFrameworkCore;

namespace DatingAppAPI.Data;

public class AppDbContex (DbContextOptions options) : DbContext(options)
{
  public  DbSet<AppUser> Users {get;set;}
}
