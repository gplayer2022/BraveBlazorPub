using BraveBlazor.Model;

namespace BraveBlazor.Components
{
    public partial class SceneComponent
    {
        [SceneAction]
        private int? DoTest()
        {
            if (this.GameState.UserName == "Excalibur")
            {
                //this.currentMessage = "エクスカリバーゲット！";
                this.GameState.AddItem("Excalibur");
                Console.WriteLine(this.currentMessage);
            }
            else if (this.GameState.UserName == "GoodEnd")
            {
                this.currentMessage = "グッドエンドへ飛ぶユーザ";
                Console.WriteLine(this.currentMessage);
                return 315;
            }
            return null;
        }
    }
}
