using AWSSecretsManagerConsole;
using AWSSecretsManagerConsole.Helpers;
using AWSSecretsManagerConsole.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

Console.WriteLine("Ejemplo secretos AWS");
string miSecret = await HelperSecretManager.GetSecretAsync();
Console.WriteLine(miSecret);

KeysModel model = JsonConvert.DeserializeObject<KeysModel>(miSecret);
Console.WriteLine($"MySql: {model.MySql}");
Console.WriteLine($"Bucket: {model.Bucket}");
Console.WriteLine($"Api: {model.Api}");

var provider = new ServiceCollection()
    .AddTransient<ClaseTest>()
    .AddSingleton<KeysModel>(x => model)
    .BuildServiceProvider();

var test = provider.GetService<ClaseTest>();

Console.WriteLine($"Api Key: {test.GetApiKey()}");
Console.WriteLine("Todo correcto!!!");