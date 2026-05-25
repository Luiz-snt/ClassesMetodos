using Model;
using Repository.VirtualDatabase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class AddressRepository
    {
        public void Create(Address address)
        {
            address.Id = GetNextId();
            MyData.Addresses.Add(address);
        }

        public void Delete(Address address)
        {
            MyData.Addresses.Remove(address);
        }

        public void Update(Address address)
        {
            var _address = GetById(address.Id);

            _address.Street = address.Street;
            _address.Number = address.Number;
            _address.City = address.City;
            _address.PostalCode = address.PostalCode;
            _address.Country = address.Country;
            _address.FederalState = address.FederalState;
        }

        public Address GetById(int id)
        {
            var address =
                MyData.Addresses
                    .FirstOrDefault(x => x.Id == id);

            if (address is null) return null!;

            return address;
        }

        public List<Address> GetAll()
        {
            return MyData.Addresses;
        }

        private int GetNextId()
        {
            //return MyData.Addresss.Max(x => x.Id);

            int maxId = 1;
            foreach (var address in MyData.Addresses)
            {
                if (address.Id > maxId)
                    maxId = address.Id;
            }
            return maxId;
        }

    }
}
