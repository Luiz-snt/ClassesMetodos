using Model;
using Repository.VirtualDatabase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Seeds
{
    public static class CustomerSeeds
    {
        public static void Seed()
        {
            if (MyData.Customers.Count < 1)
            {
                Customer c1 = new Customer();
                c1.Id = 1;
                c1.FirstName = "Jão";
                c1.LastName = "Oliveira";
                c1.Email = "jao.oliveira@bol.com.br";
                c1.Phone = "1234567890";

                Address c1Address = new Address();
                c1Address.Id = 1;
                c1Address.FederalState = "SC";
                c1Address.Street = "Rua dos Cachorros";
                c1Address.Number = "24";
                c1Address.Country = "Hu3zil";
                c1Address.City = "Videira";
                c1Address.PostalCode = "89560-000";
                c1Address.AddressType = AddressType.Residential;

                c1.Addresses.Add(c1Address);

                MyData.Customers.Add(c1);

            }
        }
    }
}
