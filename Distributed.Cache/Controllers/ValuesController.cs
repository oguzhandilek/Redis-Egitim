using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Collections.Generic;
using System.Text;

namespace Distributed.Cache.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ValuesController : ControllerBase
{
    #region Distributed Cache İşlem Sırası
    //	1.	StackExchangeRedis kütüphanesini uygulamaya yükleyiniz.
    //  2.	AddStackExchangeRedisCache servisini uygulamaya ekleyiniz.
    //  3.	IDistributedCache referansını inject ediniz.
    //  4.	SetString metodu ile metinsel, Set metodu ile ise binary olarak verilerinizi redis'e cache'leyebilirsiniz.Aynı şekilde GetString ve Get fonksiyonlarıyla cache'lenmiş verileri elde edebilirsiniz.
    //  5.	Remove fonksiyonu ile cache'lenmiş verileri silebilirsiniz.
    #endregion
    private readonly IDistributedCache _distributedCache;

    public ValuesController(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }
    [HttpGet("setName/{name}&{surname}")]
    public async Task<IActionResult> Set(string name, string surname)
    { 
        await _distributedCache.SetStringAsync("name", name, options: new()
        {
            AbsoluteExpiration = DateTime.Now.AddSeconds(30),
            SlidingExpiration = TimeSpan.FromSeconds(10)
        });
        await _distributedCache.SetAsync("surname", Encoding.UTF8.GetBytes(surname), options: new()
        {
            AbsoluteExpiration = DateTime.Now.AddSeconds(30),
            SlidingExpiration = TimeSpan.FromSeconds(10)
        });
        return Ok(new { name, surname });
    }
    [HttpGet("getName")]
    public async Task<IActionResult> Get()
    {
        var name = await _distributedCache.GetStringAsync("name");
        var surname = Encoding.UTF8.GetString(await _distributedCache.GetAsync("surname"));
        return Ok(new { name, surname });
    }

}
