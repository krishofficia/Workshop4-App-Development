using System;

namespace task1
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            // Ternary Operator
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available");

            // Null-Coalescing Assignment Operator (??=)
            username ??= "DefaultUser";
            Console.WriteLine("Updated Username: " + username);
        }
    }
}