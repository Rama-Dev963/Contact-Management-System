public class ContactService
{
    ContactRepository repo=new ContactRepository();
    public bool Add(Contact contact)
    {
        if (contact == null)
            return false;
        if (string.IsNullOrWhiteSpace(contact.FirstName) || string.IsNullOrWhiteSpace(contact.Number))
            return false;
        if (!contact.Number.StartsWith("+"))
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
        if (!contact.Number.StartsWith("+"))
            return false;

        if (contact.Number.Length < 9 || contact.Number.Length > 16)
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
        return repo.Add(contact);
    }
    public List<Contact> GetAll()
    {
        return repo.GetAll();
    }
    public bool Update(Contact contact)
    {
        if (contact == null)
            return false;
        if (string.IsNullOrWhiteSpace(contact.FirstName) ||string.IsNullOrWhiteSpace(contact.Number))
            return false;
        if (!contact.Number.StartsWith("+"))
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
        if (!contact.Number.StartsWith("+"))
            return false;

        if (contact.Number.Length < 9 || contact.Number.Length > 16)
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
        return repo.Update(contact);
    }
    public bool Delete(Contact contact)
    {
        if (contact == null)
            return false;

        return repo.Delete(contact);
    }
    public List<Contact> Search(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return new List<Contact>();//==>يعني بترجع قائمة فاضية 

        return repo.Search(searchText);
    }
}

