using AutoMapper;

using Microsoft.AspNetCore.Mvc;
using StartMyNewApp.Domain.DTOs;
using StartMyNewApp.Domain.Models;
using StartMyNewApp.Domain.Interface;
using System.Threading.Tasks;



namespace StartMyNewApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelArticleController : ControllerBase
    {
        private readonly IGenericRepository<HotelArticle> _hotelArticleRepository;
        private readonly IMapper _mapper;

        public HotelArticleController(IGenericRepository<HotelArticle> hotelArticleRepository, IMapper mapper)
        {
            _hotelArticleRepository = hotelArticleRepository;
            _mapper = mapper;
        }

        // GET: api/HotelArticle
        [HttpGet]
        public async Task<IActionResult> GetHotelArticles()
        {
            var hotelArticles = await _hotelArticleRepository.GetListAsync();
            var hotelArticleDtos = _mapper.Map<IEnumerable<HotelArticleReadDto>>(hotelArticles);
            return Ok(hotelArticleDtos);
        }

        // GET: api/HotelArticle/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHotelArticle(int id)
        {
            var hotelArticle = await _hotelArticleRepository.GetAsync(id);
            if (hotelArticle == null)
                return NotFound();

            var hotelArticleDto = _mapper.Map<HotelArticleReadDto>(hotelArticle);
            return Ok(hotelArticleDto);
        }

        // POST: api/HotelArticle
        [HttpPost]
        public async Task<IActionResult> CreateHotelArticle([FromForm] HotelArticleCreateDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Map DTO to model
            var hotelArticle = _mapper.Map<HotelArticle>(createDto);

            // Handle image uploads
            if (createDto.NewImages.Any())
            {
                hotelArticle.ImagePaths = await SaveImagesAsync(createDto.NewImages);
            }

            var newHotelId = await _hotelArticleRepository.AddAsync(hotelArticle);

            return CreatedAtAction(nameof(GetHotelArticle), new { id = newHotelId }, hotelArticle);
        }

        // PUT: api/HotelArticle/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHotelArticle(int id, [FromForm] HotelArticleUpdateDto updateDto)
        {
            if (!ModelState.IsValid || id != updateDto.HotelID)
                return BadRequest();

            var existingHotelArticle = await _hotelArticleRepository.GetAsync(id);
            if (existingHotelArticle == null)
                return NotFound();

            // Map changes from DTO to existing model
            _mapper.Map(updateDto, existingHotelArticle);

            // Handle image uploads
            if (updateDto.NewImages.Any())
            {
                var newPaths = await SaveImagesAsync(updateDto.NewImages);
                existingHotelArticle.ImagePaths.AddRange(newPaths);
            }

            await _hotelArticleRepository.UpdateAsync(existingHotelArticle);
            return NoContent();
        }

        // DELETE: api/HotelArticle/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotelArticle(int id)
        {
            var hotelArticle = await _hotelArticleRepository.GetAsync(id);
            if (hotelArticle == null)
                return NotFound();

            await _hotelArticleRepository.DeleteAsync(hotelArticle);
            return NoContent();
        }

        // Private helper method for image uploads
        private async Task<List<string>> SaveImagesAsync(IEnumerable<IFormFile> images)
        {
            var imagePaths = new List<string>();
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            foreach (var image in images)
            {
                if (image.Length > 0)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{image.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    imagePaths.Add($"/images/{uniqueFileName}");
                }
            }

            return imagePaths;
        }
    }
}







