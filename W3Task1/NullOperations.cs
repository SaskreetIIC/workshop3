using System;

namespace W3Tasks
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            
            string? username = null;

          
            string ternaryResult = (username == null) ? "Username is not available" : username;
            Console.WriteLine("Ternary check result: " + ternaryResult);

          
            string nullCoalescingResult = username ?? "Username is not available";
            Console.WriteLine("Null-coalescing check result: " + nullCoalescingResult);

          
            username ??= "DefaultUser";
            Console.WriteLine("After Null-Coalescing Assignment: " + username);
        }
    }
}
