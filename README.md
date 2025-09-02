# C# Proof of Concept with Kafka and Redis

This project demonstrates a C# application that integrates with Kafka and Redis. It includes examples for producing and consuming messages with Kafka, and interacting with a Redis cache.

## Prerequisites

Before you begin, ensure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later)
- [Docker](https://www.docker.com/products/docker-desktop) and [Docker Compose](https://docs.docker.com/compose/install/)

## Getting Started

Follow these steps to set up and run the application.

### 1. Start Services with Docker

First, start the required services (Kafka, Zookeeper, and Redis) using Docker Compose. Open a terminal in the project's root directory and run:

```bash
docker-compose up -d
```

This command will download the necessary images and start the containers in the background.

### 2. Create Kafka Topic

Next, you need to create a Kafka topic for the demo. Execute the following command to create a topic named `demo_topic`:

```bash
docker-compose exec kafka kafka-topics --create --topic demo_topic --bootstrap-server localhost:9092 --replication-factor 1 --partitions 1
```

### 3. Run the C# Application

Finally, run the C# application. The application will demonstrate the Kafka producer/consumer and the Redis example.

```bash
dotnet run
```

You should see output in your console from the Kafka consumer as messages are produced and consumed, as well as output from the Redis example.

## Project Structure

- `Program.cs`: The main entry point of the application.
- `KafkaExample.cs`: Contains the Kafka producer and consumer logic.
- `RedisExample.cs`: Contains the Redis client logic.
- `docker-compose.yml`: Defines the services for Kafka, Zookeeper, and Redis.
- `csharp_poc.csproj`: The C# project file.