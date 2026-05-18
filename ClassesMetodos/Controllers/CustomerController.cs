using Microsoft.AspNetCore.Mvc;
using Model;
using Repository;

namespace ClassesMetodos.Controllers
{
    public class CustomerController : Controller
    {
        private CustomerRespository _customerRepository;

        public CustomerController()
        {
            _customerRepository = new CustomerRespository();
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

            _customerRepository.Create(customer);

            return RedirectToAction(nameof(Index));
        }
    }
}
