using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using Newtonsoft.Json.Linq;
using PowerAutomateFlowAuditor.Models;

namespace PowerAutomateFlowAuditor.Services
{
    public class FlowScannerService
    {
        private readonly IOrganizationService _service;

        public FlowScannerService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<SolutionItem> RetrieveSolutions()
        {
            var solutions = new List<SolutionItem>();

            var query = new QueryExpression("solution")
            {
                ColumnSet = new ColumnSet("solutionid", "uniquename", "friendlyname", "ismanaged", "isvisible"),
                Criteria = new FilterExpression
                {
                    Conditions =
                    {
                        new ConditionExpression("isvisible", ConditionOperator.Equal, true)
                    }
                },
                Orders =
                {
                    new OrderExpression("friendlyname", OrderType.Ascending)
                }
            };

            var results = _service.RetrieveMultiple(query);
            foreach (var entity in results.Entities)
            {
                solutions.Add(new SolutionItem
                {
                    SolutionId = entity.Id,
                    UniqueName = entity.GetAttributeValue<string>("uniquename") ?? string.Empty,
                    FriendlyName = entity.GetAttributeValue<string>("friendlyname") ?? entity.GetAttributeValue<string>("uniquename") ?? "Unnamed Solution",
                    IsManaged = entity.GetAttributeValue<bool>("ismanaged")
                });
            }

            return solutions;
        }

        public List<FlowRiskItem> ScanFlows(Guid? solutionId = null, bool activeOnly = false, bool unmanagedOnly = false)
        {
            var flows = new List<FlowRiskItem>();

            // Query Cloud Flows (category = 5, Modern Cloud Flow)
            var query = new QueryExpression("workflow")
            {
                ColumnSet = new ColumnSet(
                    "workflowid",
                    "name",
                    "statecode",
                    "statuscode",
                    "ownerid",
                    "ismanaged",
                    "clientdata",
                    "createdon",
                    "modifiedon"
                ),
                Criteria = new FilterExpression
                {
                    Conditions =
                    {
                        new ConditionExpression("category", ConditionOperator.Equal, 5), // Cloud Flow
                        new ConditionExpression("type", ConditionOperator.Equal, 1) // Definition
                    }
                },
                Orders =
                {
                    new OrderExpression("name", OrderType.Ascending)
                }
            };

            if (activeOnly)
            {
                query.Criteria.AddCondition("statecode", ConditionOperator.Equal, 1);
            }

            if (unmanagedOnly)
            {
                query.Criteria.AddCondition("ismanaged", ConditionOperator.Equal, false);
            }

            if (solutionId.HasValue && solutionId.Value != Guid.Empty)
            {
                var componentLink = query.AddLink("solutioncomponent", "workflowid", "objectid");
                componentLink.LinkCriteria.AddCondition("solutionid", ConditionOperator.Equal, solutionId.Value);
                componentLink.LinkCriteria.AddCondition("componenttype", ConditionOperator.Equal, 29); // Workflow
            }

            var flowEntities = _service.RetrieveMultiple(query).Entities;
            if (flowEntities.Count == 0)
            {
                return flows;
            }

            // Cross-reference user accounts for disabled owners
            var ownerIds = flowEntities
                .Select(e => e.GetAttributeValue<EntityReference>("ownerid")?.Id)
                .Where(id => id.HasValue && id.Value != Guid.Empty)
                .Select(id => id!.Value)
                .Distinct()
                .ToList();

            var disabledUsers = GetDisabledUserIds(ownerIds);

            foreach (var entity in flowEntities)
            {
                var item = ParseFlowEntity(entity, disabledUsers);
                if (item != null)
                {
                    flows.Add(item);
                }
            }

            return flows;
        }

        private HashSet<Guid> GetDisabledUserIds(List<Guid> ownerIds)
        {
            var disabled = new HashSet<Guid>();
            if (ownerIds == null || ownerIds.Count == 0) return disabled;

            // Batch query users in chunks of 50 to avoid query expression limits
            const int chunkSize = 50;
            for (int i = 0; i < ownerIds.Count; i += chunkSize)
            {
                var chunk = ownerIds.Skip(i).Take(chunkSize).Cast<object>().ToArray();
                var userQuery = new QueryExpression("systemuser")
                {
                    ColumnSet = new ColumnSet("systemuserid", "isdisabled"),
                    Criteria = new FilterExpression
                    {
                        Conditions =
                        {
                            new ConditionExpression("systemuserid", ConditionOperator.In, chunk),
                            new ConditionExpression("isdisabled", ConditionOperator.Equal, true)
                        }
                    }
                };

                var userResults = _service.RetrieveMultiple(userQuery);
                foreach (var u in userResults.Entities)
                {
                    disabled.Add(u.Id);
                }
            }

            return disabled;
        }

        private FlowRiskItem ParseFlowEntity(Entity entity, HashSet<Guid> disabledUsers)
        {
            var flow = new FlowRiskItem
            {
                WorkflowId = entity.Id,
                FlowName = entity.GetAttributeValue<string>("name") ?? "Untitled Flow",
                StateCode = entity.GetAttributeValue<OptionSetValue>("statecode")?.Value ?? 0,
                IsManaged = entity.GetAttributeValue<bool>("ismanaged"),
                RawClientData = entity.GetAttributeValue<string>("clientdata") ?? string.Empty
            };

            var ownerRef = entity.GetAttributeValue<EntityReference>("ownerid");
            if (ownerRef != null)
            {
                flow.OwnerId = ownerRef.Id;
                flow.OwnerName = ownerRef.Name ?? "Unknown";
                flow.IsOwnerDisabled = disabledUsers.Contains(ownerRef.Id);
            }

            if (flow.IsOwnerDisabled)
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.OrphanedOwner,
                    Severity = RiskSeverity.High,
                    Title = "Orphaned Flow (Deactivated Owner)",
                    Description = $"The flow owner '{flow.OwnerName}' is disabled in Dataverse. Flow runs may fail abruptly when connection authorization or tokens expire.",
                    SuggestedRemediation = "Reassign the flow to an active Service Principal or active Service Account with necessary Power Platform licenses."
                });
            }

            if (string.IsNullOrWhiteSpace(flow.RawClientData))
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.HeavyActionCount,
                    Severity = RiskSeverity.Low,
                    Title = "Empty Flow Definition",
                    Description = "No client definition JSON found in Dataverse clientdata.",
                    SuggestedRemediation = "Verify that this cloud flow was properly saved and exported."
                });
                return flow;
            }

            try
            {
                var root = JObject.Parse(flow.RawClientData);
                AnalyzeFlowDefinition(flow, root);
            }
            catch (Exception ex)
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.HeavyActionCount,
                    Severity = RiskSeverity.Low,
                    Title = "JSON Parse Warning",
                    Description = $"Could not parse flow JSON structure: {ex.Message}",
                    SuggestedRemediation = "Inspect flow definition in Power Automate portal."
                });
            }

            return flow;
        }

        private void AnalyzeFlowDefinition(FlowRiskItem flow, JObject root)
        {
            var definition = root["properties"]?["definition"] ?? root["definition"];
            if (definition == null) return;

            var triggers = definition["triggers"] as JObject;
            if (triggers == null || !triggers.Properties().Any())
            {
                flow.TriggerType = "Manual / Scheduled / None";
                return;
            }

            // Inspect the primary trigger
            var primaryTriggerProp = triggers.Properties().FirstOrDefault();
            if (primaryTriggerProp == null) return;

            flow.TriggerKey = primaryTriggerProp.Name;
            var triggerObj = primaryTriggerProp.Value as JObject;
            if (triggerObj == null) return;

            ParseTriggerDetails(flow, triggerObj);

            // Recursively inspect actions
            var actionsObj = definition["actions"] as JObject;
            if (actionsObj != null)
            {
                InspectActionTree(flow, actionsObj);
            }

            // Evaluate Anti-Patterns
            EvaluateAntiPatterns(flow);
        }

        private void ParseTriggerDetails(FlowRiskItem flow, JObject triggerObj)
        {
            var type = triggerObj["type"]?.ToString() ?? string.Empty;
            flow.TriggerType = type;

            var inputs = triggerObj["inputs"] as JObject;
            if (inputs == null) return;

            var host = inputs["host"] as JObject;
            var apiId = host?["apiId"]?.ToString() ?? string.Empty;

            if (apiId.IndexOf("commondataserviceforapps", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                flow.ConnectorType = "Dataverse (Current Environment)";
                flow.IsLegacyConnector = false;
            }
            else if (apiId.IndexOf("commondataservice", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                flow.ConnectorType = "Common Data Service (Legacy)";
                flow.IsLegacyConnector = true;
            }
            else if (apiId.IndexOf("dynamicscrmonline", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                flow.ConnectorType = "Dynamics 365 (Deprecated)";
                flow.IsLegacyConnector = true;
            }
            else
            {
                flow.ConnectorType = string.IsNullOrEmpty(apiId) ? "Standard Connector" : apiId.Split('/').Last();
                flow.IsLegacyConnector = false;
            }

            var parameters = inputs["parameters"] as JObject;
            if (parameters != null)
            {
                flow.TriggerEntity = parameters["entityName"]?.ToString()
                    ?? parameters["item/entityName"]?.ToString()
                    ?? string.Empty;

                var changeType = parameters["changeType"]?.ToString() ?? string.Empty;
                flow.TriggerEvent = NormalizeChangeType(changeType, flow.TriggerKey);

                flow.SelectColumns = parameters["columnNames"]?.ToString()
                    ?? parameters["selectQuery"]?.ToString()
                    ?? string.Empty;

                flow.FilterRows = parameters["filterQuery"]?.ToString()
                    ?? parameters["filterPattern"]?.ToString()
                    ?? string.Empty;

                flow.RunAs = parameters["runAs"]?.ToString() ?? "Triggering User";
            }
        }

        private string NormalizeChangeType(string changeType, string triggerKey)
        {
            if (int.TryParse(changeType, out int code))
            {
                switch (code)
                {
                    case 1: return "Create";
                    case 2: return "Delete";
                    case 3: return "Update";
                    case 4: return "Create or Update";
                    case 5: return "Create or Delete";
                    case 6: return "Update or Delete";
                    case 7: return "Create, Update or Delete";
                }
            }

            if (!string.IsNullOrEmpty(changeType))
            {
                if (changeType.Equals("Added", StringComparison.OrdinalIgnoreCase)) return "Create";
                if (changeType.Equals("Modified", StringComparison.OrdinalIgnoreCase)) return "Update";
                if (changeType.Equals("Deleted", StringComparison.OrdinalIgnoreCase)) return "Delete";
                if (changeType.Equals("AddedOrModified", StringComparison.OrdinalIgnoreCase)) return "Create or Update";
                return changeType;
            }

            // Infer from trigger name for legacy connectors
            var lower = triggerKey.ToLowerInvariant();
            if (lower.Contains("update") || lower.Contains("modified")) return "Update";
            if (lower.Contains("create") || lower.Contains("added")) return "Create";
            if (lower.Contains("delete")) return "Delete";

            return "Automated Event";
        }

        private void InspectActionTree(FlowRiskItem flow, JObject actions)
        {
            foreach (var prop in actions.Properties())
            {
                flow.TotalActionsCount++;
                var actionObj = prop.Value as JObject;
                if (actionObj == null) continue;

                var actionType = actionObj["type"]?.ToString() ?? string.Empty;

                // Check for loops (Foreach / Until)
                if (actionType.Equals("Foreach", StringComparison.OrdinalIgnoreCase) ||
                    actionType.Equals("Until", StringComparison.OrdinalIgnoreCase))
                {
                    flow.LoopsCount++;
                }

                var inputs = actionObj["inputs"] as JObject;
                if (inputs != null)
                {
                    var host = inputs["host"] as JObject;
                    var apiId = host?["apiId"]?.ToString() ?? string.Empty;

                    bool isDataverseAction = apiId.Contains("commondataservice") || apiId.Contains("dynamicscrmonline");
                    if (isDataverseAction)
                    {
                        flow.DataverseActionsCount++;

                        var parameters = inputs["parameters"] as JObject;
                        var entityName = parameters?["entityName"]?.ToString() ?? string.Empty;

                        // Check if this action updates the trigger entity!
                        var operationId = host?["operationId"]?.ToString() ?? string.Empty;
                        bool isUpdateAction = operationId.IndexOf("update", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                              prop.Name.IndexOf("update", StringComparison.OrdinalIgnoreCase) >= 0;

                        if (isUpdateAction && !string.IsNullOrEmpty(flow.TriggerEntity) &&
                            entityName.Equals(flow.TriggerEntity, StringComparison.OrdinalIgnoreCase))
                        {
                            flow.LoopingActions.Add(prop.Name);
                        }
                    }
                }

                // Recursively traverse nested actions (Scope, If condition, Foreach loop, Until)
                var nestedActions = actionObj["actions"] as JObject;
                if (nestedActions != null)
                {
                    InspectActionTree(flow, nestedActions);
                }

                var elseBranch = actionObj["else"]?["actions"] as JObject;
                if (elseBranch != null)
                {
                    InspectActionTree(flow, elseBranch);
                }
            }
        }

        private void EvaluateAntiPatterns(FlowRiskItem flow)
        {
            bool isUpdateTrigger = flow.TriggerEvent.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0;

            // 1. CRITICAL: Infinite Trigger Loop Risk
            if (isUpdateTrigger && flow.LoopingActions.Count > 0)
            {
                bool hasSelectColumns = !string.IsNullOrWhiteSpace(flow.SelectColumns);
                bool hasFilterRows = !string.IsNullOrWhiteSpace(flow.FilterRows);

                if (!hasSelectColumns && !hasFilterRows)
                {
                    flow.Issues.Add(new RiskIssue
                    {
                        Type = RiskType.InfiniteLoop,
                        Severity = RiskSeverity.Critical,
                        Title = "Critical Infinite Loop Risk",
                        Description = $"Flow triggers on '{flow.TriggerEntity}' Update and has downstream action(s) [{string.Join(", ", flow.LoopingActions)}] updating the same '{flow.TriggerEntity}' table WITHOUT Select Columns or Filter Rows. This can cause an unstoppable cascading loop exhausting API request quotas.",
                        SuggestedRemediation = "Specify 'Select Columns' on the trigger to limit firing to specific attributes, and add a trigger condition or filter rows."
                    });
                }
                else if (!hasSelectColumns)
                {
                    flow.Issues.Add(new RiskIssue
                    {
                        Type = RiskType.RecursiveUpdateRisk,
                        Severity = RiskSeverity.High,
                        Title = "Recursive Update Loop Risk",
                        Description = $"Flow updates its own trigger table '{flow.TriggerEntity}' via [{string.Join(", ", flow.LoopingActions)}]. While it has filter rows, it has no 'Select Columns', so any attribute modification on the record will trigger this flow again.",
                        SuggestedRemediation = "Add 'Select Columns' so the flow only responds to the attributes it is designed to process."
                    });
                }
            }

            // 2. HIGH: Missing Select Columns (Trigger Flooding)
            if (isUpdateTrigger && string.IsNullOrWhiteSpace(flow.SelectColumns))
            {
                // Only add if not already flagged as Critical
                if (!flow.Issues.Any(i => i.Type == RiskType.InfiniteLoop))
                {
                    flow.Issues.Add(new RiskIssue
                    {
                        Type = RiskType.MissingSelectColumns,
                        Severity = RiskSeverity.High,
                        Title = "Missing Select Columns (Trigger Flooding)",
                        Description = $"Flow triggers on '{flow.TriggerEntity}' Update with empty Select Columns. It will execute on EVERY single field change (including background system updates like modifiedon), causing massive unnecessary API request burn.",
                        SuggestedRemediation = "Configure 'Select Columns' in the trigger with comma-separated logical attribute names (e.g., statuscode, ownerid)."
                    });
                }
            }

            // 3. MEDIUM: Missing Filter Rows
            if (!string.IsNullOrEmpty(flow.TriggerEntity) && string.IsNullOrWhiteSpace(flow.FilterRows))
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.MissingFilterRows,
                    Severity = RiskSeverity.Medium,
                    Title = "Missing Filter Rows (Unscoped Scope)",
                    Description = $"Flow triggers on '{flow.TriggerEntity}' without an OData 'Filter Rows' condition. The flow will initiate runs for all records regardless of business status or criteria.",
                    SuggestedRemediation = "Add an OData filter expression (e.g., statecode eq 0 and statuscode eq 1) to filter records before triggering."
                });
            }

            // 4. MEDIUM: Legacy Connector
            if (flow.IsLegacyConnector)
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.LegacyConnector,
                    Severity = RiskSeverity.Medium,
                    Title = $"Legacy Connector ({flow.ConnectorType})",
                    Description = "Flow is using an older Common Data Service or Dynamics 365 connector that lacks modern environment routing, connection reference support, and performance optimizations.",
                    SuggestedRemediation = "Migrate to the modern 'Microsoft Dataverse (Current Environment)' connector."
                });
            }

            // 5. Action count complexity
            if (flow.TotalActionsCount > 40 || flow.LoopsCount >= 3)
            {
                flow.Issues.Add(new RiskIssue
                {
                    Type = RiskType.HeavyActionCount,
                    Severity = RiskSeverity.Low,
                    Title = "High Flow Complexity",
                    Description = $"Flow has {flow.TotalActionsCount} total actions and {flow.LoopsCount} nested loops. Highly complex flows consume multiple API actions per execution.",
                    SuggestedRemediation = "Break down into modular child flows or batch operations."
                });
            }

            // Calculate Static Complexity Score (0 - 100)
            int complexity = (flow.TotalActionsCount * 2) + (flow.DataverseActionsCount * 5) + (flow.LoopsCount * 15);
            if (string.IsNullOrWhiteSpace(flow.SelectColumns) && isUpdateTrigger) complexity += 25;
            if (flow.LoopingActions.Count > 0) complexity += 30;
            flow.StaticComplexityScore = Math.Min(100, complexity);
        }
    }
}
