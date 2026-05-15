using StackExchange.Redis;
using System.Reflection.PortableExecutable;
#region edis API ile Pub/Sub İşlemleri
//.NET Core'da Redis API üzerinden pub/sub işlemini gerçekleştirebilmek için StackExchcangeRedis kütüphanesini uygulamanıza yükleyiniz.
//Ardından ConnectionMultiplexer sınıfı üzerinden Redis Sunucusuna bir bağlantı oluşturunuz.
//ConnectionMultiplexer redis=await ConnectionMultiplexer.ConnectAsync("localhost:1453");
//Devamında ise ISubscriber sınıfı üzerinden Redis Sunucusuna abone olunuz.
//ISubscriber subscriber=redis.GetSubscriber();
//Bu aşamadan sonra davranışlarınız publisher ve subscriber/consumer olarak ikiye ayrılacaktır.
//Publish metodunu çağırarak istedğiniz kanala istediğiniz mesajı gönderebilirsiniz.
//await subscriber.PublishAsync("channel1","Hello World");
//Abone olmak istediğiniz kanala Subscribe metodunu çağırarak abone olabilirsiniz.
//await subscriber.SubscribeAsync("channel1", (channel, message) =>
//{
//    Console.WriteLine($"Channel: {channel}, Message: {message}");
//});
#endregion

ConnectionMultiplexer connection = await ConnectionMultiplexer.ConnectAsync("localhost:1453");
ISubscriber subscriber=connection.GetSubscriber();
while (true)
{
    Console.Write("Mesaj : ");
    string? message=Console.ReadLine();
    await subscriber.PublishAsync("eAkademisyen", message);
}