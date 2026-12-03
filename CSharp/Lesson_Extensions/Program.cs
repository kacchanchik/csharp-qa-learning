using System;
using System.Linq;

namespace Lesson_Extensions
{
    public static class QaAssertions
    {
        public static void ShouldBeSuccessStatusCode(this int statusCode)
        {
            if (statusCode >= 200 && statusCode <= 299)
                Console.WriteLine($"[PASS] Status {statusCode} is successful");
            else
                Console.WriteLine($"[FAIL] Expected 2xx, but got {statusCode}");
        }
        public static void ShouldHaveValidEmail(this TestUser user)
        {
            if (!String.IsNullOrWhiteSpace(user.Email) && user.Email.Contains('@'))
                Console.WriteLine($"[PASS] User '{user.Username}' has valid email = {user.Email}");
            else
                Console.WriteLine($"[FAIL] User '{user.Username}' has invalid email!");
        }
    }
    public class TestUser
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
    }
    class Program
    {
        static void Main(string[] args)
        {
            TestUser admin = new TestUser()
            {
                Username = "admin_qa",
                Email = "admin@email.com",
                Role = "Admin"
            };
            TestUser brokenUser = new TestUser()
            {
                Username = "guest_1",
                Email = "invalid-email",
                IsActive = false
            };
            200.ShouldBeSuccessStatusCode();
            404.ShouldBeSuccessStatusCode();
            admin.ShouldHaveValidEmail();
            brokenUser.ShouldHaveValidEmail();
        }
    }
}
