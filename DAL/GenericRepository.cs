using Microsoft.EntityFrameworkCore;
public class GenericRepository<T> where T : class
{
    protected ContactsDbContext context = new ContactsDbContext();


    public List<T> GetAll()
    {
        return context.Set<T>().AsNoTracking().ToList();

    }

    public bool Add(T item)
    {
        context.Set<T>().Add(item);
        return context.SaveChanges() > 0;
    }

    public bool Update(T item)
    {
        context.Set<T>().Update(item);
        return context.SaveChanges() > 0;
    }

    public bool Delete(T item)
    {
        context.Set<T>().Remove(item);
        return context.SaveChanges() > 0;
    }
}
}
