using Repository.VirtualDatabase;
using Model;
using System;
using System.Collections.Generic;
using System.Text;


namespace Repository.Seeds
{
    public static class ProductSeeds
    {
       public static void Seed()
        {
            if (MyData.Products.Count <1)
            {
                Product p1 = new Product();
                p1.Id = 1;
                p1.Name = "Laptop";
                p1.Price = 999.99;

                Product p2 = new Product();
                p2.Id = 2;
                p2.Name = "Smartphone";
                p2.Price = 499.99;

                MyData.Products.Add(p1);
                MyData.Products.Add(p2);
            }
        }

    }
}
