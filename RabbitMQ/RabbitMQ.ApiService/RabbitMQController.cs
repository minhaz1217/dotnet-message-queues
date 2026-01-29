namespace RabbitMQ.ApiService;

public class RabbitMQController
{
    public static RabbitMQService rabbitMQService = new RabbitMQService();
    public static void initEndPoints(WebApplication app)
    {
        app.MapGet("/initConnection", async () => { await rabbitMQService.initConnection(); });
        app.MapGet("/initChannel", async () => { await rabbitMQService.initChannel(); });
        app.MapGet("/declareChannels", async () =>
        {
            try
            {
                await rabbitMQService.declareChannels();
            }
            catch (Exception)
            {

                throw;
            }
        });
        app.MapGet("/publishMessage", async () =>
        {
            try
            {
                await rabbitMQService.publishMessage();
            }
            catch (Exception)
            {

                throw;
            }
        });
        app.MapGet("/consumeMessage", async () => { try { await rabbitMQService.consumeMessage(); } catch (Exception) { throw; } });
        app.MapGet("/consumeMessagePullMethod", async () => { try { await rabbitMQService.consumeMessagePullMethod(); } catch (Exception) { throw; } });
        app.MapGet("/closeConnection", async () => { try { await rabbitMQService.closeConnection(); } catch (Exception) { throw; } });
    }
}
