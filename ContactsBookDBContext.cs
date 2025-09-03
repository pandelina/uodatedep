using Microsoft.EntityFrameworkCore;

namespace updateddetyraep.Models
{
    public class ContactsBookDBContext : DbContext
    {

        public ContactsBookDBContext(DbContextOptions<ContactsBookDBContext> options) : base(options) 
        {
        
        }
        public DbSet<Contact> Contacts { get; set; }

    }
}
