namespace PowerAutomateFlowAuditor.UI
{
    partial class FlowAuditorControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tsMain = new System.Windows.Forms.ToolStrip();
            this.tsbScan = new System.Windows.Forms.ToolStripButton();
            this.tsSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslblSolution = new System.Windows.Forms.ToolStripLabel();
            this.tscbSolutions = new System.Windows.Forms.ToolStripComboBox();
            this.tsSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbActiveOnly = new System.Windows.Forms.ToolStripButton();
            this.tsbUnmanagedOnly = new System.Windows.Forms.ToolStripButton();
            this.tsSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tslblLogic = new System.Windows.Forms.ToolStripLabel();
            this.tscbApiLogic = new System.Windows.Forms.ToolStripComboBox();
            this.tsSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbExportCsv = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tsbLinkedIn = new System.Windows.Forms.ToolStripButton();
            this.tsbSponsor = new System.Windows.Forms.ToolStripButton();

            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalFlowsVal = new System.Windows.Forms.Label();
            this.lblTotalFlowsTitle = new System.Windows.Forms.Label();

            this.cardLoops = new System.Windows.Forms.Panel();
            this.lblCriticalLoopsVal = new System.Windows.Forms.Label();
            this.lblCriticalLoopsTitle = new System.Windows.Forms.Label();

            this.cardFloods = new System.Windows.Forms.Panel();
            this.lblTriggerFloodsVal = new System.Windows.Forms.Label();
            this.lblTriggerFloodsTitle = new System.Windows.Forms.Label();

            this.cardOrphaned = new System.Windows.Forms.Panel();
            this.lblOrphanedVal = new System.Windows.Forms.Label();
            this.lblOrphanedTitle = new System.Windows.Forms.Label();

            this.cardEst = new System.Windows.Forms.Panel();
            this.lblEstRequestsVal = new System.Windows.Forms.Label();
            this.lblEstRequestsTitle = new System.Windows.Forms.Label();

            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cbFlowSearch = new System.Windows.Forms.ComboBox();
            this.lblSeverityFilter = new System.Windows.Forms.Label();
            this.cbSeverityFilter = new System.Windows.Forms.ComboBox();

            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvFlows = new System.Windows.Forms.DataGridView();

            this.tabDetails = new System.Windows.Forms.TabControl();
            this.tabIssues = new System.Windows.Forms.TabPage();
            this.pnlIssuesContainer = new System.Windows.Forms.Panel();

            this.tabRemediation = new System.Windows.Forms.TabPage();
            this.pnlRemediationTop = new System.Windows.Forms.Panel();
            this.lblRemediationEntity = new System.Windows.Forms.Label();
            this.cbRemediationEntity = new System.Windows.Forms.ComboBox();
            this.lblFilterPreset = new System.Windows.Forms.Label();
            this.cbFilterPresets = new System.Windows.Forms.ComboBox();
            this.lblRemediationFilterRows = new System.Windows.Forms.Label();
            this.txtRemediationFilterRows = new System.Windows.Forms.TextBox();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.lblManagedNotice = new System.Windows.Forms.Label();
            this.btnApplyFix = new System.Windows.Forms.Button();
            this.btnPreviewDiff = new System.Windows.Forms.Button();

            this.pnlRemediationCenter = new System.Windows.Forms.Panel();
            this.pnlAttrToolbar = new System.Windows.Forms.Panel();
            this.lblAttrCategory = new System.Windows.Forms.Label();
            this.cbAttrCategory = new System.Windows.Forms.ComboBox();
            this.txtAttributeSearch = new System.Windows.Forms.TextBox();
            this.btnSelectCommon = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.lblAttrHelp = new System.Windows.Forms.Label();
            this.clbAttributes = new System.Windows.Forms.CheckedListBox();
            this.lblSelectedPreview = new System.Windows.Forms.Label();
            this.txtSelectedColumnsPreview = new System.Windows.Forms.TextBox();

            this.tabJson = new System.Windows.Forms.TabPage();
            this.pnlJsonTop = new System.Windows.Forms.Panel();
            this.btnCopyJson = new System.Windows.Forms.Button();
            this.txtJsonDefinition = new System.Windows.Forms.TextBox();

            this.tsMain.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.cardLoops.SuspendLayout();
            this.cardFloods.SuspendLayout();
            this.cardOrphaned.SuspendLayout();
            this.cardEst.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlows)).BeginInit();
            this.tabDetails.SuspendLayout();
            this.tabIssues.SuspendLayout();
            this.tabRemediation.SuspendLayout();
            this.pnlRemediationTop.SuspendLayout();
            this.pnlRemediationCenter.SuspendLayout();
            this.tabJson.SuspendLayout();
            this.pnlJsonTop.SuspendLayout();
            this.SuspendLayout();

            // 
            // tsMain
            // 
            this.tsMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.tsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsbScan,
                this.tsSeparator1,
                this.tslblSolution,
                this.tscbSolutions,
                this.tsSeparator2,
                this.tsbActiveOnly,
                this.tsbUnmanagedOnly,
                this.tsSeparator3,
                this.tslblLogic,
                this.tscbApiLogic,
                this.tsSeparator4,
                this.tsbExportCsv,
                this.tsbClose,
                this.tsbLinkedIn,
                this.tsbSponsor
            });
            this.tsMain.Location = new System.Drawing.Point(0, 0);
            this.tsMain.Name = "tsMain";
            this.tsMain.Size = new System.Drawing.Size(1200, 31);
            this.tsMain.TabIndex = 0;
            this.tsMain.Text = "Main Menu";

            // 
            // tsbScan
            // 
            this.tsbScan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbScan.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.tsbScan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbScan.Name = "tsbScan";
            this.tsbScan.Size = new System.Drawing.Size(180, 28);
            this.tsbScan.Text = "▶ Scan Environment Flows";
            this.tsbScan.Click += new System.EventHandler(this.tsbScan_Click);

            // 
            // tslblSolution
            // 
            this.tslblSolution.Name = "tslblSolution";
            this.tslblSolution.Size = new System.Drawing.Size(68, 28);
            this.tslblSolution.Text = "Solution:";

            // 
            // tscbSolutions
            // 
            this.tscbSolutions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscbSolutions.Name = "tscbSolutions";
            this.tscbSolutions.Size = new System.Drawing.Size(200, 31);
            this.tscbSolutions.SelectedIndexChanged += new System.EventHandler(this.tscbSolutions_SelectedIndexChanged);

            // 
            // tsbActiveOnly
            // 
            this.tsbActiveOnly.Checked = true;
            this.tsbActiveOnly.CheckOnClick = true;
            this.tsbActiveOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbActiveOnly.Name = "tsbActiveOnly";
            this.tsbActiveOnly.Size = new System.Drawing.Size(117, 28);
            this.tsbActiveOnly.Text = "Active (On) Only";

            // 
            // tsbUnmanagedOnly
            // 
            this.tsbUnmanagedOnly.CheckOnClick = true;
            this.tsbUnmanagedOnly.Name = "tsbUnmanagedOnly";
            this.tsbUnmanagedOnly.Size = new System.Drawing.Size(130, 28);
            this.tsbUnmanagedOnly.Text = "Custom (Unmanaged)";

            // 
            // tslblLogic
            // 
            this.tslblLogic.Name = "tslblLogic";
            this.tslblLogic.Size = new System.Drawing.Size(71, 28);
            this.tslblLogic.Text = "API Metric:";

            // 
            // tscbApiLogic
            // 
            this.tscbApiLogic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscbApiLogic.Items.AddRange(new object[] {
                "Both (Static + 24h Activity)",
                "Logic 1 (Static Complexity)",
                "Logic 2 (Dynamic 24h Activity)"
            });
            this.tscbApiLogic.Name = "tscbApiLogic";
            this.tscbApiLogic.Size = new System.Drawing.Size(210, 31);
            this.tscbApiLogic.SelectedIndex = 0;

            // 
            // tsbExportCsv
            // 
            this.tsbExportCsv.Name = "tsbExportCsv";
            this.tsbExportCsv.Size = new System.Drawing.Size(84, 28);
            this.tsbExportCsv.Text = "Export CSV";
            this.tsbExportCsv.Click += new System.EventHandler(this.tsbExportCsv_Click);

            // 
            // tsbClose
            // 
            this.tsbClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(49, 28);
            this.tsbClose.Text = "Close";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);

            // 
            // tsbLinkedIn
            // 
            this.tsbLinkedIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbLinkedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(102)))), ((int)(((byte)(194)))));
            this.tsbLinkedIn.Name = "tsbLinkedIn";
            this.tsbLinkedIn.Size = new System.Drawing.Size(100, 28);
            this.tsbLinkedIn.Text = "🔗 LinkedIn";
            this.tsbLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.tsbLinkedIn.Click += new System.EventHandler(this.tsbLinkedIn_Click);

            // 
            // tsbSponsor
            // 
            this.tsbSponsor.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbSponsor.ForeColor = System.Drawing.Color.FromArgb(219, 39, 119);
            this.tsbSponsor.Name = "tsbSponsor";
            this.tsbSponsor.Size = new System.Drawing.Size(125, 28);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.Click += new System.EventHandler(this.tsbSponsor_Click);

            // 
            // pnlCards
            // 
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlCards.Controls.Add(this.cardEst);
            this.pnlCards.Controls.Add(this.cardOrphaned);
            this.pnlCards.Controls.Add(this.cardFloods);
            this.pnlCards.Controls.Add(this.cardLoops);
            this.pnlCards.Controls.Add(this.cardTotal);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 31);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlCards.Size = new System.Drawing.Size(1200, 75);
            this.pnlCards.TabIndex = 1;

            // Setup Card Total
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotal.Controls.Add(this.lblTotalFlowsVal);
            this.cardTotal.Controls.Add(this.lblTotalFlowsTitle);
            this.cardTotal.Location = new System.Drawing.Point(12, 10);
            this.cardTotal.Size = new System.Drawing.Size(170, 55);

            this.lblTotalFlowsTitle.Text = "TOTAL FLOWS";
            this.lblTotalFlowsTitle.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold);
            this.lblTotalFlowsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalFlowsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalFlowsTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);

            this.lblTotalFlowsVal.Text = "0";
            this.lblTotalFlowsVal.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTotalFlowsVal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTotalFlowsVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalFlowsVal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);

            // Setup Card Loops
            this.cardLoops.BackColor = System.Drawing.Color.White;
            this.cardLoops.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardLoops.Controls.Add(this.lblCriticalLoopsVal);
            this.cardLoops.Controls.Add(this.lblCriticalLoopsTitle);
            this.cardLoops.Location = new System.Drawing.Point(192, 10);
            this.cardLoops.Size = new System.Drawing.Size(180, 55);

            this.lblCriticalLoopsTitle.Text = "🚨 CRITICAL LOOPS";
            this.lblCriticalLoopsTitle.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold);
            this.lblCriticalLoopsTitle.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCriticalLoopsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCriticalLoopsTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);

            this.lblCriticalLoopsVal.Text = "0";
            this.lblCriticalLoopsVal.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblCriticalLoopsVal.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCriticalLoopsVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCriticalLoopsVal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);

            // Setup Card Floods
            this.cardFloods.BackColor = System.Drawing.Color.White;
            this.cardFloods.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardFloods.Controls.Add(this.lblTriggerFloodsVal);
            this.cardFloods.Controls.Add(this.lblTriggerFloodsTitle);
            this.cardFloods.Location = new System.Drawing.Point(382, 10);
            this.cardFloods.Size = new System.Drawing.Size(200, 55);

            this.lblTriggerFloodsTitle.Text = "⚠️ UNFILTERED UPDATES";
            this.lblTriggerFloodsTitle.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold);
            this.lblTriggerFloodsTitle.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblTriggerFloodsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTriggerFloodsTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);

            this.lblTriggerFloodsVal.Text = "0";
            this.lblTriggerFloodsVal.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTriggerFloodsVal.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblTriggerFloodsVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTriggerFloodsVal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);

            // Setup Card Orphaned
            this.cardOrphaned.BackColor = System.Drawing.Color.White;
            this.cardOrphaned.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardOrphaned.Controls.Add(this.lblOrphanedVal);
            this.cardOrphaned.Controls.Add(this.lblOrphanedTitle);
            this.cardOrphaned.Location = new System.Drawing.Point(592, 10);
            this.cardOrphaned.Size = new System.Drawing.Size(180, 55);

            this.lblOrphanedTitle.Text = "👤 DEACTIVATED OWNERS";
            this.lblOrphanedTitle.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold);
            this.lblOrphanedTitle.ForeColor = System.Drawing.Color.FromArgb(147, 51, 234);
            this.lblOrphanedTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrphanedTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);

            this.lblOrphanedVal.Text = "0";
            this.lblOrphanedVal.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblOrphanedVal.ForeColor = System.Drawing.Color.FromArgb(147, 51, 234);
            this.lblOrphanedVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrphanedVal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);

            // Setup Card Est
            this.cardEst.BackColor = System.Drawing.Color.White;
            this.cardEst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardEst.Controls.Add(this.lblEstRequestsVal);
            this.cardEst.Controls.Add(this.lblEstRequestsTitle);
            this.cardEst.Location = new System.Drawing.Point(782, 10);
            this.cardEst.Size = new System.Drawing.Size(220, 55);

            this.lblEstRequestsTitle.Text = "⚡ EST. DAILY API REQUESTS";
            this.lblEstRequestsTitle.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold);
            this.lblEstRequestsTitle.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblEstRequestsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstRequestsTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);

            this.lblEstRequestsVal.Text = "0/day";
            this.lblEstRequestsVal.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblEstRequestsVal.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
            this.lblEstRequestsVal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstRequestsVal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);

            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.BackColor = System.Drawing.Color.White;
            this.pnlFilterBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilterBar.Controls.Add(this.cbSeverityFilter);
            this.pnlFilterBar.Controls.Add(this.lblSeverityFilter);
            this.pnlFilterBar.Controls.Add(this.cbFlowSearch);
            this.pnlFilterBar.Controls.Add(this.lblSearch);
            this.pnlFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBar.Location = new System.Drawing.Point(0, 106);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.pnlFilterBar.Size = new System.Drawing.Size(1200, 42);
            this.pnlFilterBar.TabIndex = 2;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 12);
            this.lblSearch.Text = "Search / Select Flow:";

            this.cbFlowSearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbFlowSearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbFlowSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbFlowSearch.Location = new System.Drawing.Point(160, 8);
            this.cbFlowSearch.Size = new System.Drawing.Size(360, 26);
            this.cbFlowSearch.TextChanged += new System.EventHandler(this.cbFlowSearch_TextChanged);
            this.cbFlowSearch.SelectedIndexChanged += new System.EventHandler(this.cbFlowSearch_SelectedIndexChanged);

            this.lblSeverityFilter.AutoSize = true;
            this.lblSeverityFilter.Location = new System.Drawing.Point(545, 12);
            this.lblSeverityFilter.Text = "Risk Filter:";

            this.cbSeverityFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSeverityFilter.Items.AddRange(new object[] {
                "All Severities",
                "🚨 Critical Loops Only",
                "⚠️ High Risks Only",
                "⚡ Medium Risks Only",
                "✓ Healthy Only"
            });
            this.cbSeverityFilter.Location = new System.Drawing.Point(625, 8);
            this.cbSeverityFilter.Size = new System.Drawing.Size(200, 26);
            this.cbSeverityFilter.SelectedIndex = 0;
            this.cbSeverityFilter.SelectedIndexChanged += new System.EventHandler(this.cbSeverityFilter_SelectedIndexChanged);

            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 148);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitMain.Size = new System.Drawing.Size(1200, 652);
            this.splitMain.SplitterDistance = 330;
            this.splitMain.TabIndex = 3;

            // 
            // dgvFlows
            // 
            this.dgvFlows.AllowUserToAddRows = false;
            this.dgvFlows.AllowUserToDeleteRows = false;
            this.dgvFlows.AllowUserToResizeRows = false;
            this.dgvFlows.BackgroundColor = System.Drawing.Color.White;
            this.dgvFlows.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFlows.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFlows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFlows.MultiSelect = false;
            this.dgvFlows.ReadOnly = true;
            this.dgvFlows.RowHeadersVisible = false;
            this.dgvFlows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlows.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvFlows_CellFormatting);
            this.dgvFlows.SelectionChanged += new System.EventHandler(this.dgvFlows_SelectionChanged);

            // 
            // tabDetails
            // 
            this.tabDetails.Controls.Add(this.tabIssues);
            this.tabDetails.Controls.Add(this.tabRemediation);
            this.tabDetails.Controls.Add(this.tabJson);
            this.tabDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDetails.Location = new System.Drawing.Point(0, 0);
            this.tabDetails.Name = "tabDetails";
            this.tabDetails.SelectedIndex = 0;

            // Tab Issues
            this.tabIssues.Text = "🚨 Anti-Patterns & Risk Diagnosis";
            this.tabIssues.Controls.Add(this.pnlIssuesContainer);
            this.pnlIssuesContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIssuesContainer.AutoScroll = true;
            this.pnlIssuesContainer.Padding = new System.Windows.Forms.Padding(12);

            // Tab Remediation
            this.tabRemediation.Text = "⚡ 1-Click Remediation (Fixer)";
            this.tabRemediation.Controls.Add(this.pnlRemediationCenter);
            this.tabRemediation.Controls.Add(this.pnlRemediationTop);

            this.pnlRemediationTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRemediationTop.Height = 100;
            this.pnlRemediationTop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            // Row 1
            this.lblRemediationEntity.Text = "Target Entity:";
            this.lblRemediationEntity.Location = new System.Drawing.Point(12, 12);
            this.lblRemediationEntity.AutoSize = true;

            this.cbRemediationEntity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRemediationEntity.Location = new System.Drawing.Point(110, 8);
            this.cbRemediationEntity.Size = new System.Drawing.Size(260, 26);
            this.cbRemediationEntity.SelectedIndexChanged += new System.EventHandler(this.cbRemediationEntity_SelectedIndexChanged);

            this.lblFilterPreset.Text = "Filter Preset:";
            this.lblFilterPreset.Location = new System.Drawing.Point(385, 12);
            this.lblFilterPreset.AutoSize = true;

            this.cbFilterPresets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterPresets.Items.AddRange(new object[] {
                "-- Select a Filter Preset --",
                "statecode eq 0 (Active Records Only)",
                "statecode eq 1 (Inactive Records Only)",
                "statuscode eq 1 (Active Status Reason)",
                "statuscode ne 2 (Exclude Inactive / Closed)",
                "modifiedon ge @{addDays(utcNow(), -1)} (Modified in 24h)",
                "-- Clear Current Filter --"
            });
            this.cbFilterPresets.Location = new System.Drawing.Point(470, 8);
            this.cbFilterPresets.Size = new System.Drawing.Size(320, 26);
            this.cbFilterPresets.SelectedIndex = 0;
            this.cbFilterPresets.SelectedIndexChanged += new System.EventHandler(this.cbFilterPresets_SelectedIndexChanged);

            this.btnPreviewDiff.Text = "👁 Preview JSON Changes";
            this.btnPreviewDiff.Location = new System.Drawing.Point(810, 6);
            this.btnPreviewDiff.Size = new System.Drawing.Size(180, 30);
            this.btnPreviewDiff.Click += new System.EventHandler(this.btnPreviewDiff_Click);

            this.btnApplyFix.Text = "⚡ Apply Fix to Flow";
            this.btnApplyFix.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApplyFix.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnApplyFix.Location = new System.Drawing.Point(1000, 6);
            this.btnApplyFix.Size = new System.Drawing.Size(170, 30);
            this.btnApplyFix.Click += new System.EventHandler(this.btnApplyFix_Click);

            // Row 2
            this.lblRemediationFilterRows.Text = "Active OData Filter:";
            this.lblRemediationFilterRows.Location = new System.Drawing.Point(12, 45);
            this.lblRemediationFilterRows.AutoSize = true;

            this.txtRemediationFilterRows.Location = new System.Drawing.Point(145, 42);
            this.txtRemediationFilterRows.Size = new System.Drawing.Size(645, 26);

            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.Location = new System.Drawing.Point(800, 40);
            this.btnClearFilter.Size = new System.Drawing.Size(65, 30);
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);

            this.lblManagedNotice.Text = "⚠️ Managed flow: direct in-place remediation disabled. Please apply fix in development source solution.";
            this.lblManagedNotice.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblManagedNotice.Location = new System.Drawing.Point(12, 74);
            this.lblManagedNotice.AutoSize = true;
            this.lblManagedNotice.Visible = false;

            this.pnlRemediationTop.Controls.Add(this.lblRemediationEntity);
            this.pnlRemediationTop.Controls.Add(this.cbRemediationEntity);
            this.pnlRemediationTop.Controls.Add(this.lblFilterPreset);
            this.pnlRemediationTop.Controls.Add(this.cbFilterPresets);
            this.pnlRemediationTop.Controls.Add(this.btnPreviewDiff);
            this.pnlRemediationTop.Controls.Add(this.btnApplyFix);
            this.pnlRemediationTop.Controls.Add(this.lblRemediationFilterRows);
            this.pnlRemediationTop.Controls.Add(this.txtRemediationFilterRows);
            this.pnlRemediationTop.Controls.Add(this.btnClearFilter);
            this.pnlRemediationTop.Controls.Add(this.lblManagedNotice);

            // Center: Attribute Checklist & Category Filters
            this.pnlRemediationCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRemediationCenter.Padding = new System.Windows.Forms.Padding(12);

            this.pnlAttrToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAttrToolbar.Height = 36;

            this.lblAttrCategory.Text = "Category Filter:";
            this.lblAttrCategory.Location = new System.Drawing.Point(0, 8);
            this.lblAttrCategory.AutoSize = true;

            this.cbAttrCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAttrCategory.Items.AddRange(new object[] {
                "All Attributes",
                "Custom Attributes Only (_)",
                "Standard Attributes",
                "Status & State (statuscode, statecode)",
                "Primary Key & Names",
                "Date / Timestamp Attributes"
            });
            this.cbAttrCategory.Location = new System.Drawing.Point(105, 5);
            this.cbAttrCategory.Size = new System.Drawing.Size(250, 26);
            this.cbAttrCategory.SelectedIndex = 0;
            this.cbAttrCategory.SelectedIndexChanged += new System.EventHandler(this.cbAttrCategory_SelectedIndexChanged);

            this.txtAttributeSearch.Location = new System.Drawing.Point(370, 5);
            this.txtAttributeSearch.Size = new System.Drawing.Size(220, 26);
            this.txtAttributeSearch.TextChanged += new System.EventHandler(this.txtAttributeSearch_TextChanged);

            this.btnSelectCommon.Text = "✓ Select Recommended Columns";
            this.btnSelectCommon.Location = new System.Drawing.Point(605, 4);
            this.btnSelectCommon.Size = new System.Drawing.Size(230, 28);
            this.btnSelectCommon.Click += new System.EventHandler(this.btnSelectCommon_Click);

            this.btnClearSelection.Text = "✗ Clear All";
            this.btnClearSelection.Location = new System.Drawing.Point(845, 4);
            this.btnClearSelection.Size = new System.Drawing.Size(100, 28);
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);

            this.pnlAttrToolbar.Controls.Add(this.lblAttrCategory);
            this.pnlAttrToolbar.Controls.Add(this.cbAttrCategory);
            this.pnlAttrToolbar.Controls.Add(this.txtAttributeSearch);
            this.pnlAttrToolbar.Controls.Add(this.btnSelectCommon);
            this.pnlAttrToolbar.Controls.Add(this.btnClearSelection);

            this.lblAttrHelp.Text = "Select Columns Checklist (Attributes that trigger this flow):";
            this.lblAttrHelp.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAttrHelp.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblAttrHelp.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);

            this.clbAttributes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbAttributes.CheckOnClick = true;
            this.clbAttributes.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbAttributes_ItemCheck);

            this.lblSelectedPreview.Text = "Selected Columns String (auto-generated comma-separated):";
            this.lblSelectedPreview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSelectedPreview.Padding = new System.Windows.Forms.Padding(0, 8, 0, 4);

            this.txtSelectedColumnsPreview.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSelectedColumnsPreview.ReadOnly = true;

            this.pnlRemediationCenter.Controls.Add(this.clbAttributes);
            this.pnlRemediationCenter.Controls.Add(this.lblAttrHelp);
            this.pnlRemediationCenter.Controls.Add(this.pnlAttrToolbar);
            this.pnlRemediationCenter.Controls.Add(this.lblSelectedPreview);
            this.pnlRemediationCenter.Controls.Add(this.txtSelectedColumnsPreview);

            // Tab JSON
            this.tabJson.Text = "📄 Flow Definition (JSON)";
            this.tabJson.Controls.Add(this.txtJsonDefinition);
            this.tabJson.Controls.Add(this.pnlJsonTop);

            this.pnlJsonTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlJsonTop.Height = 40;
            this.pnlJsonTop.Padding = new System.Windows.Forms.Padding(8);
            this.btnCopyJson.Text = "📋 Copy JSON to Clipboard";
            this.btnCopyJson.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnCopyJson.Width = 200;
            this.btnCopyJson.Click += new System.EventHandler(this.btnCopyJson_Click);
            this.pnlJsonTop.Controls.Add(this.btnCopyJson);

            this.txtJsonDefinition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJsonDefinition.Multiline = true;
            this.txtJsonDefinition.ReadOnly = true;
            this.txtJsonDefinition.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtJsonDefinition.Font = new System.Drawing.Font("Consolas", 9F);

            // Assembly of main layout
            this.splitMain.Panel1.Controls.Add(this.dgvFlows);
            this.splitMain.Panel2.Controls.Add(this.tabDetails);

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlFilterBar);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.tsMain);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Size = new System.Drawing.Size(1200, 800);
            this.Load += new System.EventHandler(this.FlowAuditorControl_Load);

            this.tsMain.ResumeLayout(false);
            this.tsMain.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.cardLoops.ResumeLayout(false);
            this.cardFloods.ResumeLayout(false);
            this.cardOrphaned.ResumeLayout(false);
            this.cardEst.ResumeLayout(false);
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlows)).EndInit();
            this.tabDetails.ResumeLayout(false);
            this.tabIssues.ResumeLayout(false);
            this.tabRemediation.ResumeLayout(false);
            this.pnlRemediationTop.ResumeLayout(false);
            this.pnlRemediationTop.PerformLayout();
            this.pnlRemediationCenter.ResumeLayout(false);
            this.pnlRemediationCenter.PerformLayout();
            this.tabJson.ResumeLayout(false);
            this.tabJson.PerformLayout();
            this.pnlJsonTop.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ToolStrip tsMain;
        private System.Windows.Forms.ToolStripButton tsbScan;
        private System.Windows.Forms.ToolStripSeparator tsSeparator1;
        private System.Windows.Forms.ToolStripLabel tslblSolution;
        private System.Windows.Forms.ToolStripComboBox tscbSolutions;
        private System.Windows.Forms.ToolStripSeparator tsSeparator2;
        private System.Windows.Forms.ToolStripButton tsbActiveOnly;
        private System.Windows.Forms.ToolStripButton tsbUnmanagedOnly;
        private System.Windows.Forms.ToolStripSeparator tsSeparator3;
        private System.Windows.Forms.ToolStripLabel tslblLogic;
        private System.Windows.Forms.ToolStripComboBox tscbApiLogic;
        private System.Windows.Forms.ToolStripSeparator tsSeparator4;
        private System.Windows.Forms.ToolStripButton tsbExportCsv;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripButton tsbLinkedIn;
        private System.Windows.Forms.ToolStripButton tsbSponsor;

        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalFlowsVal;
        private System.Windows.Forms.Label lblTotalFlowsTitle;

        private System.Windows.Forms.Panel cardLoops;
        private System.Windows.Forms.Label lblCriticalLoopsVal;
        private System.Windows.Forms.Label lblCriticalLoopsTitle;

        private System.Windows.Forms.Panel cardFloods;
        private System.Windows.Forms.Label lblTriggerFloodsVal;
        private System.Windows.Forms.Label lblTriggerFloodsTitle;

        private System.Windows.Forms.Panel cardOrphaned;
        private System.Windows.Forms.Label lblOrphanedVal;
        private System.Windows.Forms.Label lblOrphanedTitle;

        private System.Windows.Forms.Panel cardEst;
        private System.Windows.Forms.Label lblEstRequestsVal;
        private System.Windows.Forms.Label lblEstRequestsTitle;

        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cbFlowSearch;
        private System.Windows.Forms.Label lblSeverityFilter;
        private System.Windows.Forms.ComboBox cbSeverityFilter;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvFlows;

        private System.Windows.Forms.TabControl tabDetails;
        private System.Windows.Forms.TabPage tabIssues;
        private System.Windows.Forms.Panel pnlIssuesContainer;

        private System.Windows.Forms.TabPage tabRemediation;
        private System.Windows.Forms.Panel pnlRemediationTop;
        private System.Windows.Forms.Label lblRemediationEntity;
        private System.Windows.Forms.ComboBox cbRemediationEntity;
        private System.Windows.Forms.Label lblFilterPreset;
        private System.Windows.Forms.ComboBox cbFilterPresets;
        private System.Windows.Forms.Label lblRemediationFilterRows;
        private System.Windows.Forms.TextBox txtRemediationFilterRows;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Label lblManagedNotice;
        private System.Windows.Forms.Button btnPreviewDiff;
        private System.Windows.Forms.Button btnApplyFix;

        private System.Windows.Forms.Panel pnlRemediationCenter;
        private System.Windows.Forms.Panel pnlAttrToolbar;
        private System.Windows.Forms.Label lblAttrCategory;
        private System.Windows.Forms.ComboBox cbAttrCategory;
        private System.Windows.Forms.TextBox txtAttributeSearch;
        private System.Windows.Forms.Button btnSelectCommon;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.Label lblAttrHelp;
        private System.Windows.Forms.CheckedListBox clbAttributes;
        private System.Windows.Forms.Label lblSelectedPreview;
        private System.Windows.Forms.TextBox txtSelectedColumnsPreview;

        private System.Windows.Forms.TabPage tabJson;
        private System.Windows.Forms.Panel pnlJsonTop;
        private System.Windows.Forms.Button btnCopyJson;
        private System.Windows.Forms.TextBox txtJsonDefinition;
    }
}
