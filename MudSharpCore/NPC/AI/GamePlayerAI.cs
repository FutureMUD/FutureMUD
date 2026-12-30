#nullable enable

using MudSharp.Commands.Modules;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.NPC.AI;

public sealed class GamePlayerAI : ArtificialIntelligenceBase, IGamePlayerAI
{
	public GamePlayerProfile Profile { get; private set; } = new();

	public GamePlayerAI(Models.ArtificialIntelligence row, IFuturemud world) : base(row, world)
	{
		Profile = GamePlayerProfile.FromXml(XElement.Parse(row.Definition));
	}

	private GamePlayerAI() { }
	private GamePlayerAI(IFuturemud world, string name) : base(world, name, "GamePlayer") => DatabaseInitialise();
	protected override string SaveToXml() => Profile.ToXml().ToString();

	public static void RegisterLoader()
	{
		RegisterAIType("GamePlayer", (row, world) => new GamePlayerAI(row, world));
		RegisterAIBuilderInformation("gameplayer", (world, name) => new GamePlayerAI(world, name), new GamePlayerAI().HelpText);
	}

	internal static GamePlayerAI? Active(ICharacter actor) =>
		actor is INPC npc && !actor.IsPlayerCharacter && actor.CharacterController is NPCController &&
		actor.Combat is null && actor.Movement is null && actor.State.IsAble() && actor.Location is not null &&
		!actor.EffectsOfType<IPauseAIEffect>().Any() && !actor.EffectsOfType<PerformanceClaimEffect>().Any() &&
		!actor.Effects.Any(x => x.IsBlockingEffect("general"))
			? npc.AIs.OfType<GamePlayerAI>().FirstOrDefault()
			: null;

	internal bool Accepts(ICharacter npc, ICharacter opponent, PracticeGame game) =>
		Active(npc) == this && Profile.Allows(game.Definition) && opponent.IsPlayerCharacter &&
		!CardSession.NpcAvoids(npc, opponent, Profile) &&
		npc.ColocatedWith(opponent) && opponent.State.IsAble() && npc.CanSee(opponent) &&
		(game.Stake is null || Profile.WillWager(game.Stake.Currency, game.Stake.Unit, game.Stake.Illicit)) &&
		(Profile.WillPlay == 0 || Gameworld.FutureProgs.Get(Profile.WillPlay)?.ExecuteBool(npc, opponent,
			game.Rules.Title, game.Stake?.Unit ?? 0m) == true);

	internal void React(ICharacter npc, ICharacter other, string action)
	{
		if (Profile.Reaction != 0)
		{
			Gameworld.FutureProgs.Get(Profile.Reaction)?.Execute(npc, other, action);
		}
	}

	// Invitations are local. The table's existing second heartbeat handles active turns.
	public override bool HandlesEvent(params EventType[] types) =>
		types.Contains(EventType.CharacterEnterRoomFinishWitness) || types.Contains(EventType.NPCOnGameLoadFinished) ||
		types.Contains(EventType.MinuteTick);

	public override bool HandleEvent(EventType type, params dynamic[] arguments)
	{
		// A traveller, an incapacitated player or an NPC with full hands can miss the original payout.
		// Retry by character identity even if staff have since set this AI to practice only.
		if (type is EventType.NPCOnGameLoadFinished or EventType.MinuteTick &&
		    arguments[0] is ICharacter payee && Active(payee) == this)
		{
			foreach (var claim in GameLedger.Outstanding(payee).Where(x => x.Award > 0))
			{
				GameLedger.Collect(payee, claim);
			}
		}

		if (type == EventType.CharacterEnterRoomFinishWitness && Profile.Invite &&
		    arguments[0] is ICharacter { IsPlayerCharacter: true } entrant && arguments[3] is ICharacter npc &&
		    Active(npc) == this && Random.Shared.Next(100) < Profile.Sociability)
		{
			CardCommand.InviteNewcomer(npc, entrant, this);
		}

		return false;
	}

	protected override string TypeHelpText => @"	#3ability|aggression|caution|deception|sociability <0-100>#0
	#3teach#0 and #3invite#0 toggle guidance and offers to arriving players
	#3illicit#0 toggles accepting private unlicensed wagers as an invited guest
	#3report never|afterloss|always#0 sets whether to tell a nearby officer after an unlicensed game
	#3delay <1-15>#0 sets the usual thinking time in seconds
	#3patience <30-3600>#0 and #3rounds <1-100>#0 limit idle seconds and consecutive hands
	#3surface <item ID|0>#0 selects the table for challenges, or zero for any
	#3games <rules IDs|all>#0 sets the games understood, favourite first
	#3will <prog|none>#0 tests (NPC, player, game name, stake per counter) -> boolean
	#3reaction <prog|none>#0 calls (NPC, player, public action) -> void
	#3purse <currency> <unit cap> <loss limit> <keep> <minutes>#0 uses base units and a rolling loss window
	#3tricks none|glimpse|mark|switch|favour ...#0 sets preferred tricks in order
	#3trickchance|risk|focus|suspicion|challenge|refusal <0-100>#0 sets conduct and reactions
	#3memory <1-1440>#0 sets how many real minutes a concern is remembered
	#3purse none#0 permits only practice. The NPC must hold its own real coins.";

	public override string Show(ICharacter actor)
	{
		var p = Profile;
		string N(decimal value) => value.ToString("G", actor).ColourValue();
		var output = new StringBuilder($"Game player #{N(Id)} - {Name.ColourName()}\n");
		output.AppendLine($"Ability {N(p.Ability)}, aggression {N(p.Aggression)}, caution {N(p.Caution)}, deception {N(p.Deception)}, sociability {N(p.Sociability)}");
		output.AppendLine($"Teach {p.Teach.ToColouredString()}, invite {p.Invite.ToColouredString()}, table {N(p.Surface)}");
		output.AppendLine($"Unlicensed guest {p.Illicit.ToColouredString()}, reporting {p.Report.DescribeEnum().ColourName()}");
		output.AppendLine($"Delay {TimeSpan.FromSeconds(p.Delay).Describe(actor)}, patience {TimeSpan.FromSeconds(p.Patience).Describe(actor)}, hands {N(p.Rounds)}");
		output.AppendLine($"Games {(p.Games.Length == 0 ? "all" : p.Games.Select(x => N(x)).ListToString())}, willingness prog {N(p.WillPlay)}, reaction prog {N(p.Reaction)}");
		output.AppendLine($"Tricks {(p.PreferredTricks.Length == 0 ? "none" : p.PreferredTricks.Select(x => x.DescribeEnum()).ListToString())}, chance {N(p.TrickChance)}, risk {N(p.Risk)}");
		output.AppendLine($"Focus {N(p.FocusChance)}, suspicion {N(p.Suspicion)}, challenge {N(p.ChallengeChance)}, refusal {N(p.RefusalChance)}, memory {TimeSpan.FromMinutes(p.MemoryMinutes).Describe(actor)}");
		output.Append(p.Currency == 0 ? "Practice only." :
			$"Currency #{N(p.Currency)}, unit cap {N(p.UnitLimit)}, keep {N(p.Keep)}, loss limit {N(p.LossLimit)} per {TimeSpan.FromMinutes(p.PeriodMinutes).Describe(actor)} (base units).");
		return output.ToString();
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var verb = command.PopForSwitch();
		var p = Profile;
		bool Invalid()
		{
			actor.OutputHandler.Send($"Check the value and range.\n{TypeHelpText.SubstituteANSIColour()}");
			return false;
		}

		switch (verb)
		{
			case "teach": p = p with { Teach = !p.Teach }; break;
			case "invite": p = p with { Invite = !p.Invite }; break;
			case "illicit": p = p with { Illicit = !p.Illicit }; break;
			case "report":
				if (!Enum.TryParse<GamingReportPolicy>(command.PopSpeech(), true, out var report) ||
				    !Enum.IsDefined(report)) return Invalid();
				p = p with { Report = report };
				break;
			case "surface":
				if (!long.TryParse(command.PopSpeech(), out var table) || table != 0 &&
				    Gameworld.Items.Get(table)?.IsItemType<ITable>() != true)
				{
					return Invalid();
				}

				p = p with { Surface = table };
				break;
			case "games":
				if (command.IsFinished) return Invalid();
				var ids = new List<long>();
				if (command.PeekSpeech().EqualTo("all"))
				{
					command.PopSpeech();
				}
				else
				{
					while (!command.IsFinished)
					{
						if (!long.TryParse(command.PopSpeech(), out var id) ||
						    !Gameworld.ItemComponentProtos.OfType<ITableGameRulesPrototype>().Any(g => g.Id == id))
						{
							return Invalid();
						}

						ids.Add(id);
					}
				}

				p = p with { Games = ids.ToArray() };
				break;
			case "will":
			case "reaction":
				var will = verb == "will";
				var key = command.SafeRemainingArgument;
				var progId = 0L;
				if (!key.EqualTo("none"))
				{
					var parameters = new List<ProgVariableTypes>
					{
						ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Text
					};
					if (will) parameters.Add(ProgVariableTypes.Number);
					var prog = new ProgLookupFromBuilderInput(actor, key,
						will ? ProgVariableTypes.Boolean : ProgVariableTypes.Void, parameters).LookupProg();
					if (prog is null) return false;
					progId = prog.Id;
				}

				p = will ? p with { WillPlay = progId } : p with { Reaction = progId };
				command = new StringStack("");
				break;
			case "tricks":
				if (command.IsFinished) return Invalid();
				var tricks = new List<GameTrick>();
				if (command.PeekSpeech().EqualTo("none"))
				{
					command.PopSpeech();
				}
				else
				{
					while (!command.IsFinished)
					{
						if (!Enum.TryParse<GameTrick>(command.PopSpeech(), true, out var trick) ||
						    !GamePlayerProfile.SupportedTrick(trick)) return Invalid();
						tricks.Add(trick);
					}
				}

				p = p with { PreferredTricks = tricks.ToArray() };
				break;
			case "trickchance": case "risk": case "focus": case "suspicion":
			case "challenge": case "refusal": case "memory":
				if (!int.TryParse(command.PopSpeech(), out var conduct)) return Invalid();
				p = verb switch
				{
					"trickchance" => p with { TrickChance = conduct },
					"risk" => p with { Risk = conduct },
					"focus" => p with { FocusChance = conduct },
					"suspicion" => p with { Suspicion = conduct },
					"challenge" => p with { ChallengeChance = conduct },
					"refusal" => p with { RefusalChance = conduct },
					_ => p with { MemoryMinutes = conduct }
				};
				break;
			case "purse":
				var name = command.PopSpeech();
				if (name.EqualTo("none"))
				{
					p = p with { Currency = 0, UnitLimit = 0, LossLimit = 0, Keep = 0 };
					break;
				}

				if (Gameworld.Currencies.GetByIdOrName(name) is not { } currency ||
				    !decimal.TryParse(command.PopSpeech(), actor, out var unit) || unit <= 0 ||
				    !decimal.TryParse(command.PopSpeech(), actor, out var loss) || loss < unit ||
				    !decimal.TryParse(command.PopSpeech(), actor, out var keep) ||
				    !int.TryParse(command.PopSpeech(), out var minutes))
				{
					return Invalid();
				}

				p = p with { Currency = currency.Id, UnitLimit = unit, LossLimit = loss, Keep = keep, PeriodMinutes = minutes };
				break;
			case "ability": case "aggression": case "caution": case "deception": case "sociability":
			case "patience": case "rounds": case "delay":
				if (!int.TryParse(command.PopSpeech(), out var value)) return Invalid();
				p = verb switch
				{
					"ability" => p with { Ability = value },
					"aggression" => p with { Aggression = value },
					"caution" => p with { Caution = value },
					"deception" => p with { Deception = value },
					"sociability" => p with { Sociability = value },
					"patience" => p with { Patience = value },
					"rounds" => p with { Rounds = value },
					_ => p with { Delay = value }
				};
				break;
			default: return base.BuildingCommand(actor, command.GetUndo());
		}

		if (!command.IsFinished || !p.Valid) return Invalid();
		Profile = p;
		Changed = true;
		actor.OutputHandler.Send(Show(actor));
		return true;
	}
}
