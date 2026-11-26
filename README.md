# Power Automate Flow Auditor ("Flow Sentinel")

An advanced XrmToolBox plugin that audits Microsoft Power Automate Cloud Flows triggering on Microsoft Dataverse to detect critical performance anti-patterns, infinite loops, and API limits exhaustion.

---

## Key Features

1. **Flow Risk Scanner**:
   - **Infinite Loop Risk**: Detects flows triggering on entity updates that subsequently update the same entity without filter rows or select columns.
   - **Trigger Flood / Missing Select Columns**: Detects update flows with empty `columnNames` that fire unconditionally on any field edit.
   - **Missing Filter Rows**: Identifies missing OData filter expressions on high-volume tables.
   - **Legacy Connector Detection**: Flags deprecated Dynamics 365 or old Common Data Service connectors that should be upgraded to the modern Dataverse connector.
   - **Orphaned / Disabled Owners**: Identifies active flows owned by deactivated or departed users before OAuth tokens expire.

2. **Dual-Logic API Request Capacity Gauge**:
   - **Logic 1 (Static Complexity Score)**: Traversal of action graphs, loop nesting, and connector calls.
   - **Logic 2 (Dynamic 24h Activity)**: Real-time projection based on past 24-hour record modification telemetry on the trigger entity multiplied by the flow's action count.

3. **1-Click Bulk Remediation**:
   - Interactive attribute picker for Dataverse entities to safely add `columnNames` and filter expressions to flow trigger definitions directly from XrmToolBox.
   - Full JSON diff preview before saving changes to Dataverse.

---

## Author & License
Developed by **Apoorv Gupta**. Released under the **MIT License**.
