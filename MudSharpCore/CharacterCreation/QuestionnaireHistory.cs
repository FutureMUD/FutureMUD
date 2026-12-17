#nullable enable
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Events;
using MudSharp.Models;

namespace MudSharp.CharacterCreation;

internal static class QuestionnaireHistory
{
	private static readonly ConditionalWeakTable<ICharacter, List<ChargenQuestionResponse>> Cache = new();

	internal static IReadOnlyList<ChargenQuestionResponse> Read(ICharacter actor)
	{
		return Cache.GetValue(actor, character =>
		{
			var id = CharacterInstanceIdentityComparer.IdentityId(character);
			if (id <= 0) return [];
			using (new FMDB())
			{
				var json = FMDB.Context.CharacterQuestionnaireHistories.AsNoTracking()
					.Where(x => x.CharacterId == id).Select(x => x.Responses).SingleOrDefault();
				return json == null ? [] : QuestionnaireStore.Read<List<ChargenQuestionResponse>>(json);
			}
		});
	}

	// Called in the existing approval unit of work. Journal rows, history and the
	// approved status are flushed together, before invoking arbitrary callbacks.
	internal static void Record(Chargen application, ICharacter actor, DateTime utc)
	{
		var answers = application.Progress.Responses;
		if (answers.Count == 0) return;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		FMDB.Context.CharacterQuestionnaireHistories.Add(new CharacterQuestionnaireHistory
		{
			ApplicationId = application.Id, CharacterId = id,
			Responses = JsonSerializer.Serialize(answers), Delivery = "{}"
		});
		foreach (var entries in answers.Where(x => x.Journal).GroupBy(x => (x.QuestionnaireId, x.Consolidate ? 0 : x.QuestionId)))
		{
			var first = entries.First();
			var title = string.IsNullOrWhiteSpace(first.JournalTitle) ? first.Questionnaire : first.JournalTitle;
			FMDB.Context.AccountNotes.Add(new AccountNote
			{
				CharacterId = id, AccountId = actor.Account.Id, AuthorId = actor.Account.Id, TimeStamp = utc,
				IsJournalEntry = true, Subject = title,
				InGameTimeStamp = (actor.Location ?? actor.Gameworld.Rooms.First()).DateTime().GetDateTimeString(),
				Text = string.Join("\n\n", entries.Select(x =>
					$"{x.Prompt.SubstituteANSIColour()}\n\n{x.Describe(actor, true)}" +
					(x.FollowUp.Length == 0 ? "" : $"\n\n{x.FollowUp.SubstituteANSIColour()}")))
			});
		}
		Cache.Remove(actor);
		Cache.Add(actor, answers.ToList());
	}

	internal static void Deliver(ICharacter actor, bool entering)
	{
		if (!actor.IsPrimaryInstance) return;
		using (new FMDB())
		{
			var row = FMDB.Context.CharacterQuestionnaireHistories.Find(CharacterInstanceIdentityComparer.IdentityId(actor));
			if (row == null) return;
			var ledger = QuestionnaireStore.Read<Dictionary<string, string>>(row.Delivery);
			var responses = Read(actor);
			var world = actor.Gameworld;

			void Mark(string key, string state)
			{
				ledger[key] = state;
				row.Delivery = JsonSerializer.Serialize(ledger);
				FMDB.Context.SaveChanges();
			}

			bool Attempt(string key, Func<bool> action)
			{
				if (ledger.TryGetValue(key, out var prior)) return prior == "complete";
				// External actions cannot be retried safely after an interruption.
				Mark(key, "started");
				try
				{
					if (action())
					{
						world.SaveManager.Flush();
						Mark(key, "complete");
						return true;
					}
				}
				catch (Exception ex)
				{
					world.SystemMessage($"Character #{row.CharacterId} questionnaire action {key} failed ({ex.GetType().Name}).");
				}
				Mark(key, "check");
				world.SystemMessage($"Check questionnaire action {key} on character #{row.CharacterId} before correcting manually.");
				return false;
			}

			// The character and history can commit immediately before an interruption.
			// At login, finish only work that was never started. A failed or uncertain
			// callback still blocks later callbacks, independently of physical grants.
			void ApplyCreationEffects()
			{
				var registers = responses.SelectMany(x => x.Benefits)
					.Where(x => x.Type == ChargenBenefitType.Register && !x.Temporary)
					.GroupBy(x => x.Register, StringComparer.OrdinalIgnoreCase);
				foreach (var group in registers)
				{
					if (!Attempt("register/" + group.Key, () => world.VariableRegister.SetValue(actor, group.Key,
						ChargenBenefitResolver.RegisterValue(world.VariableRegister, group.Key, group)))) return;
				}
				foreach (var response in responses)
				foreach (var (program, index) in response.Programs.Select((x, i) => (x, i)))
				{
					if (!Attempt($"question/{response.QuestionId}/prog/{index}/{program.Id}", () =>
						world.FutureProgs.Get(program.Id) is { } prog && program.Matches(prog) &&
						prog.ExecuteWithStatus(out _, actor))) return;
				}
			}

			ApplyCreationEffects();
			if (!entering) return;

			foreach (var response in responses)
			foreach (var (benefit, i) in response.Benefits.Select((x, i) => (x, i)))
			{
				var key = $"question/{response.QuestionId}/grant/{i}";
				if (benefit.Type == ChargenBenefitType.Outfit)
				{
					Attempt(key, () => world.OutfitTemplates.Get(benefit.Target)?.Materialise(actor, null, null) != null);
				}
				if (benefit.Type != ChargenBenefitType.Item) continue;
				Attempt(key, () =>
				{
					var proto = world.ItemProtos.Get(benefit.Target);
					if (proto == null) return false;
					var items = proto.CreateNew(actor, null!, (int)benefit.Amount, "").ToList();
					foreach (var item in items)
					{
						item.SetOwner(actor);
						world.Add(item);
						item.HandleEvent(EventType.ItemFinishedLoading, item);
						item.Login();
						if (actor.Body.CanGet(item, 0)) actor.Body.Get(item, silent: true);
						else
						{
							item.RoomLayer = actor.RoomLayer;
							actor.Location.Insert(item);
							actor.OutputHandler.Send($"You have no room for {item.HowSeen(actor)}. It has been placed at your feet.");
						}
					}
					return items.Count > 0;
				});
			}
		}
	}
}
