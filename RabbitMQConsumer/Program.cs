using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

//setup connection, port for sender is 5672, protocol + logins
ConnectionFactory factory = new();
factory.Uri = new Uri("amqp://guest:guest@127.0.0.1:5672");
var name = factory.ClientProvidedName = "RabbitMQConsumer"; //name of the app

IConnection connection = await factory.CreateConnectionAsync(name, CancellationToken.None);
IChannel channel = await connection.CreateChannelAsync();

string exchangeName = "dotnet-exchange";
string routingKey = "dotnet-routing-key";
string queueName = "dotnet-queue";

await channel.ExchangeDeclareAsync(exchangeName,ExchangeType.Direct);//direct connetction
await channel.QueueDeclareAsync(queueName, false, false, false, null);
await channel.QueueBindAsync(queueName, exchangeName, routingKey, null); //binds queue to exchange

//additiaonal setup (dont care about size, 1 message at a time, only for this instance)
await channel.BasicQosAsync(0, 1, false);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, args) =>
{
    // await Task.Delay(TimeSpan.FromSeconds(5)).WaitAsync(CancellationToken.None);//simulate processing (could be async)
    var body = args.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"Received message: {message}");
    await channel.BasicAckAsync(args.DeliveryTag, false);//send confirmation
};

string consumerTag = await channel.BasicConsumeAsync(queueName, false, consumer); //consumes messages
Console.ReadLine();//stops cli run

await channel.BasicCancelAsync(consumerTag);
await channel.CloseAsync();
await connection.CloseAsync();