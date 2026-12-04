namespace BraveBlazor.DTO
{
    public class Line
    {
        public string Person { get; set; }
        public string Message { get; set; }
        public string ActionName { get; set; }
        public Choice[] Choices { get; set; }
        /// <summary>
        /// Null 許容の ? は必須
        /// </summary>
        public int? NextScene { get; set; }
        public string[] RewardItems { get; set; }
        public Branch[] Branches { get; set; }
    }
}
