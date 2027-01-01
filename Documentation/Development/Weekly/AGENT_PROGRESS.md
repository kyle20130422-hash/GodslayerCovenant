# Agent Progress Board

這是《弒神契約》的每週進度總表。Cursor 與 Codex 必須在完成任務後更新本檔與各自報告，並推送到 GitHub。

## 狀態定義

- **NOT STARTED**：尚未開始。
- **IN PROGRESS**：正在執行。
- **DONE**：完成且已提供可核對證據。
- **BLOCKED**：受環境、權限、工具或素材問題阻擋；必須寫明原因。
- **NEEDS REVIEW**：Agent 已提交，等待 ChatGPT 檢查。

不可因為「看過程式碼」就把編譯任務標記 DONE。每個 DONE 必須附上 commit SHA、報告路徑及可核對的測試結果。

## Current cycle

| 項目 | 負責者 | 狀態 | 證據 |
|---|---|---|---|
| Cycle 01 — Cursor 靜態檢查 | Cursor | NOT STARTED | 尚無報告 |
| Cycle 01 — UE 5.7.4 本機編譯 | Codex | WAITING FOR CURSOR | 尚無報告 |
| Cycle 01 — ChatGPT 整合審查 | ChatGPT | WAITING | 等待兩份報告 |

## Cycle 01 checklist

- [ ] Cursor 完成 C1–C7。
- [ ] Codex 完成 X1–X8，或明確標記 BLOCKED 並提供證據。
- [ ] ChatGPT 已檢查遠端分支與報告。
- [ ] 本週結論已寫入本檔。
- [ ] 下週任務已依實際完成程度制定。

## Latest verified state

- 2027-01-01：專案規範、文件、UE 5.7 專案描述檔與最小 C++ Module 已提交至 main。
- 2027-01-01：建立共用工作分支 `agents/week-01-foundation`。
- 尚未取得使用者電腦的 UE 5.7.4 編譯日誌。
- 尚未確認 Unreal Editor 能成功開啟本專案。

## Agent reports

- Cursor: `Documentation/Development/Weekly/CURSOR_REPORT.md`（尚未提交）
- Codex: `Documentation/Development/Weekly/CODEX_REPORT.md`（尚未提交）

## Handoff rule

每個週期結束後，ChatGPT 必須：
1. 讀取遠端 `AGENT_PROGRESS.md`、Cursor 報告、Codex 報告及分支 diff。
2. 區分已完成、被阻擋、只有靜態檢查、真正編譯成功的工作。
3. 不重複派發已完成工作。
4. 將未完成工作延續到下一週，或按依賴關係拆解。
5. 只派發下一個最合理、可驗收的週期任務。

進度只有在 Agent commit 並 push 到 GitHub 後，才能從遠端被 ChatGPT 檢查。ChatGPT 不會在本機或背景自動監看 Cursor／Codex。
