using System;
using System.ComponentModel.Design;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        using (var client = new HttpClient())
        {
            // 1. open() - Abrir uma solicitação HTTP personalizada
            var request = new HttpRequestMessage(HttpMethod.Get, "https://jsonplaceholder.typicode.com/todos/");

            // 4. setRequestHeader() - Definir o valor de um cabeçalho de solicitação HTTP personalizado
            request.Headers.Add("User-Agent", "MyCustomApp/1.0");

            // 2. send() - Enviar a solicitação HTTP para o servidor
            var cancellationTokenSource = new CancellationTokenSource();
            try
            {
                var response = await client.SendAsync(request, cancellationTokenSource.Token);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Resposta da solicitação:");
                    Console.WriteLine(content);
                }
                else
                {
                    Console.WriteLine($"Erro na solicitação: {response.StatusCode}");
                }
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Solicitação cancelada.");
            }
        }
    }
}