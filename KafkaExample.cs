using System;
using System.Threading;
using Confluent.Kafka;

public class KafkaExample
{
    private const string KafkaBootstrapServers = "localhost:9092";
    private const string Topic = "my-topic";

    public static void Run()
    {
        Console.WriteLine("Running Kafka Example...");

        // Produce a message
        Produce(Topic, "test-user", "Hello from Kafka!");

        // Consume messages
        Consume(Topic);
    }

    private static void Produce(string topic, string key, string value)
    {
        var config = new ProducerConfig { BootstrapServers = KafkaBootstrapServers };

        using (var producer = new ProducerBuilder<string, string>(config).Build())
        {
            try
            {
                var deliveryResult = producer.ProduceAsync(topic, new Message<string, string> { Key = key, Value = value }).Result;
                Console.WriteLine($"Delivered '{deliveryResult.Value}' to '{deliveryResult.TopicPartitionOffset}'");
            }
            catch (ProduceException<string, string> e)
            {
                Console.WriteLine($"Delivery failed: {e.Error.Reason}");
            }
        }
    }

    private static void Consume(string topic)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = KafkaBootstrapServers,
            GroupId = "my-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using (var consumer = new ConsumerBuilder<Ignore, string>(config).Build())
        {
            consumer.Subscribe(topic);
            Console.WriteLine($"Subscribed to topic '{topic}'");

            try
            {
                var consumeResult = consumer.Consume(TimeSpan.FromSeconds(10)); // Consume for 10 seconds
                if (consumeResult != null)
                {
                    Console.WriteLine($"Consumed message '{consumeResult.Message.Value}' at: '{consumeResult.TopicPartitionOffset}'.");
                }
                else
                {
                    Console.WriteLine("No new messages in the topic.");
                }
            }
            catch (ConsumeException e)
            {
                Console.WriteLine($"Error occurred: {e.Error.Reason}");
            }
            finally
            {
                consumer.Close();
            }
        }
    }
}