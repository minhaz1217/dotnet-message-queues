using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections;
using System.Text;
using System.Threading.Channels;

namespace RabbitMQ.ApiService;

public class RabbitMQService
{
    IChannel channel;
    IConnection conn;
    public static string ExchangeName = "ExchangeName";
    public static string QueueName = "QueueName";

    public RabbitMQService()
    {

    }

    public async Task initChannel()
    {
        channel = await conn.CreateChannelAsync();
    }
    public async Task initConnection()
    {
        try
        {
            ConnectionFactory factory = new ConnectionFactory();
            factory.Uri = new Uri("amqp://guest:guest@localhost:5672/");
            conn = await factory.CreateConnectionAsync();
            channel = await conn.CreateChannelAsync();
        }
        catch (Exception ex)
        {
            throw;
        }

    }



    public async Task declareChannels()
    {
        await channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct);
        await channel.QueueDeclareAsync(QueueName, false, false, false, null);
        await channel.QueueBindAsync(QueueName, ExchangeName, "", null);
    }

    public async Task publishMessage()
    {
        byte[] messageBodyBytes = System.Text.Encoding.UTF8.GetBytes("Hello, world!");
        var props = new BasicProperties();
        await channel.BasicPublishAsync(ExchangeName, "", false, props, messageBodyBytes);
    }

    public async Task consumeMessage()
    {
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (ch, ea) =>
        {
            var body = ea.Body.ToArray();

            var stringBody = Encoding.UTF8.GetString(body);

            await channel.BasicAckAsync(ea.DeliveryTag, false);
        };
        // this consumer tag identifies the subscription
        // when it has to be cancelled
        string consumerTag = await channel.BasicConsumeAsync(QueueName, false, consumer);
    }

    public async Task consumeMessagePullMethod()
    {
        bool autoAck = false;
        BasicGetResult result = await channel.BasicGetAsync(QueueName, autoAck);
        if (result == null)
        {
            // No message available at this time.
        }
        else
        {
            var props = result.BasicProperties;
            ReadOnlyMemory<byte> body = result.Body;
            var stringBody = Encoding.UTF8.GetString(result.Body.ToArray());

            // acknowledge receipt of the message
            await channel.BasicAckAsync(result.DeliveryTag, false);
        }
    }

    public async Task closeConnection()
    {
        await channel.CloseAsync();
        await conn.CloseAsync();
        await channel.DisposeAsync();
        await conn.DisposeAsync();
    }
}
