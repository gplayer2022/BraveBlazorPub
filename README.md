# 勇者の冒険

yml ファイルの設定。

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
2. GitHub リポジトリで `Settings` > `Code` でブランチ切り替え用のドロップダウンから [View all branches] を選択する
3. GitHub リポジトリの、`Branches` でボタン [New branch] をクリックし、 `gh-pages` ブランチを作成する
4. GitHub リポジトリで `Settings` > `Pages` > `Branch` を `gh-pages` に設定する
5. GitHub リポジトリで `Settings` > `Actions` > `General` > `Workflow permissions` を `Read and write permissions` に設定する
6. Visual Studio でソリューションをコミットおよびプッシュする

