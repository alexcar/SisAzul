using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class Customer: Person, INullObject<Customer>
{
    public Customer(string name, string email, string phone, Address address)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
    }

    public Customer()
    {
    }

    public void Create()
    {
        SetId(Guid.NewGuid());
        SetCreatedAt(DateTime.UtcNow);
        Activate();
    }

    public void Update(Customer existingCustomer)
    {
        Name = existingCustomer.Name;
        Email = existingCustomer.Email;
        Phone = existingCustomer.Phone;
        Address = existingCustomer.Address;

        if (existingCustomer.IsActive)
        {
            Activate();
        }
        else
        {
            Deactivate();
        }
    }    

    public static Customer Empty()
    {
        return new Customer();
    }
}
