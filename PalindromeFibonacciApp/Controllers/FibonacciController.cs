using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace PalindromeFibonacciApp.Controllers
{
    [Route("[controller]")]
    public class FibonacciController : Controller
    {
        [HttpGet("/fibonacci/{n:int}")]
        public IActionResult GetFibonacci(int n)
        {
            if (n <= 0) return BadRequest("n must be greater than 0");

            var result = new List<int> { 0, 1 };
            for (int i = 2; i < n; i++)
                result.Add(result[i - 1] + result[i - 2]);

            return Ok(result.Take(n));
        }
    }
}