using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;

#nullable enable

namespace MudSharp.Economy.Employment;

public sealed partial class EmploymentPersistenceStore
{
	// A logged-out worker's gear may exist only in the database, including inside a pack.
	internal bool HasStoredCustody(RegisteredEquipment entry)
	{
		var found = false;
		WithContext(context =>
		{
			var visited = new HashSet<long>();
			var id = entry.ItemId;
			while (visited.Add(id))
			{
				var row = context.GameItems.AsNoTracking().Where(x => x.Id == id)
					.Select(x => new { x.ContainerId, Carried = x.BodiesGameItems.Any(placement =>
						context.Characters.Any(c => c.Id == entry.CustodianId && c.BodyId == placement.BodyId)) })
					.SingleOrDefault();
				if (row is null) break;
				if (row.Carried)
				{
					found = true;
					break;
				}

				if (row.ContainerId is not { } container) break;
				id = container;
			}
		});

		return found;
	}

	private void LoadEquipment(FuturemudDatabaseContext context, EmploymentEquipmentRegister register)
	{
		foreach (var row in context.EmploymentEquipmentRequirements.AsNoTracking()
		                           .Where(x => x.EmploymentHostStateId == StateId))
		{
			var rule = JsonSerializer.Deserialize<EquipmentRequirement>(row.ConfigurationJson);
			if (rule?.Key != row.RuleKey || rule is null || !EmploymentEquipmentRegister.Valid(rule))
			{
				throw new InvalidDataException($"Invalid equipment requirement {row.RuleKey} on employment host #{StateId}.");
			}

			register.Load(rule);
		}

		if (register.Requirements.Count == 0)
		{
			return;
		}

		foreach (var row in context.EmploymentEquipmentItems.AsNoTracking()
		                           .Where(x => x.EmploymentHostStateId == StateId))
		{
			var item = JsonSerializer.Deserialize<RegisteredEquipment>(row.InspectionJson);
			if (item is null || item.ItemId != row.GameItemId || item.Key != row.RuleKey ||
			    register.Requirement(row.RuleKey) is null)
			{
				throw new InvalidDataException($"Invalid equipment record for item #{row.GameItemId}.");
			}

			register.Load(item);
		}
	}

	internal void StoreRequirement(EquipmentRequirement rule, bool remove)
	{
		WithContext(context =>
		{
			var row = context.EmploymentEquipmentRequirements.Find(StateId, rule.Key);
			if (remove)
			{
				if (row is not null)
				{
					context.EmploymentEquipmentRequirements.Remove(row);
				}
			}
			else
			{
				row ??= context.EmploymentEquipmentRequirements.Add(new EmploymentEquipmentRequirement
				{
					EmploymentHostStateId = StateId,
					RuleKey = rule.Key
				}).Entity;
				row.ConfigurationJson = JsonSerializer.Serialize(rule);
			}

			Touch(context);
			context.SaveChanges();
		});
	}

	internal void StoreEquipment(RegisteredEquipment entry, bool remove)
	{
		WithContext(context =>
		{
			var row = context.EmploymentEquipmentItems.Find(entry.ItemId);
			if (row is not null && (row.EmploymentHostStateId != StateId || row.RuleKey != entry.Key))
			{
				throw new InvalidOperationException("This item already belongs to another equipment requirement.");
			}

			if (remove)
			{
				if (row is not null)
				{
					context.EmploymentEquipmentItems.Remove(row);
				}
			}
			else
			{
				row ??= context.EmploymentEquipmentItems.Add(new EmploymentEquipmentItem
				{
					EmploymentHostStateId = StateId,
					RuleKey = entry.Key,
					GameItemId = entry.ItemId
				}).Entity;
				row.InspectionJson = JsonSerializer.Serialize(entry);
			}

			Touch(context);
			context.SaveChanges();
		});
	}
}
