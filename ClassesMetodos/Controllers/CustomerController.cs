using Microsoft.AspNetCore.Mvc;
using Model;
using Repository;

namespace ClassesMetodos.Controllers
{
    public class CustomerController : Controller
    {
        private CustomerRespository _customerRepository;
        private AddressRepository _addressRepository;

        public CustomerController()
        {
            _customerRepository = new CustomerRespository();
            _addressRepository = new AddressRepository();
        }

        [HttpGet]
        public IActionResult Index()
        {
            var customers = _customerRepository.GetAll();

            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Customer());
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (customer is null)
                return View(customer);

            foreach (var address in customer.Addresses)
            {
                _addressRepository.Create(address);
            }

            _customerRepository.Create(customer);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var customer = _customerRepository.GetById(id);
            if (customer is null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        public IActionResult ConfirmDelete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var customer = _customerRepository.GetById(id);
            if (customer is null)
            {
                return NotFound();
            }

            _customerRepository.Delete(customer);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            if (id <= 0)
                return BadRequest();

            var customer = _customerRepository.GetById(id);
            if (customer is null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        public IActionResult Update(int id, Customer customer)
        {
            if (id <= 0)
                return BadRequest();

            if (customer is null)
                return BadRequest();

            foreach (var address in customer.Addresses)
            {
                _addressRepository.Update(address);
            }

            _customerRepository.Update(customer);

            return RedirectToAction(nameof(Index));
        }
    }
}
