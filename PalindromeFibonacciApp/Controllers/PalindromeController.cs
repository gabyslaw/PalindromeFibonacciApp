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
    public class PalindromeController : Controller
    {
        [HttpGet("/palindrome/{word}")]
        public IActionResult IsPalindrome(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
                return BadRequest("Please provide a valid word.");

            var normalized = word.ToLowerInvariant();
            var reversed = new string(normalized.Reverse().ToArray());
            bool isPalindrome = normalized == reversed;

            return Ok(new { word, isPalindrome });
        }
    }
}