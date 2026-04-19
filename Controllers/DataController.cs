using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MockApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private const string DataFilePath = "data.json";

        [HttpPost]
        public async Task<IActionResult> SaveData([FromBody] JsonElement data)
        {
            var jsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(DataFilePath, jsonString);
            return Ok(new { message = "Data saved successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            if (!System.IO.File.Exists(DataFilePath))
            {
                return NotFound(new { message = "No data found" });
            }

            var jsonString = await System.IO.File.ReadAllTextAsync(DataFilePath);
            var data = JsonSerializer.Deserialize<JsonElement>(jsonString);
            return Ok(data);
        }
    }
}
