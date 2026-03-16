using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using System.Text;

Console.WriteLine("Hello, World!");


const string connectionString = "GIT_DONT_LET_YOU_PUSH_CSTRING";
const string eventHubName = "telemetry-stream";

await using var producer = new EventHubProducerClient(connectionString, eventHubName);


while (true)
{
    using EventDataBatch batch = await producer.CreateBatchAsync();

    var temperature = Random.Shared.Next(20, 40);

    var message = $"Temperature: {temperature}";

    batch.TryAdd(new EventData(Encoding.UTF8.GetBytes(message)));

    await producer.SendAsync(batch);

    Console.WriteLine($"Sent: {message}");

    await Task.Delay(2000);
}