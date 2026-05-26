using AWSSecretsManagerConsole;
using AWSSecretsManagerConsole.Helpers;
using AWSSecretsManagerConsole.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

Console.WriteLine("Ejemplo secretos AWS");
string miSecret = await HelperSecretManager.GetSecretAsync();
Console.WriteLine(miSecret);
KeysModel keys = JsonConvert.DeserializeObject<KeysModel>(miSecret);
Console.WriteLine($"MySql: {keys.MySql}");
Console.WriteLine($"Bucket: {keys.Bucket}");
Console.WriteLine($"Api: {keys.Api}");
var provider = new ServiceCollection()
    .AddTransient<ClaseTest>()
    .AddSingleton<KeysModel>(x => keys)
    .BuildServiceProvider();
var test = provider.GetService<ClaseTest>();
Console.WriteLine($"Api Key desde ClaseTest: {test.GetApiKey()}");