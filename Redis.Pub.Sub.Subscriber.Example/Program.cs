using StackExchange.Redis;
#region Redis Pattern-Matching Subscription
//Redis, Pattern-Matching Subscription modeli sayesinde abonelerin belirli kalıplarda(pattern) ya da desenlerde mesajlar almasını sağlayabilmektedir.
//BU abonelerin birden fazla farklı pattern'lora sahip olan kanaldan mesajlar almasını yahut belirli bir kalıba uyan kanalları filtrelemesini mümkün kılar.
//Misal olarak bir abonenin sadece 'stock.*' pattern'ına uygun olan kanallardan mesaj almasını isterseniz; 'stock.apple', 'stock.google' ve 'stock.amazon' gibi kanallardan mesajları alabilir ancak 'news.tech' isimli kanaldan ise doğal olarak mesajları filtrelemiş olursunuz.
//Pattern - Matching Subscription'ı uygulayabilmek için yapmanız gereken sadece aşağıdaki gibi channel adını belirtmektir.

//ConnectionMultiplexer connection = await ConnectionMultiplexer.ConnectAsync("localhost:1453");
//ISubscriber subscriber = connection.GetSubscriber();

//await subscriber.SubscribeAsync("stock.*", (channel, message) =>
//{
//    Console.WriteLine($"Gelen Mesaj : {message}");
//});
//Console.Read();
#endregion
ConnectionMultiplexer connection =await ConnectionMultiplexer.ConnectAsync("localhost:1453");
ISubscriber subscriber=connection.GetSubscriber();

await subscriber.SubscribeAsync("eAkademisyen", (channel, message) =>
{
    Console.WriteLine($"Gelen Mesaj : {message}");
});
Console.Read();