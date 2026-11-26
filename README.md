# Power Automate Flow Auditor ("Flow Sentinel")

[![XrmToolBox](https://img.shields.io/badge/XrmToolBox-Plugin-blue.svg)](https://www.xrmtoolbox.com/)
[![NuGet](https://img.shields.io/nuget/v/PowerAutomateFlowAuditor.svg)](https://www.nuget.org/packages/PowerAutomateFlowAuditor/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Sponsor](https://img.shields.io/badge/Sponsor-%E2%9D%A4-pink.svg)](https://github.com/sponsors/apoorvgupta1709)

> **Diagnose, Audit, and Remediate Performance Anti-Patterns in Microsoft Dataverse Cloud Flows.**  
> Prevent infinite trigger loops, stop runaway API request consumption, and fix un-scoped Update triggers in seconds.

---

## 📌 The Problem

In enterprise Microsoft Dataverse and Dynamics 365 environments, **un-scoped Power Automate Cloud Flows are the #1 cause of performance degradation and API quota burn**:
* **The Infinite Trigger Loop:** A flow triggered on an entity Update modifies that exact same entity without condition checks or Select Columns, triggering itself continuously until Power Platform service protection limits terminate execution.
* **Trigger Flooding:** A flow triggered on Update with empty **Select Columns** executes every time *any* attribute on the record changes (including internal system background timestamps like `modifiedon`), generating thousands of unintended executions daily.
* **Orphaned Flows:** Flows owned by departed or deactivated team members continue running until OAuth tokens expire, causing sudden silent business process failures.

---

## ⚡ Core Features

### 1. Automated Anti-Pattern Scanner
* **🚨 Critical Infinite Loop Detector:** Evaluates Dataverse action trees across nested scopes, conditions, and loops to detect self-updating recursive patterns.
* **⚠️ Trigger Flood / Missing Select Columns:** Scans all solution-aware flows in your environment and flags update triggers running without column filters.
* **⚡ Missing Filter Rows (OData):** Flags flows lacking scoping criteria on high-volume tables.
* **👤 Orphaned / Disabled Owner Detection:** Cross-references flow owners against `systemuser.isdisabled` to identify at-risk flows before token expiration.
* **Legacy Connector Identification:** Flags older `Common Data Service` or `Dynamics 365` connectors that should be modernized.

### 2. Dual-Logic API Request Capacity Gauge
* **Logic 1 (Static Action Complexity):** Calculates an algorithmic complexity rating based on connector calls, branching depth, and loop iterations per execution.
* **Logic 2 (Dynamic 24h Activity):** Connects to Dataverse telemetry, queries record mutation volume on the trigger table over the last 24 hours, and projects real daily API consumption ($M \times \text{Actions}$).
* **Both Logics View:** Compare static complexity against live 24h mutation volume simultaneously.

### 3. 1-Click In-Tool Remediation (Fixer)
* **Interactive Attribute Picker:** Dynamically retrieves Dataverse table schema metadata so you can check off required trigger attributes from a list (no manual typing or spelling errors).
* **Filter Presets:** Apply common OData conditions (`statecode eq 0`, `statuscode eq 1`, date filters) with one click.
* **JSON Diff Preview:** Inspect side-by-side JSON before/after trigger definitions before saving.
* **Direct Dataverse Update:** Patches the cloud flow's `clientdata` directly in Dataverse.

---

## 🚀 Installation

### Option A: Via XrmToolBox Tool Library (Recommended)
1. Open **XrmToolBox**.
2. Go to **Configuration** > **Tool Library**.
3. Search for **Power Automate Flow Auditor**.
4. Click **Install**.

### Option B: Via NuGet
Download the package directly from [NuGet.org](https://www.nuget.org/packages/PowerAutomateFlowAuditor/):
```powershell
Install-Package PowerAutomateFlowAuditor
```

---

## 📖 Quick Start Guide

1. **Connect:** Open XrmToolBox and establish a connection to your Microsoft Dataverse environment.
2. **Scan:** Click **`▶ Scan Environment Flows`** in the top menu.
3. **Filter:** Use the solution filter or the **Search / Select Flow** dropdown to isolate specific flows.
4. **Inspect:** Select any flagged flow in the grid to view:
   * **Anti-Patterns & Risk Diagnosis:** Detailed breakdown of detected loop pathways and why the flow is at risk.
   * **1-Click Remediation:** Pick the specific columns that should trigger the flow and insert filter presets.
   * **Flow Definition (JSON):** Formatted Logic Apps workflow JSON.
5. **Remediate:** Click **`⚡ Apply Fix to Flow`** to patch the trigger definition directly in Dataverse.
6. **Export:** Click **`Export CSV`** to generate an executive risk audit for your organization.

---

## 🛠 Architecture & Compatibility

* **Target Framework:** .NET Framework 4.8
* **Host Application:** XrmToolBox (v1.2025.7.71+)
* **Connectors Audited:**
  * Microsoft Dataverse (Current Environment)
  * Common Data Service (Legacy)
  * Dynamics 365 (Deprecated)

---

## 💖 Support & Contributions

If this tool saved your environment from infinite loops or saved your company API capacity fees, consider supporting ongoing development:

[![Sponsor via GitHub](https://img.shields.io/badge/Sponsor-GitHub%20Sponsors-pink?style=for-the-badge&logo=github)](https://github.com/sponsors/apoorvgupta1709)

* **Issues & Suggestions:** Please open an issue on the [GitHub Issue Tracker](https://github.com/apoorvgupta1709/PowerAutomateFlowAuditor/issues).
* **Pull Requests:** PRs for new risk engines or performance enhancements are welcome!

---

## 📄 License
This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.  
Created and maintained with ❤️ by **[Apoorv Gupta](https://github.com/apoorvgupta1709)**.
