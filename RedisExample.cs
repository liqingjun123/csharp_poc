using System;
using StackExchange.Redis;

public class RedisExample
{
    private const string RedisConnectionString = "localhost";
    private static ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(RedisConnectionString);

    public static void Run()
    {
        Console.WriteLine("Running Redis Example...");
        IDatabase db = redis.GetDatabase();

        // Set a value
        string key = "mykey";
        string value = "Hello from Redis!";
        db.StringSet(key, value);
        Console.WriteLine($"Set '{key}' to '{value}'");

        // Get a value
        string retrievedValue = db.StringGet(key);
        Console.WriteLine($"Retrieved '{key}': '{retrievedValue}'");

        // Clean up
        db.KeyDelete(key);
        Console.WriteLine($"Deleted key '{key}'");
    }
}