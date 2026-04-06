namespace VideoPlayerApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class VideoController : ControllerBase
    {
        private static List<Video> videos = new List<Video>();

        //GET
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(videos);
        }
        //GET by id
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var video = videos.FirstOrDefault(v => v.Id == id);
            if (video == null)
                return NotFound();
            return Ok(video);
        }
        //POST
        [HttpPost]
        public IActionResult Post([FromBody] Video video)
        {
            video.Id = videos.Count + 1;
            video.UploadedAt = DateTime.Now;
            videos.Add(video);

            return Created("", video);
        }
        //PUT
        [HttpPut]
        public IActionResult Put(int id, [FromBody] Video updatedVideo)
        {
            var video = videos.FirstOrDefault(v => v.Id == id);
            if (video == null)
                return NotFound();

            video.Title = updatedVideo.Title;
            video.Description = updatedVideo.Description;
            video.Url = updatedVideo.Url;

            return Ok(video);
        }
        //DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var video = videos.FirstOrDefault(v => v.Id == id);
            if (video == null)
                return NotFound();

            videos.Remove(video);
            return Ok();
        }


    }
}