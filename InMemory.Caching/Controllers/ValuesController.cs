using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace InMemory.Caching.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValuesController : ControllerBase
{
    #region In-Memory Cache !ş!em Sırası

    // 1.	AddMemoryCache servisini uygulamaya ekleyiniz.
    //2.	IMemoryCache referansını inject ediniz.
    //3.	Set metoduyla veriyi cachelleyebilir, Get metoduyla cache'lenmiş
    //veriyi elde edebilirsiniz.
    //4.	Remove fonksiyonuyla cache'lenmiş veriyi silebilirsiniz.
    //5.	TryGetValue metodu ile kontrollü bir şekilde cache'den veriyi
    //okuyabilirsiniz.
    #endregion

    #region Absolute & Sliding Expiration

    #region Absolute Time Nedir? 
    //Cache'de ki datanın ne kadar tutulacağına dair net ömrünün belirtilmesidir. Belirtilen ömür sona erdiğinde cache direkt olarak temizlenir.
    #endregion

    #region Sliding Time Nedir?
    //Cache'lenmiş datanın memory'de belirtilen süre periyodu zartında tutulmasını belirtir.Belirtilen süre periyodu içerisinde cache'e yapılan erişim neticesinde de datanın ömrü bir o kadar uzatılacaktır. Aksi taktirde belirtilen süre zarfında bir erişim söz konusu olmazsa cache temizlenecektir.
    #endregion

    #endregion

    private readonly IMemoryCache _memoryCache;

    public ValuesController(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    [HttpGet("SetName/{name}")]
    public void SetNameCache(string name)
    {
        _memoryCache.Set("name", name);
    }
    [HttpGet("GetName")]
    public string GetNameCache()
    {
        //Cach'teki verinin boş olması ihtimalini göz önünde bulundurarak hareket etmek gerekir.
        if (!_memoryCache.TryGetValue<string>("name", out string? name))
            return "";
        return name.Substring(0,3);
      
    }

    [HttpGet("setDate")]
    public void SetDate()
    {
        _memoryCache.Set<DateTime>("date", DateTime.Now, options: new()
        {
            AbsoluteExpiration = DateTime.Now.AddSeconds(30),
            SlidingExpiration=TimeSpan.FromSeconds(5)
        });
    }
    [HttpGet("getDate")]
    public DateTime GetDate()
    {
        return _memoryCache.Get<DateTime>("date");
    }
}