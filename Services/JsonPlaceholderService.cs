using moviesapi_pj.Models;

namespace moviesapi_pj.Services
{
    public class JsonPlaceholderService
    {
        private readonly HttpClient _httpClient;

        public JsonPlaceholderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new System.Uri("https://jsonplaceholder.typicode.com/posts");
        }
        public async Task<IEnumerable<Post>> GetPostsAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<Post>>("posts");
        }
        public async Task<Post> GetPostByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Post>($"posts/{id}");
        }
        public async Task<Post> CreatePostAsync(Post newPost)
        {
            var response = await _httpClient.PostAsJsonAsync("posts", newPost);
            response.EnsureSuccessStatusCode(); // Throws an exception if the HTTP response status is an error code
            return await response.Content.ReadFromJsonAsync<Post>();
        }
    }
}
