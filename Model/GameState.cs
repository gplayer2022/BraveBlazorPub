namespace BraveBlazor.Model
{
    public class GameState
    {
        /// <summary>
        /// 入手済アイテムたち
        /// </summary>
        private HashSet<string> items = new HashSet<string>();
        /// <summary>
        /// ユーザ名
        /// </summary>
        internal string UserName
        {
            get; set;
        } = string.Empty;

        /// <summary>
        /// アイテムを追加する
        /// </summary>
        /// <param name="item">アイテム</param>
        internal void AddItem(string item)
        {
            this.items.Add(item);
        }

        /// <summary>
        /// 指定した全ての必須アイテムを所有済かどうか
        /// </summary>
        /// <param name="requiredItems">必須アイテム</param>
        /// <returns>必須アイテムが所有済かどうか</returns>
        internal bool HasAll(IEnumerable<string> requiredItems)
        {
            return requiredItems.All(requiredItem => this.items.Contains(requiredItem));
        }

        /// <summary>
        /// アイテムとユーザ名を初期化する
        /// </summary>
        internal void Reset()
        {
            this.items.Clear();
            this.UserName = string.Empty;
        }
    }
}
