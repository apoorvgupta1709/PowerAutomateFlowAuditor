using System;
using System.Collections.Generic;
using System.Linq;

namespace PowerAutomateFlowAuditor.Models
{
    public enum RiskSeverity
    {
        Healthy = 0,
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum RiskType
    {
        InfiniteLoop,
        MissingSelectColumns,
        MissingFilterRows,
        OrphanedOwner,
        LegacyConnector,
        RecursiveUpdateRisk,
        HeavyActionCount
    }

    public class RiskIssue
    {
        public RiskType Type { get; set; }
        public RiskSeverity Severity { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SuggestedRemediation { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"[{Severity}] {Title}: {Description}";
        }
    }

    public class FlowRiskItem
    {
        public Guid WorkflowId { get; set; }
        public string FlowName { get; set; } = string.Empty;
        public int StateCode { get; set; }
        public bool IsActive => StateCode == 1;
        public string StateText => IsActive ? "Turned On" : "Turned Off";

        public Guid OwnerId { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public bool IsOwnerDisabled { get; set; }

        public bool IsManaged { get; set; }
        public string ManagedText => IsManaged ? "Managed" : "Unmanaged";

        public string ConnectorType { get; set; } = "Unknown";
        public bool IsLegacyConnector { get; set; }

        public string TriggerKey { get; set; } = string.Empty;
        public string TriggerType { get; set; } = string.Empty;
        public string TriggerEvent { get; set; } = string.Empty;
        public string TriggerEntity { get; set; } = string.Empty;
        public string TriggerEntityDisplayName { get; set; } = string.Empty;

        public string SelectColumns { get; set; } = string.Empty;
        public string FilterRows { get; set; } = string.Empty;
        public string RunAs { get; set; } = string.Empty;

        public List<RiskIssue> Issues { get; set; } = new List<RiskIssue>();

        public RiskSeverity OverallSeverity
        {
            get
            {
                if (!IsActive && Issues.Count > 0)
                {
                    // If flow is turned off, cap critical to Medium/Low since it's not firing live
                    var max = Issues.Max(i => i.Severity);
                    return max >= RiskSeverity.High ? RiskSeverity.Medium : max;
                }
                return Issues.Count > 0 ? Issues.Max(i => i.Severity) : RiskSeverity.Healthy;
            }
        }

        public int TotalActionsCount { get; set; }
        public int DataverseActionsCount { get; set; }
        public int LoopsCount { get; set; }
        public List<string> LoopingActions { get; set; } = new List<string>();

        // Logic 1: Static Complexity Score (0 - 100)
        public int StaticComplexityScore { get; set; }
        public string StaticComplexityRating
        {
            get
            {
                if (StaticComplexityScore >= 70) return "Very High";
                if (StaticComplexityScore >= 45) return "High";
                if (StaticComplexityScore >= 20) return "Moderate";
                return "Low";
            }
        }

        // Logic 2: Dynamic 24-Hour Projected Requests
        public long? Entity24hMutations { get; set; }
        public long? EstimatedDaily24hRequests { get; set; }

        public string RawClientData { get; set; } = string.Empty;
    }

    public class SolutionItem
    {
        public Guid SolutionId { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public string FriendlyName { get; set; } = string.Empty;
        public bool IsManaged { get; set; }

        public override string ToString()
        {
            return $"{FriendlyName} ({(IsManaged ? "Managed" : "Unmanaged")})";
        }
    }

    public class EntityAttributeItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string AttributeType { get; set; } = string.Empty;
        public bool IsSelected { get; set; }

        public override string ToString()
        {
            return string.IsNullOrEmpty(DisplayName) ? LogicalName : $"{DisplayName} ({LogicalName})";
        }
    }

    public class EntityDropdownItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsCustom { get; set; }

        public override string ToString()
        {
            return string.IsNullOrEmpty(DisplayName) ? LogicalName : $"{DisplayName} ({LogicalName})";
        }
    }
}
