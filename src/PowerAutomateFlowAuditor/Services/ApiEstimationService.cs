using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using PowerAutomateFlowAuditor.Models;

namespace PowerAutomateFlowAuditor.Services
{
    public class ApiEstimationService
    {
        private readonly IOrganizationService _service;
        private readonly ConcurrentDictionary<string, long> _entity24hCountCache = new ConcurrentDictionary<string, long>(StringComparer.OrdinalIgnoreCase);

        public ApiEstimationService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        /// <summary>
        /// Populates Dynamic 24-hour projected API request usage for flows
        /// </summary>
        public void CalculateDynamicEstimates(IEnumerable<FlowRiskItem> flows, Action<string>? progressCallback = null)
        {
            var cutoff = DateTime.UtcNow.AddHours(-24);

            foreach (var flow in flows)
            {
                if (string.IsNullOrWhiteSpace(flow.TriggerEntity))
                {
                    continue;
                }

                try
                {
                    progressCallback?.Invoke($"Estimating 24h activity for '{flow.TriggerEntity}' ({flow.FlowName})...");
                    long entityMutations = Get24hEntityMutations(flow.TriggerEntity, flow.TriggerEvent, cutoff);
                    flow.Entity24hMutations = entityMutations;

                    // Calculate estimated executions
                    double triggerFactor = 1.0;

                    // If Select Columns is empty and event is Update, every single record edit triggers the flow
                    if (flow.TriggerEvent.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (string.IsNullOrWhiteSpace(flow.SelectColumns))
                        {
                            triggerFactor = 1.0; // 100% of all modifications trigger
                        }
                        else
                        {
                            // Filtered down to specific columns (approx 15% of all general modifications)
                            var colCount = flow.SelectColumns.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Length;
                            triggerFactor = Math.Min(0.5, Math.Max(0.05, colCount * 0.05));
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(flow.FilterRows))
                    {
                        // Filter rows further reduces executions by approx 50%
                        triggerFactor *= 0.5;
                    }

                    long estimatedRuns = (long)Math.Ceiling(entityMutations * triggerFactor);

                    // Each flow run consumes: 1 trigger action + (Dataverse actions) + (other actions)
                    // Actions inside Foreach loop are estimated as 5 iterations on average
                    long actionsPerRun = 1 + flow.DataverseActionsCount + (flow.LoopsCount * 5);
                    flow.EstimatedDaily24hRequests = estimatedRuns * actionsPerRun;
                }
                catch
                {
                    // If table count fails or permissions are restricted, fallback gracefully
                    flow.Entity24hMutations = null;
                    flow.EstimatedDaily24hRequests = null;
                }
            }
        }

        private long Get24hEntityMutations(string entityLogicalName, string triggerEvent, DateTime cutoff)
        {
            if (_entity24hCountCache.TryGetValue(entityLogicalName, out long cachedCount))
            {
                return cachedCount;
            }

            try
            {
                string dateAttribute = triggerEvent.Equals("Create", StringComparison.OrdinalIgnoreCase) ? "createdon" : "modifiedon";

                var query = new QueryExpression(entityLogicalName)
                {
                    ColumnSet = new ColumnSet(false),
                    PageInfo = new PagingInfo
                    {
                        Count = 5000,
                        PageNumber = 1,
                        ReturnTotalRecordCount = true
                    },
                    Criteria = new FilterExpression
                    {
                        Conditions =
                        {
                            new ConditionExpression(dateAttribute, ConditionOperator.GreaterEqual, cutoff)
                        }
                    }
                };

                var response = _service.RetrieveMultiple(query);
                long count = response.TotalRecordCount > 0 ? response.TotalRecordCount : response.Entities.Count;

                _entity24hCountCache[entityLogicalName] = count;
                return count;
            }
            catch
            {
                // Fallback default sample for system entities that don't allow queries
                long fallback = 100;
                _entity24hCountCache[entityLogicalName] = fallback;
                return fallback;
            }
        }
    }
}
