

## 概要
* ABP Framework を試してみる

### 参考
* [Building My Latest Project with ASP.NET, Blazor, and Cursor: A Journey to ABP](https://medium.com/volosoft/building-my-latest-project-with-asp-net-blazor-and-cursor-a-journey-to-abp-67e83a9d0b9a)
  * AI 生成用の Cursor ルールも参考になりそう
## ABP
https://github.com/abpframework/abp

※以下は AI 生成  
![alt text](docs/images/1763955350228.png)

**ABP Framework**（旧称：ASP.NET Boilerplate の後継、現在のバージョンは単に "ABP" と呼ばれます）について、ご要望の観点で調査内容をまとめました。

ABP は、**ASP.NET Core** をベースにした、モダンな Web アプリケーション開発のための完全なインフラストラクチャを提供するオープンソースフレームワークです。

---

### 1. 設計思想 (Design Philosophy)
ABP は「**ベストプラクティスの自動化と強制**」を強く意識して設計されています。開発者がビジネスロジックに集中できるよう、面倒なインフラ周りの決定事項をあらかじめ定義しています。

* **ドメイン駆動設計 (DDD) の徹底:**
    レイヤー構造（ドメイン、アプリケーション、インフラストラクチャ、プレゼンテーション）が明確に分離されており、DDD の実装パターン（Entity, Repository, Domain Service, DTO など）が標準で組み込まれています。
* **モジュラーアーキテクチャ:**
    すべての機能が「モジュール」として設計されています。アプリケーション自体もモジュールであり、他のモジュール（認証、ブログ、決済など）をレゴブロックのように組み合わせてシステムを構築できます。
* **マイクロサービス対応:**
    モノリシックな構成から始めて、必要に応じてマイクロサービスへ移行しやすい設計になっています。分散イベントバスや API ゲートウェイとの連携機能が備わっています。



### 2. どんな機能があるのか
ABP は「フレームワーク」というより「プラットフォーム」に近く、以下の2種類の機能群を提供しています。

#### A. インフラストラクチャ機能 (基盤)
開発者が本来書かなければならない「ボイラープレートコード（決まりきったコード）」を自動化します。
* **自動 API コントローラー:** アプリケーションサービス (C# クラス) を書くだけで、自動的に REST API エンドポイントとして公開されます。
* **動的プロキシ:** フロントエンド (Angular/React/Blazor) から、バックエンドのメソッドを通常の関数呼び出しのように利用できます。
* **マルチテナンシー:** SaaS アプリケーション開発に必須の「テナントデータの分離」が標準装備されています。
* **その他:** 監査ログ (Audit Logging)、例外処理、バリデーション、キャッシュ、バックグラウンドジョブ、Blob ストレージ抽象化など。

#### B. アプリケーションモジュール (完成された機能)
すぐに使える業務機能部品です（npm パッケージや NuGet パッケージのように導入可能）。
* **Identity Management:** ユーザー、ロール、権限管理。
* **Tenant Management:** テナント（顧客企業）の管理。
* **Setting Management:** システム設定の管理 UI とバックエンド。
* **その他 (Commercial版含む):** ファイル管理、チャット、決済連携、監査ログ UI など。

### 3. 導入するメリットは何か
* **開発速度の向上 (DRY原則):**
    CRUD 処理や認証、ログ周りのコードを一から書く必要がないため、ビジネスロジックの実装に直ちに着手できます。
* **コード品質の標準化:**
    チームメンバー全員が ABP の定めるアーキテクチャ（DDD）に従うことになるため、誰が書いても似たような構成になり、保守性が劇的に向上します。
* **SaaS 開発への最適化:**
    マルチテナント機能が最初から組み込まれているため、B2B SaaS を開発する場合、独自にデータ分離ロジックを組む工数を削減できます。
* **強力なコミュニティとドキュメント:**
    ドキュメントが非常に充実しており、活発なコミュニティが存在します。

### 4. ライセンス
ABP Framework のコア部分はオープンソースであり、以下のライセンスが適用されています。

* **LGPL-3.0 (GNU Lesser General Public License v3.0):**
    * 基本的に無料で商用利用が可能です。
    * フレームワーク自体を修正して再配布する場合は、その修正部分のソースコードを公開する必要があります。
    * ただし、**動的リンク（NuGet パッケージとしての利用など）を行い、自社のアプリケーションコードを作成する分には、自社コードを公開する義務はありません。** 多くの企業がこの形で利用しています。

### 5. このフレームワークのマネタイズ (ビジネスモデル)
開発元の **Volosoft** 社は、「オープンコア」モデルを採用しています。コア機能は無料で提供し、より高度な機能やツールを有償で提供することで収益化しています。

* **ABP Commercial (有償版):**
    企業向けの有料サブスクリプションです。
    * **プロモジュール:** ファイル管理、チャット、フォーム作成などの高度なモジュール。
    * **プロテーマ:** Lepton X Theme など、モダンで見栄えの良い UI テーマ。
    * **ABP Suite (GUI ツール):** これが最大の売りです。GUI 上でエンティティ（データ構造）を定義するだけで、DB テーブル、API、フロントエンド画面（Angular/Blazor/MVC）までの **CRUD コードを全自動生成** します。
* **プレミアムサポート:**
    Volosoft のコアチームによる直接サポート。

---

### まとめと評価
C# でエンタープライズ規模のシステムや B2B SaaS を構築する場合、ABP は**「車輪の再発明」を防ぐための最強の選択肢の一つ**です。ただし、DDD や独特の作法（学習コスト）があるため、小規模で単純な Web サイトを作るにはオーバースペックになる可能性があります。

**次のステップとして、私に何をお手伝いさせましょうか？**

* ABP Framework の無料版と商用版（ABP Commercial）のより詳細な機能比較表を作成する。
* 開発環境（Docker や .NET SDK）を前提とした、ABP の「Hello World」プロジェクトの立ち上げ手順を解説する。
* ABP が採用している DDD（ドメイン駆動設計）の基本概念について解説する。

## 詳細

### 環境

.NET 10 の RC 版だと以降でインストールする ABP CLI が正式版を入れろと言って動作しないので正式版を入れる。

```
curl -sSL https://dotnet.microsoft.com/download/dotnet/scripts/v1/dotnet-install.sh | bash -s -- --version 10.0.100
```

```
echo 'export DOTNET_ROOT="$HOME/.dotnet"' >> ~/.bashrc
echo 'export DOTNET_ROOT_X64="$HOME/.dotnet"' >> ~/.bashrc
echo 'export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"' >> ~/.bashrc
source ~/.bashrc
```

```sh
$ dotnet --version
10.0.100
```

### NodeJS のインストール
nodejs が無いとエラーになるのでインストール
```
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/master/install.sh | bash
source ~/.bashrc
nvm --version
nvm install v24
node --version
```

### EF Core ツールのインストール
ABP CLI が使用する。無いと abp new などでエラーになる。

```sh
dotnet tool install --global dotnet-ef
```

### ABP CLI のインストール
https://abp.io/docs/latest/cli
```sh
dotnet tool install -g Volo.Abp.Studio.Cli
```

```sh
$ abp cli version
2.0.1
```

### ソリューション作成

```sh
abp new Example \
    --template app-nolayers \
    --ui-framework blazor-server \
    --database-provider ef \
    --dbms SQLite \
    --output-folder "./Example"
```
※TODO: --template で app を指定 ※app-nolayers はプロジェクトが細かく別れていない

なんか手動でやれと警告が...

> [08:59:02 WRN] Database connection test failed! Check if the connection string is correct, then migrate the database manually.

```sh
# dotnet ef database update --project ./Example/Example
dotnet run --project ./Example/Example --migrate-database
```

dotnet run --project Example --migrate-database

### 実行

```sh
dotnet run --project ./Example/Example
```

https://localhost:44357/

![alt text](docs/images/1763976152973.png)
