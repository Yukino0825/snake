# snake｜貪吃蛇

這是一款以 Unity 製作的 2D 貪吃蛇遊戲。用鍵盤控制蛇吃蘋果，每吃到一顆就增加一節蛇身和 1 分。蛇越長，就越需要留意牆壁和自己的蛇身。

## 核心功能

- **開始畫面與配樂**：點擊「開始遊戲」收起選單並開始播放循環背景音樂。
- **連續移動**：蛇沿目前方向前進，按 `W`、`A`、`S`、`D` 可轉向，操作時會阻擋直接反向。
- **食物與計分**：吃到蘋果後，蛇身增長、畫面上的分數加 1，蘋果會在指定區域內隨機移動到新位置。
- **碰撞重置**：撞到牆壁或蛇身時，蛇回到場地中央，分數歸零，背景音樂重新播放。按下任一移動鍵即可再開始。

## 開發環境

| 項目 | 版本或用途 |
| --- | --- |
| Unity Editor | **Unity 6.3（`6000.3.25f1`）**，建議使用與專案相同的版本 |
| C# | 處理蛇的移動、食物、分數與音訊 |
| Universal Render Pipeline | URP `17.3.0`，使用 2D Renderer |
| Unity 2D Physics | 透過 `Collider2D` 與觸發事件判定食物及障礙物碰撞 |
| 鍵盤輸入 | 移動使用 `UnityEngine.Input.GetKeyDown`；專案亦啟用 Input System `1.20.0` |
| Unity UI 與 TextMesh Pro | 製作開始按鈕、遊戲標題與分數顯示 |

## 安裝與執行

1. 使用 Unity Hub 安裝 **`6000.3.25f1`**。
2. 執行 `git clone https://github.com/Yukino0825/snake.git`，或在 GitHub 透過 **Code → Download ZIP** 下載並解壓縮。
3. 在 Unity Hub 選擇「從磁碟新增專案」，選取包含 `Assets/`、`Packages/` 和 `ProjectSettings/` 的資料夾。
4. 等待 Unity 匯入資產並解析套件後，從 Project 視窗開啟 [`Assets/Scenes/GAME.unity`](Assets/Scenes/GAME.unity)。
5. 按下 Unity 工具列的 **Play**，在 Game 視窗點擊「開始遊戲」，再按任一移動鍵。

## 遊戲操作

| 操作 | 功能 |
| --- | --- |
| 滑鼠點擊「開始遊戲」 | 關閉開始選單並播放音樂 |
| `W` | 向上 |
| `A` | 向左 |
| `S` | 向下 |
| `D` | 向右 |

蛇在開局或碰撞重置後會停在中央，等玩家輸入方向。

## 專案結構

```text
snake/
├── Assets/
│   ├── Audio/           # 背景音樂
│   ├── New Folder/      # UI、Canvas、Audio 與 EventSystem 預製物件
│   ├── Scenes/          # GAME 主場景與 test 測試場景
│   ├── Scripts/         # Snake、Food、GameUI、GameAudio 與 Test
│   ├── Settings/        # URP 2D、輸入設定、場景範本與 Windows 建置設定
│   ├── Sprite/          # 蛇頭、蛇身、蘋果圖像與蛇身預製物件
│   └── TextMesh Pro/    # 文字渲染資源
├── Packages/            # 套件清單與鎖定檔
└── ProjectSettings/     # Unity 版本記錄、建置場景與專案設定
```

## 遊戲素材

以下圖像取自主場景使用的專案素材。

| 蛇頭 | 蛇身 | 蘋果 |
| :---: | :---: | :---: |
| <img src="Assets/Sprite/%E8%9B%87%E9%A0%AD.png" width="64" alt="蛇頭"> | <img src="Assets/Sprite/%E8%9B%87.png" width="64" alt="蛇身"> | <img src="Assets/Sprite/apple.png" width="64" alt="蘋果"> |

## 素材來源

- 背景音樂〈Happy Bee〉由 Kevin MacLeod 創作，採 CC BY 4.0 授權。[曲目來源](https://www.incompetech.com/music/royalty-free/index.html?isrc=USUAN1300014) · [授權條款](https://creativecommons.org/licenses/by/4.0/)
