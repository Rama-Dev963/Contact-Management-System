public class ContactService
{
    ContactRepository repo=new ContactRepository();
    private bool IsNumberOnly(string value)//==>دالة مشان ما اخلي الاسم و الكنية ارقام بس في التعديل والاضافة
    {

        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] < '0' || value[i] > '9')
                return false;
        }

        return true;
    }
    public bool Add(Contact contact)
    {
        if (contact == null)
            return false;
        if (string.IsNullOrWhiteSpace(contact.FirstName) || string.IsNullOrWhiteSpace(contact.Number))
            return false;
        if (IsNumberOnly(contact.FirstName))
            return false;
        if (!string.IsNullOrWhiteSpace(contact.LastName) && IsNumberOnly(contact.LastName))
            return false;
        if (!contact.Number.StartsWith("+"))
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
       
        if (contact.Number.Length < 9 || contact.Number.Length > 16)
            return false;
        List<Contact> contacts = repo.GetAll();

        for (int i = 0; i < contacts.Count; i++)//Trim() لتجاهل المسافات الزائدة
                                                //ToLower() حتى ما يفرق بين الأحرف الكبيرة والصغيرة
        {
            if (contacts[i].FirstName.Trim().ToLower() == contact.FirstName.Trim().ToLower() &&
                contacts[i].LastName.Trim().ToLower() == contact.LastName.Trim().ToLower())
            {
                return false;
            }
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
        if (IsNumberOnly(contact.FirstName))
            return false;
        if (!string.IsNullOrWhiteSpace(contact.LastName) && IsNumberOnly(contact.LastName))
            return false;
        if (!contact.Number.StartsWith("+"))
            return false;

        for (int i = 1; i < contact.Number.Length; i++)
        {
            if (contact.Number[i] < '0' || contact.Number[i] > '9')
                return false;
        }
        if (contact.Number.Length < 9 || contact.Number.Length > 16)
            return false;
        List<Contact> contacts = repo.GetAll();

        for (int i = 0; i < contacts.Count; i++)
        {
            if (contacts[i].Id != contact.Id &&
                contacts[i].FirstName.Trim().ToLower() == contact.FirstName.Trim().ToLower() &&
                contacts[i].LastName.Trim().ToLower() == contact.LastName.Trim().ToLower())
            {
                return false;
            }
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



