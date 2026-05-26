using AWSSecretsManagerConsole.Helpers;
using AWSSecretsManagerConsole.Models;
using Newtonsoft.Json;

Console.WriteLine("Ejemplo secretos AWS");
string miSecret = await HelperSecretManager.GetSecretAsync();
Console.WriteLine(miSecret);

KeysModel model = JsonConvert.DeserializeObject<KeysModel>(miSecret);
Console.WriteLine($"MySql: {model.MySql}");
Console.WriteLine($"Bucket: {model.Bucket}");
Console.WriteLine($"Api: {model.Api}");
Console.WriteLine("Todo correcto!!!");