# 作業七：3D 金幣收集遊戲－Coin Rush

## 1. GitHub 專案連結

https://github.com/YICHING13/1151VR-HW7-414262363-wyc

## 2. YouTube 連結

https://youtu.be/IZSfe4mT_gE

## 3. 製作流程

### （1）場景建立
- 建立 Unity 3D 專案。
- 使用 Plane 建立遊戲地板。
- 調整 Main Camera、Directional Light 及場景背景顏色。

### （2）角色建立與控制
- 匯入 FBX 機器人模型，作為玩家角色。
- 撰寫 PlayerController.cs，使用新版 Input System 控制角色左右移動。
- 使用 Mathf.Clamp 限制角色移動範圍。
- 設定 Rigidbody、Capsule Collider 及 Player Tag。

### （3）掉落物件設計
- 使用 Cylinder 建立金幣、銀幣及銅幣模型。
- 建立不同顏色的 Material，區分三種錢幣。
- 設定金幣為 1000 元、銀幣為 100 元、銅幣為 10 元。
- 加入 Box Collider 並啟用 Is Trigger。

### （4）錢幣掉落與碰撞
- 撰寫 Coin.cs，控制錢幣向下掉落及旋轉。
- 使用 OnTriggerEnter 偵測玩家是否接住錢幣。
- 接取成功時通知 Director 更新金額，並銷毀錢幣。
- 未被接住的錢幣掉出指定範圍後，使用 Destroy 自動銷毀。

### （5）Prefab 與 Factory 生成器
- 將金幣、銀幣及銅幣製作成 Prefab。
- 撰寫 Factory.cs，使用 Instantiate 隨機生成錢幣。
- 使用 Random.Range 設定隨機生成位置、時間間隔及掉落速度。
- 設定三種錢幣的生成機率。
- 透過 Inspector 調整 Interval、Speed 及生成機率。

### （6）UI 介面設計
- 建立 Canvas，使用 TextMeshPro 製作 UI。
- Money 顯示玩家目前累計金額。
- Timer 顯示遊戲剩餘時間。
- 建立 Game Over 結算畫面。

### （7）遊戲管理
- 撰寫 Director.cs，負責管理遊戲狀態。
- 接收錢幣接取事件並更新金額。
- 設定 60 秒倒數計時。
- 時間結束後停止角色移動及錢幣生成，清除剩餘錢幣。
- 顯示 Game Over 及最終累計金額。

### （8）場景美化
- 調整背景與地板材質。
- 使用金屬質感材質呈現不同種類的錢幣。
- 使用機器人模型取代原本的膠囊角色。
- 調整角色碰撞範圍，使其符合模型外觀。

## 4. 遊戲操作方式

| 按鍵 | 功能 |
| --- | --- |
| A / 左方向鍵 | 角色向左移動 |
| D / 右方向鍵 | 角色向右移動 |

玩家須在 60 秒內控制角色接住從上方隨機掉落的錢幣，
取得盡可能高的金額。遊戲時間結束後，
系統會停止遊戲並顯示最終金額。
