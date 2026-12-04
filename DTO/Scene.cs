namespace BraveBlazor.DTO
{
    public class Scene
    {
        public int SceneId { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        public int NextScene { get; set; }
        public Line[] Lines { get; set; }
    }
}
