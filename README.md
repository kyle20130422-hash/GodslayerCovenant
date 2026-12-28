# 弒神契約 | Godslayer Covenant

> 一款以第三人稱近戰戰鬥、探索、強敵戰與世界勢力衝突為核心的大型黑暗奇幻動作 RPG。

## 專案目前基準

- **引擎目標：** Unreal Engine 5.7.4（使用者指定；未授權升級版本）
- **主要語言：** C++
- **Blueprint：** 用於關卡配置、資料資產、動畫藍圖與設計師可調整內容；核心可重用邏輯優先放在 C++
- **正式版本來源：** 本 GitHub 儲存庫
- **大型二進位資產：** Git LFS
- **合作方式：** ChatGPT 主責設計、程式與 GitHub 整合；Cursor 輔助本機檢視與小型操作；Codex 僅處理高價值的本機跨檔修改、編譯和疑難排錯；使用者負責素材尋找與實際遊玩回報。

## 重要文件（先讀）

1. [AGENTS.md](AGENTS.md) — 所有 AI／開發者都必須遵守的專案協作規則
2. [目前專案狀態](Documentation/Project/PROJECT_STATUS.md)
3. [主線故事與舊稿界線](Documentation/Story/MAIN_STORY_DRAFT.md)
4. [已確認世界觀與種族政治](Documentation/World/SPECIES_AND_POLITICS.md)
5. [武器稀有度規則](Documentation/Systems/WEAPON_RARITY.md)
6. [AI 分工與額度節省](Documentation/Development/AI_WORKFLOW.md)
7. [素材需求與交付規格](Documentation/Development/ASSET_PIPELINE.md)
8. [開發路線圖](Documentation/Roadmap.md)
9. [舊企劃封存](Documentation/Archive/LEGACY_NOTES.md)

## 專案狀態

目前先完成設計基線、協作規則、版本管理與素材規範。**目前尚未把任何 Unreal C++ 功能宣稱為可編譯或已在 Editor 驗證。** 接下來才會建立 UE 5.7.4 專案骨架與可玩的垂直切片。

## 版本與設計紀律

- 使用者明確確認的內容標記為 **CONFIRMED**。
- 舊企劃但尚未重新確認的內容標記為 **LEGACY / UNCONFIRMED**。
- 助手提出但未獲採納的點子標記為 **PROPOSAL**。
- 尚缺決策標記為 **OPEN**。
- 未經使用者明確同意，不得把 LEGACY 或 PROPOSAL 寫成正式設定。
- 不要為了增加 ZIP／GitHub 容量而灌入無用檔案；檔案量應反映真實遊戲內容。
- 不要直接覆蓋或刪除使用者的素材；新增與替換都要保留可追溯版本。

## 建議本機目錄

將整個儲存庫 clone 到一般開發資料夾，例如 `D:\\UnrealProjects\\GodslayerCovenant`。不要解壓到 Unreal Engine 安裝目錄。
