namespace BraveBlazor.Model
{
    /// <summary>
    /// ユーザ定義のシーンアクションを示す属性
    /// （タグで、メソッドにだけ指定できるように制限）
    /// （利用する際には「[SceneAction]」と指定）
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class SceneActionAttribute : Attribute
    {
    }
}
