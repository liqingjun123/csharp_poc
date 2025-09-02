// See https://aka.ms/new-console-template for more information

Console.WriteLine("Starting examples...");

// Run Redis Example
try
{
    RedisExample.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Redis example failed: {ex.Message}");
}

Console.WriteLine();

// Run Kafka Example
try
{
    KafkaExample.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Kafka example failed: {ex.Message}");
}

Console.WriteLine("Examples finished.");
