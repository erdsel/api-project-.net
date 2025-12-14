using Microsoft.AspNetCore.Mvc;
using MyApiNight.WebUI.Dtos;
using Newtonsoft.Json; // JsonConvert için gerekli (Paket yüklü değilse yükle: Newtonsoft.Json)

using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace MyApiNight.WebUI.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // Dependency Injection ile fabrika (Factory) çağırılıyor
        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }


        public async Task<IActionResult> CategoryList()
        {
            // 1. İstemci Oluştur: Bir tane sanal tarayıcı (Client) yaratıyoruz.
            var client = _httpClientFactory.CreateClient();

            // 2. İstek At: API'ye "Bana kategorileri getir" diyoruz.
            // await: Cevap gelene kadar burada bekle, sistemi kilitleme.
            var responseMessage = await client.GetAsync("https://localhost:7137/api/Category");

            // 3. Kontrol Et: Cevap 200 OK (Başarılı) mi?
            if (responseMessage.IsSuccessStatusCode)
            {
                // 4. Veriyi Oku: Gelen cevabı String (JSON formatında yazı) olarak oku.
                var jsonData = await responseMessage.Content.ReadAsStringAsync();

                // 5. Dönüştür (Deserialize): Gelen o karmaşık yazıyı (JSON), 
                // bizim C# anlayacağımız 'List<Category>' nesnesine çevir.
                // JSON -> C# Object işlemine "Deserialize" denir.
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);

                // 6. View'a Gönder: Veriyi HTML sayfasına taşı.
                return View(values);
            }

            // Başarısız olursa boş sayfa dön.
            return View();
        }
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCategoryDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var responseMessage = client.PostAsync("https://localhost:7137/api/Category", stringContent);
            if (responseMessage.Result.IsSuccessStatusCode)
            {
                return Task.FromResult<IActionResult>(RedirectToAction("CategoryList"));
            }
            return Task.FromResult<IActionResult>(View());
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7137/api/Category?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CategoryList");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7137/api/Category/GetCategory?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateCategoryDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateCategoryDto);
            StringContent stringContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7137/api/Category", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CategoryList");
            }
            return View();
        }
    }
    
}