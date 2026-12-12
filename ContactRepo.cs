using Microsoft.EntityFrameworkCore;
using System.Linq;
public class ContactRepository : GenericRepository<Contact>
{
    public List<Contact> Search(string searchText)
    {
        return context.Set<Contact>()
            .Where(c =>c.FirstName.Contains(searchText) ||
                c.LastName.Contains(searchText) ||
                c.Number.Contains(searchText)).AsNoTracking().ToList();
    }
    
}

