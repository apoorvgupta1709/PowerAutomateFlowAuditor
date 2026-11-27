using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using Label = System.Windows.Forms.Label;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PowerAutomateFlowAuditor.Models;
using PowerAutomateFlowAuditor.Services;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;

namespace PowerAutomateFlowAuditor.UI
{
    public partial class FlowAuditorControl : PluginControlBase, IGitHubPlugin
    {
        private FlowScannerService? _scannerService;
        private ApiEstimationService? _apiService;
        private FlowRemediationService? _remediationService;

        private List<FlowRiskItem> _scannedFlows = new List<FlowRiskItem>();
        private List<SolutionItem> _solutions = new List<SolutionItem>();
        private List<EntityDropdownItem> _allEntities = new List<EntityDropdownItem>();
        private FlowRiskItem? _selectedFlow;
        private List<EntityAttributeItem> _cachedAttributes = new List<EntityAttributeItem>();

        public FlowAuditorControl()
        {
            InitializeComponent();
        }

        public string UserName => "apoorvgupta1709";
        public string RepositoryName => "PowerAutomateFlowAuditor";

        private void FlowAuditorControl_Load(object sender, EventArgs e)
        {
            ShowInfoNotification("Connect to a Microsoft Dataverse environment and click '▶ Scan Environment Flows' to begin.", null);
            if (EnsureServices())
            {
                LoadSolutionsAsync();
                LoadAllEntitiesAsync();
            }
        }

        private bool EnsureServices()
        {
            if (Service == null) return false;
            _scannerService = new FlowScannerService(Service);
            _apiService = new ApiEstimationService(Service);
            _remediationService = new FlowRemediationService(Service);
            return true;
        }

        private void LoadAllEntitiesAsync()
        {
            if (_remediationService == null) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading Dataverse entity metadata for selectors...",
                Work = (worker, args) =>
                {
                    args.Result = _remediationService.RetrieveAllEntities();
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null) return;

                    _allEntities = (List<EntityDropdownItem>)args.Result;
                    cbRemediationEntity.BeginUpdate();
                    cbRemediationEntity.Items.Clear();
                    cbRemediationEntity.Items.Add("-- Select Entity --");

                    foreach (var ent in _allEntities)
                    {
                        cbRemediationEntity.Items.Add(ent);
                    }

                    if (cbRemediationEntity.Items.Count > 0)
                    {
                        cbRemediationEntity.SelectedIndex = 0;
                    }
                    cbRemediationEntity.EndUpdate();
                }
            });
        }

        private void LoadSolutionsAsync()
        {
            if (_scannerService == null) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading Dataverse solutions...",
                Work = (worker, args) =>
                {
                    args.Result = _scannerService.RetrieveSolutions();
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        LogError(args.Error.Message);
                        return;
                    }

                    _solutions = (List<SolutionItem>)args.Result;
                    tscbSolutions.Items.Clear();
                    tscbSolutions.Items.Add("All Solutions (Default)");

                    foreach (var sol in _solutions)
                    {
                        tscbSolutions.Items.Add(sol);
                    }

                    tscbSolutions.SelectedIndex = 0;
                }
            });
        }

        private void tsbScan_Click(object sender, EventArgs e)
        {
            ExecuteMethod(ScanFlows);
        }

        private void ScanFlows()
        {
            if (!EnsureServices())
            {
                MessageBox.Show("Please connect to Microsoft Dataverse first.", "Connection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_solutions.Count == 0)
            {
                LoadSolutionsAsync();
            }

            if (_allEntities.Count == 0)
            {
                LoadAllEntitiesAsync();
            }

            Guid? solutionId = null;
            if (tscbSolutions.SelectedIndex > 0 && tscbSolutions.SelectedItem is SolutionItem selectedSol)
            {
                solutionId = selectedSol.SolutionId;
            }

            bool activeOnly = tsbActiveOnly.Checked;
            bool unmanagedOnly = tsbUnmanagedOnly.Checked;
            bool calculate24h = tscbApiLogic.SelectedIndex != 1; // Not "Logic 1 (Static only)"

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Scanning Dataverse Cloud Flows for performance anti-patterns...",
                Work = (worker, args) =>
                {
                    worker.ReportProgress(0, "Querying modern cloud flows from Dataverse...");
                    var flows = _scannerService!.ScanFlows(solutionId, activeOnly, unmanagedOnly);

                    if (calculate24h && flows.Count > 0)
                    {
                        worker.ReportProgress(50, "Estimating 24-hour entity modification telemetry...");
                        _apiService!.CalculateDynamicEstimates(flows, msg => worker.ReportProgress(75, msg));
                    }

                    args.Result = flows;
                },
                ProgressChanged = (args) =>
                {
                    SetWorkingMessage(args.UserState?.ToString() ?? "Auditing flows...");
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to scan flows: {args.Error.Message}", "Scanning Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _scannedFlows = (List<FlowRiskItem>)args.Result;
                    UpdateSummaryCards();
                    PopulateFlowSearchDropdown();
                    ApplyFiltersAndBindGrid();
                }
            });
        }

        private void PopulateFlowSearchDropdown()
        {
            cbFlowSearch.BeginUpdate();
            cbFlowSearch.Items.Clear();
            cbFlowSearch.Items.Add($"-- All Flows ({_scannedFlows.Count}) --");

            foreach (var flowName in _scannedFlows.Select(f => f.FlowName).Distinct().OrderBy(n => n))
            {
                cbFlowSearch.Items.Add(flowName);
            }

            if (cbFlowSearch.Items.Count > 0)
            {
                cbFlowSearch.SelectedIndex = 0;
            }
            cbFlowSearch.EndUpdate();
        }

        private void UpdateSummaryCards()
        {
            int total = _scannedFlows.Count;
            int criticalLoops = _scannedFlows.Count(f => f.Issues.Any(i => i.Type == RiskType.InfiniteLoop));
            int triggerFloods = _scannedFlows.Count(f => f.Issues.Any(i => i.Type == RiskType.MissingSelectColumns));
            int orphaned = _scannedFlows.Count(f => f.IsOwnerDisabled);
            long totalEstRequests = _scannedFlows.Where(f => f.EstimatedDaily24hRequests.HasValue).Sum(f => f.EstimatedDaily24hRequests!.Value);

            lblTotalFlowsVal.Text = total.ToString();
            lblCriticalLoopsVal.Text = criticalLoops.ToString();
            lblTriggerFloodsVal.Text = triggerFloods.ToString();
            lblOrphanedVal.Text = orphaned.ToString();
            lblEstRequestsVal.Text = totalEstRequests > 0 ? $"{totalEstRequests:N0}/day" : "N/A";
        }

        private void ApplyFiltersAndBindGrid()
        {
            string search = cbFlowSearch.Text.Trim();
            if (search.StartsWith("-- All Flows", StringComparison.OrdinalIgnoreCase))
            {
                search = string.Empty;
            }
            search = search.ToLowerInvariant();
            int severityFilter = cbSeverityFilter.SelectedIndex; // 0 = All, 1 = Critical, 2 = High, 3 = Medium, 4 = Healthy

            var filtered = _scannedFlows.Where(f =>
            {
                if (!string.IsNullOrEmpty(search))
                {
                    bool matchName = f.FlowName.ToLowerInvariant().Contains(search);
                    bool matchEntity = f.TriggerEntity.ToLowerInvariant().Contains(search);
                    bool matchOwner = f.OwnerName.ToLowerInvariant().Contains(search);
                    if (!matchName && !matchEntity && !matchOwner) return false;
                }

                if (severityFilter == 1 && f.OverallSeverity != RiskSeverity.Critical) return false;
                if (severityFilter == 2 && f.OverallSeverity != RiskSeverity.High) return false;
                if (severityFilter == 3 && f.OverallSeverity != RiskSeverity.Medium) return false;
                if (severityFilter == 4 && f.OverallSeverity != RiskSeverity.Healthy) return false;

                return true;
            }).OrderByDescending(f => f.OverallSeverity)
              .ThenByDescending(f => f.EstimatedDaily24hRequests ?? 0)
              .ToList();

            dgvFlows.DataSource = null;
            dgvFlows.DataSource = filtered;
            ConfigureGridColumns();
        }

        private void ConfigureGridColumns()
        {
            if (dgvFlows.Columns.Count == 0) return;

            // Configure headers and visibility
            foreach (DataGridViewColumn col in dgvFlows.Columns)
            {
                col.Visible = false;
            }

            ShowGridColumn("OverallSeverity", "Risk Severity", 110);
            ShowGridColumn("FlowName", "Flow Name", 220);
            ShowGridColumn("StateText", "State", 80);
            ShowGridColumn("TriggerEntity", "Trigger Table", 110);
            ShowGridColumn("TriggerEvent", "Event", 90);
            ShowGridColumn("SelectColumns", "Select Columns", 130);
            ShowGridColumn("FilterRows", "Filter Rows", 130);
            ShowGridColumn("StaticComplexityRating", "Complexity", 90);
            ShowGridColumn("EstimatedDaily24hRequests", "Est. 24h Requests", 120);
            ShowGridColumn("OwnerName", "Flow Owner", 130);
            ShowGridColumn("ManagedText", "Type", 80);

            dgvFlows.AutoResizeRows();
        }

        private void ShowGridColumn(string propName, string headerText, int width)
        {
            if (dgvFlows.Columns.Contains(propName))
            {
                var col = dgvFlows.Columns[propName];
                col.Visible = true;
                col.HeaderText = headerText;
                col.Width = width;
            }
        }

        private void dgvFlows_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvFlows.Rows.Count) return;

            var row = dgvFlows.Rows[e.RowIndex];
            var flow = row.DataBoundItem as FlowRiskItem;
            if (flow == null) return;

            // Highlight severity column
            if (dgvFlows.Columns[e.ColumnIndex].DataPropertyName == "OverallSeverity")
            {
                switch (flow.OverallSeverity)
                {
                    case RiskSeverity.Critical:
                        e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                        e.CellStyle.Font = new Font(dgvFlows.Font, FontStyle.Bold);
                        e.Value = "🚨 CRITICAL";
                        break;
                    case RiskSeverity.High:
                        e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                        e.CellStyle.Font = new Font(dgvFlows.Font, FontStyle.Bold);
                        e.Value = "⚠️ HIGH";
                        break;
                    case RiskSeverity.Medium:
                        e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                        e.CellStyle.ForeColor = Color.FromArgb(161, 98, 7);
                        e.Value = "⚡ MEDIUM";
                        break;
                    default:
                        e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
                        e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                        e.Value = "✓ Healthy";
                        break;
                }
            }

            // Highlight disabled owner
            if (dgvFlows.Columns[e.ColumnIndex].DataPropertyName == "OwnerName" && flow.IsOwnerDisabled)
            {
                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.Font = new Font(dgvFlows.Font, FontStyle.Strikeout);
                e.Value = $"{flow.OwnerName} (DISABLED)";
            }

            // Format numbers
            if (dgvFlows.Columns[e.ColumnIndex].DataPropertyName == "EstimatedDaily24hRequests" && e.Value is long num)
            {
                e.Value = $"{num:N0}";
            }
        }

        private void dgvFlows_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFlows.SelectedRows.Count == 0) return;

            _selectedFlow = dgvFlows.SelectedRows[0].DataBoundItem as FlowRiskItem;
            if (_selectedFlow == null) return;

            DisplayFlowDetails(_selectedFlow);
        }

        private void DisplayFlowDetails(FlowRiskItem flow)
        {
            // Tab 1: Issues
            pnlIssuesContainer.Controls.Clear();
            if (flow.Issues.Count == 0)
            {
                var lblHealthy = new Label
                {
                    Text = "✓ No anti-patterns detected. This flow follows Dataverse performance best practices.",
                    ForeColor = Color.Green,
                    Font = new Font(Font, FontStyle.Bold),
                    Dock = DockStyle.Top,
                    Height = 40,
                    Padding = new Padding(10)
                };
                pnlIssuesContainer.Controls.Add(lblHealthy);
            }
            else
            {
                foreach (var issue in flow.Issues.OrderByDescending(i => i.Severity))
                {
                    pnlIssuesContainer.Controls.Add(CreateIssueCard(issue));
                }
            }

            // Tab 2: Remediation
            SelectRemediationEntity(flow.TriggerEntity);
            txtRemediationFilterRows.Text = flow.FilterRows;
            MatchFilterPreset(flow.FilterRows);
            txtSelectedColumnsPreview.Text = flow.SelectColumns;
            btnApplyFix.Enabled = !flow.IsManaged;
            lblManagedNotice.Visible = flow.IsManaged;

            if (!string.IsNullOrWhiteSpace(flow.TriggerEntity))
            {
                LoadEntityAttributesForRemediation(flow.TriggerEntity, flow.SelectColumns);
            }
            else if (cbRemediationEntity.SelectedItem is EntityDropdownItem selItem)
            {
                LoadEntityAttributesForRemediation(selItem.LogicalName, flow.SelectColumns);
            }
            else
            {
                clbAttributes.Items.Clear();
                _cachedAttributes.Clear();
            }

            // Tab 3: JSON Viewer
            try
            {
                if (!string.IsNullOrWhiteSpace(flow.RawClientData))
                {
                    var formatted = JToken.Parse(flow.RawClientData).ToString(Formatting.Indented);
                    txtJsonDefinition.Text = formatted;
                }
                else
                {
                    txtJsonDefinition.Text = "// No definition found.";
                }
            }
            catch
            {
                txtJsonDefinition.Text = flow.RawClientData;
            }
        }

        private Panel CreateIssueCard(RiskIssue issue)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(12),
                BackColor = issue.Severity == RiskSeverity.Critical ? Color.FromArgb(254, 242, 242) :
                            issue.Severity == RiskSeverity.High ? Color.FromArgb(255, 251, 235) : Color.FromArgb(248, 250, 252)
            };

            var lblTitle = new Label
            {
                Text = $"[{issue.Severity}] {issue.Title}",
                Font = new Font(Font.FontFamily, 9.5f, FontStyle.Bold),
                ForeColor = issue.Severity == RiskSeverity.Critical ? Color.FromArgb(153, 27, 27) :
                            issue.Severity == RiskSeverity.High ? Color.FromArgb(146, 64, 14) : Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = issue.Description,
                Font = new Font(Font.FontFamily, 9.0f, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85),
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 4, 0, 4)
            };

            var lblFix = new Label
            {
                Text = $"Recommended Fix: {issue.SuggestedRemediation}",
                Font = new Font(Font.FontFamily, 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(3, 105, 161),
                Dock = DockStyle.Top,
                AutoSize = true
            };

            pnl.Controls.Add(lblFix);
            pnl.Controls.Add(lblDesc);
            pnl.Controls.Add(lblTitle);

            return pnl;
        }

        private void SelectRemediationEntity(string? entityLogicalName)
        {
            if (string.IsNullOrWhiteSpace(entityLogicalName))
            {
                if (cbRemediationEntity.Items.Count > 0)
                {
                    cbRemediationEntity.SelectedIndex = 0;
                }
                return;
            }

            for (int i = 1; i < cbRemediationEntity.Items.Count; i++)
            {
                if (cbRemediationEntity.Items[i] is EntityDropdownItem ent &&
                    ent.LogicalName.Equals(entityLogicalName, StringComparison.OrdinalIgnoreCase))
                {
                    cbRemediationEntity.SelectedIndex = i;
                    return;
                }
            }

            var newItem = new EntityDropdownItem { LogicalName = entityLogicalName ?? string.Empty, DisplayName = entityLogicalName ?? string.Empty };
            cbRemediationEntity.Items.Add(newItem);
            cbRemediationEntity.SelectedItem = newItem;
        }

        private void MatchFilterPreset(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                cbFilterPresets.SelectedIndex = 0;
                return;
            }

            if (filter.Equals("statecode eq 0", StringComparison.OrdinalIgnoreCase)) cbFilterPresets.SelectedIndex = 1;
            else if (filter.Equals("statecode eq 1", StringComparison.OrdinalIgnoreCase)) cbFilterPresets.SelectedIndex = 2;
            else if (filter.Equals("statuscode eq 1", StringComparison.OrdinalIgnoreCase)) cbFilterPresets.SelectedIndex = 3;
            else if (filter.Equals("statuscode ne 2", StringComparison.OrdinalIgnoreCase)) cbFilterPresets.SelectedIndex = 4;
            else if (filter.Contains("modifiedon ge")) cbFilterPresets.SelectedIndex = 5;
            else cbFilterPresets.SelectedIndex = 0;
        }

        private void cbRemediationEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRemediationEntity.SelectedItem is EntityDropdownItem sel)
            {
                LoadEntityAttributesForRemediation(sel.LogicalName, txtSelectedColumnsPreview.Text);
            }
            else
            {
                clbAttributes.Items.Clear();
                _cachedAttributes.Clear();
            }
        }

        private void cbFilterPresets_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbFilterPresets.SelectedIndex)
            {
                case 1: txtRemediationFilterRows.Text = "statecode eq 0"; break;
                case 2: txtRemediationFilterRows.Text = "statecode eq 1"; break;
                case 3: txtRemediationFilterRows.Text = "statuscode eq 1"; break;
                case 4: txtRemediationFilterRows.Text = "statuscode ne 2"; break;
                case 5: txtRemediationFilterRows.Text = "modifiedon ge @{addDays(utcNow(), -1)}"; break;
                case 6: txtRemediationFilterRows.Text = string.Empty; cbFilterPresets.SelectedIndex = 0; break;
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtRemediationFilterRows.Text = string.Empty;
            cbFilterPresets.SelectedIndex = 0;
        }

        private void cbAttrCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterAndBindAttributeChecklist(txtSelectedColumnsPreview.Text);
        }

        private void btnSelectCommon_Click(object sender, EventArgs e)
        {
            var commonNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "statuscode", "statecode", "ownerid", "name", "modifiedon", "createdon"
            };

            for (int i = 0; i < clbAttributes.Items.Count; i++)
            {
                if (clbAttributes.Items[i] is EntityAttributeItem attr && commonNames.Contains(attr.LogicalName))
                {
                    clbAttributes.SetItemChecked(i, true);
                }
            }
            UpdateSelectedColumnsPreview();
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbAttributes.Items.Count; i++)
            {
                clbAttributes.SetItemChecked(i, false);
            }
            txtSelectedColumnsPreview.Text = string.Empty;
        }

        private void LoadEntityAttributesForRemediation(string entityLogicalName, string existingSelectColumns)
        {
            clbAttributes.Items.Clear();
            if (string.IsNullOrWhiteSpace(entityLogicalName) || _remediationService == null) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Loading attribute schema for '{entityLogicalName}'...",
                Work = (worker, args) =>
                {
                    args.Result = _remediationService.RetrieveEntityAttributes(entityLogicalName);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null) return;

                    _cachedAttributes = (List<EntityAttributeItem>)args.Result;
                    FilterAndBindAttributeChecklist(existingSelectColumns);
                }
            });
        }

        private void FilterAndBindAttributeChecklist(string existingSelectColumns)
        {
            var existingSet = new HashSet<string>(
                (existingSelectColumns ?? string.Empty).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLowerInvariant()),
                StringComparer.OrdinalIgnoreCase
            );

            clbAttributes.BeginUpdate();
            clbAttributes.Items.Clear();
            string filter = txtAttributeSearch.Text.Trim().ToLowerInvariant();
            int catIndex = cbAttrCategory.SelectedIndex;

            foreach (var attr in _cachedAttributes)
            {
                if (catIndex == 1 && !attr.LogicalName.Contains("_")) continue;
                if (catIndex == 2 && attr.LogicalName.Contains("_")) continue;
                if (catIndex == 3 && !attr.LogicalName.Contains("state") && !attr.LogicalName.Contains("status")) continue;
                if (catIndex == 4 && !attr.LogicalName.EndsWith("id") && !attr.LogicalName.Contains("name")) continue;
                if (catIndex == 5 && !attr.AttributeType.Contains("DateTime") && !attr.LogicalName.Contains("date") && !attr.LogicalName.Contains("on")) continue;

                if (!string.IsNullOrEmpty(filter) &&
                    !attr.LogicalName.ToLowerInvariant().Contains(filter) &&
                    !attr.DisplayName.ToLowerInvariant().Contains(filter))
                {
                    continue;
                }

                bool isChecked = existingSet.Contains(attr.LogicalName);
                clbAttributes.Items.Add(attr, isChecked);
            }
            clbAttributes.EndUpdate();
        }

        private void txtAttributeSearch_TextChanged(object sender, EventArgs e)
        {
            FilterAndBindAttributeChecklist(txtSelectedColumnsPreview.Text);
        }

        private void clbAttributes_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(UpdateSelectedColumnsPreview));
        }

        private void UpdateSelectedColumnsPreview()
        {
            var selected = clbAttributes.CheckedItems.Cast<EntityAttributeItem>()
                .Select(a => a.LogicalName)
                .Distinct()
                .ToList();

            txtSelectedColumnsPreview.Text = string.Join(",", selected);
        }

        private void btnPreviewDiff_Click(object sender, EventArgs e)
        {
            if (_selectedFlow == null || _remediationService == null) return;

            string preview = _remediationService.GenerateDiffPreview(
                _selectedFlow.RawClientData,
                _selectedFlow.TriggerKey,
                txtSelectedColumnsPreview.Text,
                txtRemediationFilterRows.Text
            );

            var diffForm = new Form
            {
                Text = $"Diff Preview: {_selectedFlow.FlowName}",
                Size = new Size(700, 500),
                StartPosition = FormStartPosition.CenterParent
            };

            var txtDiff = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5f),
                Text = preview
            };

            diffForm.Controls.Add(txtDiff);
            diffForm.ShowDialog(this);
        }

        private void btnApplyFix_Click(object sender, EventArgs e)
        {
            if (_selectedFlow == null || _remediationService == null) return;

            if (_selectedFlow.IsManaged)
            {
                MessageBox.Show("This flow is managed and cannot be modified directly in this environment. Please export and update it in the development source solution.", "Managed Flow", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to apply the updated Select Columns and Filter Rows directly to '{_selectedFlow.FlowName}' in Dataverse?\r\n\r\nSelect Columns: {txtSelectedColumnsPreview.Text}\r\nFilter Rows: {txtRemediationFilterRows.Text}",
                "Confirm Remediation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Applying remediation to flow '{_selectedFlow.FlowName}'...",
                Work = (worker, args) =>
                {
                    _remediationService.ApplyTriggerFix(
                        _selectedFlow.WorkflowId,
                        _selectedFlow.RawClientData,
                        _selectedFlow.TriggerKey,
                        txtSelectedColumnsPreview.Text,
                        txtRemediationFilterRows.Text
                    );
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to apply fix: {args.Error.Message}", "Remediation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show("Flow trigger successfully updated in Dataverse! Rescanning flow...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ScanFlows();
                }
            });
        }

        private void btnCopyJson_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtJsonDefinition.Text))
            {
                Clipboard.SetText(txtJsonDefinition.Text);
                MessageBox.Show("Flow JSON copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsbExportCsv_Click(object sender, EventArgs e)
        {
            if (_scannedFlows.Count == 0)
            {
                MessageBox.Show("No audited flows to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "PowerAutomate_Flow_Audit.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Severity,FlowName,State,TriggerEntity,TriggerEvent,SelectColumns,FilterRows,LoopingActions,IssuesCount,OwnerName,IsOwnerDisabled,EstDaily24hRequests,Managed");

                    foreach (var f in _scannedFlows)
                    {
                        sb.AppendLine($"\"{f.OverallSeverity}\",\"{f.FlowName}\",\"{f.StateText}\",\"{f.TriggerEntity}\",\"{f.TriggerEvent}\",\"{f.SelectColumns}\",\"{f.FilterRows}\",\"{string.Join(";", f.LoopingActions)}\",{f.Issues.Count},\"{f.OwnerName}\",{f.IsOwnerDisabled},{f.EstimatedDaily24hRequests ?? 0},{f.IsManaged}");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Audit exported successfully to {sfd.FileName}", "Export Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void cbFlowSearch_TextChanged(object sender, EventArgs e) => ApplyFiltersAndBindGrid();

        private void cbFlowSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBindGrid();
            if (cbFlowSearch.SelectedIndex > 0 && dgvFlows.Rows.Count > 0)
            {
                dgvFlows.Rows[0].Selected = true;
            }
        }

        private void tscbSolutions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Service != null)
            {
                ScanFlows();
            }
        }

        private void cbSeverityFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFiltersAndBindGrid();
        private void tsbClose_Click(object sender, EventArgs e) => CloseTool();

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.linkedin.com/in/apoorv-gupta-298825185/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open LinkedIn profile: " + ex.Message, "LinkedIn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://github.com/sponsors/apoorvgupta1709",
                    UseShellExecute = true
                });
            }
            catch
            {
                // Fallback
                System.Diagnostics.Process.Start("https://github.com/sponsors/apoorvgupta1709");
            }
        }
    }
}
