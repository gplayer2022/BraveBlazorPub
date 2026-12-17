namespace BraveBlazor.Model
{
    /// <summary>
    /// ユーザ名と所持アイテムを管理するクラス
    /// 学習用に一括管理しているが、
    /// ユーザ名はページを跨いで管理するためにここで管理して、
    /// アイテムは単独ページ用に別クラスで管理するなどが考えられる
    /// </summary>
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
        //internal bool HasAll(IEnumerable<string> requiredItems)
        internal bool HasAll(string[] requiredItems)
        {
            bool hasAll = true;
            foreach (string requiredItem in requiredItems)
            {
                bool hasItem = false;
                foreach (string item in this.items)
                {
                    if (item == requiredItem)
                    {
                        hasItem = true;
                        break;
                    }
                }
                if (!hasItem)
                {
                    hasAll = false;
                    break;
                }
            }
            return hasAll;
            //return requiredItems.All(requiredItem => this.items.Contains(requiredItem));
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
