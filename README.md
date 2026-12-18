# 勇者の冒険

## ファイル構成

- Components
    - SceneComponent.actions.cs
    - SceneComponent.razor
- DTO
    - Rootobject.cs
- Model
    - GameState.cs
    - SceneActionAttribute.cs
- wwwroot
    - data
        - scenario.json
    - css
        - style.css

## yml ファイルの設定

```yml
name: Deploy Blazor WASM to GitHub Pages

on:
  push:
    branches: [ "master" ]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v4

    - name: Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: 10.0.x

    - name: Publish
      run: dotnet publish -c Release -o release

    - name: Fix base href
      run: |
        sed -i 's|<base href="/" />|<base href="/BraveBlazorPub/" />|g' release/wwwroot/index.html
        cp release/wwwroot/index.html release/wwwroot/404.html
        touch release/wwwroot/.nojekyll

    - name: Deploy
      uses: peaceiris/actions-gh-pages@v4
      with:
        github_token: ${{ secrets.GITHUB_TOKEN }}
        publish_dir: release/wwwroot
```

## 設定手順


1. `.github/workflows/gh-pages.yml` を設定する
    - 必ずソリューションのルートからの相対パスで指定すること！
    - 1 字たりとても間違えないこと！
    - ただし、 `.yml` ファイル名については任意でよい
2. GitHub リポジトリのタブ `Code` で、ブランチ切り替え用のドロップダウンから [View all branches] を選択する
3. GitHub リポジトリの、`Branches` でボタン [New branch] を押下し、 `gh-pages` ブランチを作成する
4. GitHub リポジトリで `Settings` > `Pages` > `Branch` を `gh-pages` に設定し、ボタン [Save] を押下する
5. GitHub リポジトリで `Settings` > `Actions` > `General` > `Workflow permissions` を `Read and write permissions` に設定する
6. Visual Studio でソリューションをコミットおよびプッシュする


## scenario.json の構造

- _: Rootobject
  - Status: string ("OK" など。デバッグ用 )
  - Scenes: Scene[]
    - SceneId: int ( シーンの ID で**必須** )
    - Title: string
    - Image: string
    - NextScene: int ( Lines が存在しない場合にのみ指定する )
    - Lines: Line[]
      - Person: string ( 発言する人物 )
      - Message: string ( 発言内容、地の文、もしくは選択肢のガイド )
      - ActionName: string ( ユーザ定義アクションを指定する場合にのみ指定する )
      - Choices: Choice[] ( 選択肢が存在する場合にのみ指定する )
        - Answer: string ( 選択肢のテキストで**必須** )
        - NextScene: int ( 選択肢を選んだ場合の次のシーンで**必須** )
      - NextScene: int? ( 次の Line が存在しない場合にのみ指定する )
      - RewardItems: string[]
      - Branches: Branch[] ( 配列の各要素は RequiredItems か Default かのどちらか一方を必ず指定する )
        - RequiredItems : string[]
        - NextScene: int ( 条件を満たす場合の次のシーンで**必須** )
        - Default: bool ( 配列の中の一つの要素は必ずこれを true で指定する )

### WebAPI で JSON データを取得できるサイトの例

- [HeartRails GeoAPI](https://geoapi.heartrails.com/api)
    - 郵便番号から、住所・緯度経度などを取得できる
- [ipapi](https://ipapi.co/)
    - IP アドレスから場所を特定できる
- [ipify](https://www.ipify.org/)
    - クライアントのグローバル IP アドレスを取得できる


### JSON データからオブジェクトの雛形を作成する手順

1. クラスファイルを `Rootobject.cs` などと任意の名前で作成して、クラス宣言は削除し、名前空間内にカーソルを置いておく
2. メニュー [編集] > [形式を選択して貼り付け] > [JSON をクラスとして貼り付ける] を選択
3. 作成されたクラス群をクラスファイルに分割する


## 各クラスの説明

### `GameState` クラス

ユーザ名と所持アイテムを管理するクラス。
DI(Dependency Injection) で一括管理しているが、後の拡張を考えた場合
ユーザ名はページを跨いで管理するためにここで管理して、
アイテムは単独ページ用に別クラスで管理するなどの方がよい。

`+` 付は公開メンバ。

- フィールド
    - `items` : HashSet<string> ( 所持アイテムの集合 )
- プロパティ
    - +`UserName` : string ( ユーザ名 )
- メソッド
    - +`AddItem(string item)` : void ( アイテムを追加する )
    - +`HasAll(IEnumerable<string> requiredItems)` : bool ( すべての必須アイテムを所持しているかどうかを返す )
    - +`Reset()` : void ( アイテムとユーザ名を初期化する )

メソッドは `RemoveItem(string item)` を追加するなどの拡張も考えられる。
このクラスは DI で一括管理するため、 `Program.cs` で下記の設定が必要。

```csharp
builder.Services.AddScoped<Model.GameState>();
```

また利用する側は下記のように inject する。

```csharp
@inject GameState GameState
```


### `SceneActionAttribute : Attribute` クラス

ユーザ定義アクションを指定するための属性クラス。
利用するには、ユーザ定義アクションを実装したメソッドに、この属性を `[SceneAction]` のように付与する。
`Attribute` クラスを継承。
フィールド、プロパティ、メソッドはなし。



### `Home.razor` クラス（コンポーネント）

トップページ。

- フィールド
    - `rootobject`: Rootobject? ( JSON データをオブジェクトしたデータ )
    - `scene`: Scene? ( 現在表示中のシーンオブジェクト )
    - `userName`: string? ( ユーザ名 )
    - `hasStarted`: bool ( ゲーム開始済フラグ )
- プロパティ
    - `HttpClient`: HttpClient （ JSON データを取得するための依存性注入 ）
    - `GameState`: GameState ( ゲーム状態の依存性注入 )
- メソッド
    - `OnInitializedAsync()`: Task ( ComponentBase の(virtualな)メソッドをオーバーライド。非同期で初期化 )
    - `RegisterUserName()`: void ( 開始ボタン押下で呼び出される。ユーザ名を登録し、ゲームを開始する )
    - `OnGoneToNextScene(int? nextScene)`: void ( 子コンポーネントからデータを受け取るためのメソッド )
    - `ResetGame()`: void ( シーン ID が -1 のときに呼び出されて、ゲームをリセットする)


### `SceneComponent.razor` クラス（コンポーネント）

親コンポーネントからシーンを受け取って表示する。

`+` 付は公開メンバ。

- フィールド
    - `title`: string?
    - `image`: string?
    - `lines`: Line[]? (話し手やセリフたち)
    - `currentLineIndex`: int
    - `currentLine`: Line?
    - `currentPerson`: string?
    - `currentMessage`: string?
- プロパティ
    - +`Scene`: Scene (`[Parameter]`)
    - +`OnGoneToNextScene`: EventCallback<int?> (`[Parameter]` 親クラスに次のシーン ID を渡すためのイベントコールバック )
- メソッド
    - `OnParameterSet()`: void (ComponentBase の(virtualな)メソッドをオーバーライド。初期化の代替 )
    - `InitializeParameters()`: void ( コンポーネントとレンダリングとは無関係にフィールドをとにかく初期化 )
    - `ShowLineAsync(int index)`: Task ( 該当のセリフを表示し、報酬アイテムとユーザ定義アクションを処理する )
    - `GoNextAsync(int? nextScene)`: Task ( 次のシーンに遷移するために親コンポーネントに通知する )
    - `CallUserActionAsync(string actionName)`: Task<int> ( ユーザ定義アクションを呼び出す。ユーザ定義アクションは、シーン番号を返すことが可能 )
    - `OnSceneClicked()`: Task ( ラインがない（タイトルだけの）シーンをクリックしたときのイベント処理 )
    - `OnLineClicked()`: Task ( セリフ欄がクリックされたときのイベント処理 )
    - `ResolveBranch(Branch[] branches)`: int? ( 条件に合う分岐を優先し、条件に合う分岐がない場合はデフォルトの分岐を返す。条件分岐は所有アイテムで決定 )
    - `ExpandUserName(string? text)`: string? ( JSON データ中にユーザ名を展開する )

### `SceneComponent.actions.cs` クラス

ユーザ定義メソッドをユーザ自身が定義するための部分クラス。

部分クラス宣言で `partial` 修飾が必須。

```csharp
public partial class SceneComponent
```


## `?` や `!` の使い方

### `条件文 ? 値1 : 値2`

三項演算子（学習済）。

```csharp
int point = 10;
// 8 未満なら A そうでなければ S
string rank = point < 8 ? "A" : "S";
```

これは以下と同じ。

```csharp
int point = 10;
string rank;
if (point < 8) 
{
    rank = "A";
}
else
{
    rank = "S";
}
```


### `変数 ?? 値`

`??` は「 Null 合体演算子」で、左辺が null の場合に右辺を返す。

```csharp
string nullString = null;
string message = nullString ?? "null です";
```

これは以下と同じ意味になる。

```csharp
string nullString = null;
string message;
if (nullString is null)
{
    message = "null です";
}
else
{
    message = nullString;
}
```


### `型名?`

下記で `?` は「 Null 許容値型」を表し `null` を代入できるようになる。


```csharp
int? number = null;
```

文字列型などの後ろにつく `?` は「 Null 許容参照型」で別物。
デフォルトで `null` 代入可なので、無理に付ける必要はない。

```csharp
string? message = null;
```


### `変数?.Mothod()` など

`変数?` は「 Null 条件演算子」で、変数が `null` の場合、後ろのメソッドやプロパティは無視され、そのまま `null` が返される。

```csharp
string nullMessage = null;
// ? がなければ実行時エラー
// alphabets には null が代入される
char[] alphabets = nullMessage?.ToCharArray();
// WriteLine() の引数には null が渡される
// 表示は改行のみ
Console.WriteLine(alphabets?.ToString());
```

これは以下と同じ意味になる。

```csharp
string nullMessage = null;
char[] alphabets;
if (nullMessage is null)
{
    alphabets = null;
    Console.WriteLine(alphabets);
}
else
{
    alphabets = nullMessage.ToCharArray();
    Console.WriteLine(alphabets.ToString());
}
```

ちなみに、下記の場合の出力結果は、

```csharp
string nullMessage = "Hello";
char[] alphabets = nullMessage?.ToCharArray();
Console.WriteLine(alphabets?.ToString());
```

下記のようになる。

```cmd
System.Char[]
```


### `変数!`

`!` は「 Null 免除演算子」を表し、コンパイラの null 解析による警告を抑止する。

```csharp
string hello = "こんにちは！";
// 警告を抑止
string message = hello!;
```

ただし、次のように使用することも可。
null 警告を抑止できる。
無理に使う必要はない。
実行時に普通にエラーが起きる場合があるので注意！

```csharp
string nullMessage = null!;
// 警告を抑止
string message = nullMessage!;
```


### `is null` と `== null`

どちらも `null` かどうかを判定。

否定は下記の通り。

```csharp
Hoge hoge;
Console.WriteLine(hoge != null);
Console.WriteLine(hoge is not null);
```

`==` は実はメソッドとして、独自にオーバーロードできる。
このとき同時に `!=` もオーバーロードが必要。
`==` オーバーロードされた独自仕様とのバッティングを避けるために、
Null 判定には `is null` を使うのがよいとされている。

