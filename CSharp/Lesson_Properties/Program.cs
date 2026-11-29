using System;

namespace Lesson_Properties
{
	public class ApiRequest
	{
		public ApiRequest(string endpoint, int timeoutSeconds)
		{
			Endpoint = endpoint;
			TimeoutSeconds = timeoutSeconds;
		}
		public ApiRequest(string endpoint) : this(endpoint, 30) { }
        public ApiRequest() : this("/api/health", 30) { }
        private string _endpoint = "/api/health";
        public string Endpoint
		{
			get { return _endpoint; }
			set
			{
				if (string.IsNullOrWhiteSpace(value))
					Console.WriteLine("Error: Endpoint cannot be empty");
				else
					_endpoint = value;
			}
		}
		public int TimeoutSeconds { get; set; }
		private int _attemptCount = 0;
		public int AttemptCount
		{
			get { return _attemptCount; }
			private set { _attemptCount = value; }
		}
		public bool IsLongTimeout { get { return TimeoutSeconds > 10; } }
		public void Send()
		{
			AttemptCount++;
			Console.WriteLine($"Sending to {Endpoint} | Timeout: {TimeoutSeconds}s (Long: {IsLongTimeout}) | Attempt: {AttemptCount}");
		}
	}
	class Program
	{
		static void Main(string[] args)
		{
			ApiRequest req1 = new ApiRequest();
			ApiRequest req2 = new ApiRequest("/api/users");
			ApiRequest req3 = new ApiRequest(" ", 60);
            req1.Send();
            req2.Send();
            req3.Send();
        }
	}
}
