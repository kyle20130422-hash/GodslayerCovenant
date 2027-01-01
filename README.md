# 弒神契約 | Godslayer Covenant

> 一款以第三人稱近戰戰鬥、探索、強敵戰與世界勢力衝突為核心的大型黑暗奇幻動作 RPG。

## 專案目前基準

- **引擎目標：** Unreal Engine 5.7.4（使用者指定；未授權升級）
- **主要語言：** C++
- **Blueprint：** 用於關卡配置、資料資產、動畫藍圖與設計師可調整內容；核心可重用邏輯優先放在 C++
- **正式版本來源：** 本 GitHub 儲存庫
- **大型二進位資產：** Git LFS
- **合作方式：** ChatGPT 主責設計、程式與 GitHub 整合；Cursor 輔助本機檢視與小型操作；Codex 僅處理高價值的本機跨檔修改、編譯和疑難排錯；使用者負責素材尋找與實際遊玩回報。

## 重要文件（先讀）

1. [AGENTS.md](AGENTS.md) — 所有 AI／開發者都必須遵守的專案協作規則
2. [Cursor 規則](.cursor/rules/godslayer-project.mdc)
3. [目前專案狀態](Documentation/Project/PROJECT_STATUS.md)
4. [UE 5.7.4 本機設定](Documentation/Development/UE57_SETUP.md)
5. [主線故事與舊稿界線](Documentation/Story/MAIN_STORY_DRAFT.md)
6. [已確認世界觀與種族政治](Documentation/World/SPECIES_AND_POLITICS.md)
7. [武器稀有度規則](Documentation/Systems/WEAPON_RARITY.md)
8. [AI 分工與額度節省](Documentation/Development/AI_WORKFLOW.md)
9. [素材需求與交付規格](Documentation/Development/ASSET_PIPELINE.md)
10. [資產包清單](Documentation/Assets/ASSET_PACK_MANIFEST.md)
11. [開發路線圖](Documentation/Roadmap.md)
12. [舊企劃封存](Documentation/Archive/LEGACY_NOTES.md)
13. [每週任務總表](Documentation/Development/Weekly/AGENT_PROGRESS.md)
14. [本週任務 Cycle 01](Documentation/Development/Weekly/CYCLE-01_2027-01-01_to_01-07.md)
15. [Cursor 本週任務](Documentation/Development/Weekly/CURSOR_REPORT_TEMPLATE.md)
16. [Codex 本週任務](Documentation/Development/Weekly/CODEX_REPORT_TEMPLATE.md)

## Unreal 專案骨架

目前已提交：
- `GodslayerCovenant.uproject`
- Game / Editor Target
- C++ Runtime Module
- 基本 Config
- Enhanced Input 外掛啟用設定

**尚未經 Unreal Engine 5.7.4／UnrealBuildTool 實際編譯。** 第一個本機驗證步驟請看 [LOCAL_SETUP.md](Documentation/Development/LOCAL_SETUP.md)。

## 專案狀態與設計紀律

目前完成的是文件、協作規範及最小 Unreal C++ 起始骨架，不代表已有可玩的遊戲功能。

- **CONFIRMED：** 使用者已明確確認的內容。
- **LEGACY / UNCONFIRMED：** 舊企劃中尚未重新確認的內容。
- **PROPOSAL：** 新建議，等待使用者批准。
- **OPEN：** 尚未決定的事項。

未經使用者明確同意，不得把 LEGACY 或 PROPOSAL 寫成正式設定。不得為了增加 ZIP／GitHub 容量而灌入無用檔案。

## 建議本機目錄

將整個儲存庫 clone 到一般開發資料夾，例如 `D:\\UnrealProjects\\GodslayerCovenant`。不要解壓到 Unreal Engine 安裝目錄。
