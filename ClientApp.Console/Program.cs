using Grpc.Net.Client;
using ProdutoService.Grpc;

const string ServerAddress = "https://localhost:7236";

using var channel = GrpcChannel.ForAddress(ServerAddress);

var client = new Greeter.GreeterClient(channel);

Console.WriteLine("Cliente gRPC pronto. Fazendo a chamada ao servidor...");

var request = new HelloRequest
{
    Name = "Meu Cliente Console"
};

var response = await client.SayHelloAsync(request);

Console.WriteLine($"\n--- Resposta do Servidor ---");
Console.WriteLine($"Mensagem Recebida: {response.Message}");
Console.WriteLine("----------------------------\n");

Console.ReadKey();