using Grpc.Core;
using Grpc.Net.Client;
using System.Threading.Channels;

namespace gRPC_Client_Example
{
  internal class Program
  {
    public static async Task Main(string[] args)
    {
      using (var channel = GrpcChannel.ForAddress("http://localhost:5196"))
      {
        //SimpleExampe(channel);
        //await ServerStreamExample(channel);
        await ClientStreamExample(channel);
      }
    }

    private static void SimpleExampe(GrpcChannel channel)
    {
      var client = new Appender.AppenderClient(channel);
      var responseNumber = client.Numbers(new NumbersRequest
      {
        FirstNumber = 10,
        SecondNumber = 20
      });
      var responseString = client.Strings(new StringsRequest
      {
        FirstString = "Hello!!!",
        SecondString = " World",
      });

      Console.WriteLine(responseNumber.Message);
      Console.WriteLine(responseString.Message);
    }

    private async static Task ServerStreamExample(GrpcChannel channel)
    {
      var client = new Messenger.MessengerClient(channel);
      try
      {
        using var serverData = client.ServerStream(new Request());
        await foreach (var response in serverData.ResponseStream.ReadAllAsync())
            Console.WriteLine(response.Content);
      }
      catch (RpcException ex)
      {
        Console.WriteLine($"RPC failed: {ex.Status}");
      }
      Console.WriteLine("Нажать, чтобы продолжить");
      Console.ReadKey();
    }


    private async static Task ClientStreamExample(GrpcChannel channel)
    {
      // данные для отправки
      string[] messages = { "Привет", "Как дела?", "Че молчишь?", "Ты че, спишь?", "Ну пока" };

      // создаем клиент
      var client = new Messenger.MessengerClient(channel);

      var call = client.ClientStream();

      // посылаем каждое сообщение
      foreach (var message in messages)
      {
        await call.RequestStream.WriteAsync(new Request { Message = message });
        await Task.Delay(1000);
      }
      // завершаем отправку сообшений в потоке
      await call.RequestStream.CompleteAsync();
      // получаем ответ сервера
      Response response = await call.ResponseAsync;
      Console.WriteLine($"Ответ сервера: {response.Content}");
    }
  }
}
