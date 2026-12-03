using System;

namespace Lesson_Static
{
    public static class TestDataHelper
    {
        private static readonly Random rand = new Random();
        public static string GenerateTestEmail(string prefix) { return prefix + "_" + rand.Next(100, 999) + "@email.com"; }
    }
    public class TestRunner
    {
        public static string BaseUrl { get; set; }
        public static int TotalExecutedTests { get; private set; }
        public string TestName { get; }
        static TestRunner() 
        { 
            BaseUrl = "https://staging.example.com";
            Console.WriteLine("[System] Test environment initialized");
        }
        public TestRunner(string testName) { TestName = testName; }
        public void Run()
        {
            TotalExecutedTests++;
            Console.WriteLine($"Running '{TestName}' on {BaseUrl} | Total run: {TotalExecutedTests}");
        }
        public static void PrintSummary() { Console.WriteLine($"=== Run finished. Total tests executed: {TotalExecutedTests} ==="); }
    }
    class Program
    {
        static void Main(string[] args)
        {
            //new TestDataHelper();
            Console.WriteLine(TestDataHelper.GenerateTestEmail("email"));
            TestRunner test1 = new TestRunner("LoginTest");
            TestRunner test2 = new TestRunner("CheckoutTest");
            test1.Run();
            TestRunner.BaseUrl = "https://prod.example.com";
            test2.Run();
            TestRunner.PrintSummary();
        }
    }
}
