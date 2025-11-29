using RabbitMQ.Client;
using System.Text;

//setup connection, port for sender is 5672, protocol + logins
ConnectionFactory factory = new();
factory.Uri = new Uri("amqp://guest:guest@127.0.0.1:5672");
var name = factory.ClientProvidedName = "RabbitMQProducer"; //name of the app

IConnection connection = await factory.CreateConnectionAsync(name, CancellationToken.None);
IChannel channel = await connection.CreateChannelAsync();

string exchangeName = "dotnet-exchange";
string routingKey = "dotnet-routing-key";
string queueName = "dotnet-queue";

await channel.ExchangeDeclareAsync(exchangeName,ExchangeType.Direct);//direct connetction
await channel.QueueDeclareAsync(queueName, false, false, false, null);
await channel.QueueBindAsync(queueName, exchangeName, routingKey, null); //binds queue to exchange

//create message
// string to bytes with encoding utf8
byte[] body = Encoding.UTF8.GetBytes("Hello World----!");
//send message
await channel.BasicPublishAsync(exchangeName, routingKey,false, body);

//close
await channel.CloseAsync();
await connection.CloseAsync();