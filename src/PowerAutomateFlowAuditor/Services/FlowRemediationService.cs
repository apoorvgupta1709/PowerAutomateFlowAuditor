using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PowerAutomateFlowAuditor.Models;

namespace PowerAutomateFlowAuditor.Services
{
    public class FlowRemediationService
    {
        private readonly IOrganizationService _service;

        public FlowRemediationService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<EntityAttributeItem> RetrieveEntityAttributes(string entityLogicalName)
        {
            var attributes = new List<EntityAttributeItem>();
            if (string.IsNullOrWhiteSpace(entityLogicalName)) return attributes;

            try
            {
                var request = new RetrieveEntityRequest
                {
                    LogicalName = entityLogicalName,
                    EntityFilters = EntityFilters.Attributes
                };

                var response = (RetrieveEntityResponse)_service.Execute(request);
                if (response?.EntityMetadata?.Attributes == null) return attributes;

                foreach (var attr in response.EntityMetadata.Attributes)
                {
                    // Exclude internal non-valid attributes
                    if (attr.AttributeType == null) continue;
                    if (attr.IsValidForRead != true && attr.IsValidForUpdate != true) continue;

                    string dispName = attr.DisplayName?.UserLocalizedLabel?.Label ?? attr.LogicalName;

                    attributes.Add(new EntityAttributeItem
                    {
                        LogicalName = attr.LogicalName,
                        DisplayName = dispName,
                        AttributeType = attr.AttributeType.ToString()
                    });
                }

                return attributes.OrderBy(a => a.DisplayName).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve metadata for entity '{entityLogicalName}': {ex.Message}", ex);
            }
        }

        public string GenerateDiffPreview(string rawClientData, string triggerKey, string newSelectColumns, string newFilterRows)
        {
            if (string.IsNullOrWhiteSpace(rawClientData)) return "No client definition available.";

            try
            {
                var root = JObject.Parse(rawClientData);
                var definition = root["properties"]?["definition"] ?? root["definition"];
                var triggers = definition?["triggers"] as JObject;
                if (triggers == null) return "No triggers found in definition.";

                var trigger = (string.IsNullOrEmpty(triggerKey) ? triggers.Properties().FirstOrDefault()?.Value : triggers[triggerKey]) as JObject;
                if (trigger == null) return "Trigger node not found.";

                string beforeJson = trigger.ToString(Formatting.Indented);

                // Clone and apply changes
                var clonedTrigger = (JObject)trigger.DeepClone();
                var parameters = clonedTrigger["inputs"]?["parameters"] as JObject;
                if (parameters != null)
                {
                    if (!string.IsNullOrEmpty(newSelectColumns))
                    {
                        parameters["columnNames"] = newSelectColumns;
                    }
                    if (!string.IsNullOrEmpty(newFilterRows))
                    {
                        parameters["filterQuery"] = newFilterRows;
                    }
                }

                string afterJson = clonedTrigger.ToString(Formatting.Indented);

                return $"=== CURRENT TRIGGER CONFIGURATION ===\r\n{beforeJson}\r\n\r\n=== PROPOSED REMEDIATION ===\r\n{afterJson}";
            }
            catch (Exception ex)
            {
                return $"Error generating preview: {ex.Message}";
            }
        }

        public void ApplyTriggerFix(Guid workflowId, string rawClientData, string triggerKey, string selectColumns, string filterRows)
        {
            if (workflowId == Guid.Empty) throw new ArgumentException("Invalid workflow ID.");
            if (string.IsNullOrWhiteSpace(rawClientData)) throw new ArgumentException("Flow definition clientdata is empty.");

            var root = JObject.Parse(rawClientData);
            var definition = root["properties"]?["definition"] ?? root["definition"];
            var triggers = definition?["triggers"] as JObject;
            if (triggers == null) throw new InvalidOperationException("Could not find 'triggers' in flow definition.");

            var trigger = (string.IsNullOrEmpty(triggerKey) ? triggers.Properties().FirstOrDefault()?.Value : triggers[triggerKey]) as JObject;
            if (trigger == null) throw new InvalidOperationException($"Trigger '{triggerKey}' not found in flow definition.");

            var parameters = trigger["inputs"]?["parameters"] as JObject;
            if (parameters == null)
            {
                parameters = new JObject();
                if (trigger["inputs"] == null) trigger["inputs"] = new JObject();
                trigger["inputs"]!["parameters"] = parameters;
            }

            if (!string.IsNullOrWhiteSpace(selectColumns))
            {
                parameters["columnNames"] = selectColumns.Trim();
            }

            if (!string.IsNullOrWhiteSpace(filterRows))
            {
                parameters["filterQuery"] = filterRows.Trim();
            }

            string updatedClientData = root.ToString(Formatting.None);

            var updateEntity = new Entity("workflow", workflowId);
            updateEntity["clientdata"] = updatedClientData;

            _service.Update(updateEntity);
        }
    }
}
