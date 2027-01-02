#nullable enable

using System.Text.Json;
using MudSharp.FutureProg;

namespace MudSharp.Framework;

internal sealed class RecognitionRule : IRecognitionRule
{
	private sealed record Definition(long? Knowledge = null, long? Prog = null,
		string? Short = null, string? Long = null, string? Full = null,
		long[]? Add = null, long[]? Remove = null);

	private readonly IFuturemud _world;
	private readonly Definition _data;
	private readonly string? _invalid;
	private bool _evaluating;

	private RecognitionRule(IFuturemud world, Definition data, string? invalid = null)
	{
		_world = world;
		_data = data;
		_invalid = invalid;
	}

	public string? Short => _data.Short;
	public string? Long => _data.Long;
	public string? Full => _data.Full;
	public IReadOnlyList<ITag> AddedTags => Resolve(_data.Add);
	public IReadOnlyList<ITag> RemovedTags => Resolve(_data.Remove);
	private ITag[] Resolve(long[]? ids) => ids is null ? [] : ids.Select(id => _world.Tags.Get(id)).OfType<ITag>().ToArray();

	public static RecognitionRule? Load(IFuturemud world, string? json)
	{
		if (string.IsNullOrEmpty(json)) return null;
		try
		{
			if (JsonSerializer.Deserialize<Definition>(json) is { } data)
			{
				return new RecognitionRule(world, data);
			}
		}
		catch (JsonException)
		{
			// Keep the original payload on unrelated saves and retain protected lookup behaviour.
		}

		return new RecognitionRule(world, new Definition(), json);
	}

	public string Save() => _invalid ?? JsonSerializer.Serialize(_data);

	private static bool Valid(IFutureProg? prog) => prog is { AcceptsAnyParameters: false,
		StaticType: FutureProgStaticType.NotStatic } && prog.ReturnType == ProgVariableTypes.Boolean &&
		string.IsNullOrEmpty(prog.CompileError) && prog.Parameters.SequenceEqual([ProgVariableTypes.Character]);

	private bool ReferencesValid() =>
		(_data.Knowledge.HasValue || _data.Prog.HasValue) &&
		(_data.Knowledge is not long knowledge || _world.Knowledges.Get(knowledge) is not null) &&
		(_data.Prog is not long prog || Valid(_world.FutureProgs.Get(prog))) &&
		(_data.Add?.All(id => _world.Tags.Get(id) is not null) ?? true) &&
		(_data.Remove?.All(id => _world.Tags.Get(id) is not null) ?? true);

	public bool Recognises(IPerceiver? viewer)
	{
		if (viewer.RecognitionObserver() is not { } actor || _evaluating || !ReferencesValid()) return false;
		if (_data.Knowledge is long id && !actor.Knowledges.Any(x => x.Id == id)) return false;
		if (_data.Prog is not long prog) return true;

		try
		{
			_evaluating = true;
			return _world.FutureProgs.Get(prog)?.Execute<bool?>(actor) == true;
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			_evaluating = false;
		}
	}

	public string Show(ICharacter actor)
	{
		string Reference(long id, string? name) =>
			$"{(string.IsNullOrWhiteSpace(name) ? "Missing".ColourError() : name.ColourName())} (#{id.ToString("N0", actor)})";
		string Tags(long[]? ids) => ids is { Length: > 0 }
			? ids.Select(id => Reference(id, _world.Tags.Get(id)?.FullName)).ListToString()
			: "none";

		var knowledge = _data.Knowledge is long k ? Reference(k, _world.Knowledges.Get(k)?.Name) : "none";
		var prog = _data.Prog is long p ? Reference(p, _world.FutureProgs.Get(p)?.FunctionName) : "none";
		var status = _invalid is not null ? "invalid saved data, ordinary view only".ColourError() :
			ReferencesValid() ? "active".ColourValue() : "invalid or missing reference, ordinary view only".ColourError();
		return $"Recognition ({status})\n  Knowledge {knowledge}\n  Prog {prog}\n" +
			$"  Short {Short ?? "-"}\n  Long {Long ?? "-"}\n  Full {Full ?? "-"}\n" +
			$"  Craft tags added {Tags(_data.Add)}, removed {Tags(_data.Remove)}";
	}

	public const string Help = @"#3recognition knowledge|prog <id/name|clear>#0 - require effective knowledge and/or a non-static boolean(character) prog
	#3recognition short|long|full <text|clear>#0 - recognised text (materials use short, liquids also long)
	#3recognition add|remove <tag|clear>#0 - toggle a recognised craft input tag or clear that list
	#3recognition clear#0 - remove recognition";

	public static bool Edit(ICharacter actor, StringStack command, RecognitionRule? current,
		Action<RecognitionRule?> apply, bool item, bool liquid = false)
	{
		var world = actor.Gameworld;
		var data = current?._data ?? new Definition();
		var option = command.PopForSwitch();
		var value = command.SafeRemainingArgument;
		bool Error(string message)
		{
			actor.OutputHandler.Send(message.ColourError());
			return false;
		}

		if (option == "clear" && command.IsFinished)
		{
			apply(null);
			actor.OutputHandler.Send("Recognition removed.");
			return true;
		}

		if (string.IsNullOrWhiteSpace(value))
		{
			actor.OutputHandler.Send(Help.SubstituteANSIColour());
			return false;
		}

		var clear = value.EqualTo("clear");
		switch (option)
		{
			case "knowledge":
				var knowledge = clear ? null : world.Knowledges.GetByIdOrName(value);
				if (!clear && knowledge is null) return Error("No such knowledge.");
				data = data with { Knowledge = knowledge?.Id };
				break;
			case "prog":
				var prog = clear ? null : world.FutureProgs.GetByIdOrName(value);
				if (!clear && !Valid(prog)) return Error("Use a compiled, non-static boolean prog taking one character.");
				data = data with { Prog = prog?.Id };
				break;
			case "short":
				data = data with { Short = clear ? null : value };
				break;
			case "long" when item || liquid:
				data = data with { Long = clear ? null : value };
				break;
			case "full" when item:
				data = data with { Full = clear ? null : value };
				break;
			case "add":
			case "remove":
				if (clear)
				{
					data = option == "add" ? data with { Add = null } : data with { Remove = null };
					break;
				}

				var tags = world.Tags.FindMatchingTags(value);
				if (tags.Count != 1) return Error("Specify one unambiguous tag.");
				var add = (data.Add ?? []).ToHashSet();
				var remove = (data.Remove ?? []).ToHashSet();
				var selected = option == "add" ? add : remove;
				var id = tags[0].Id;
				(option == "add" ? remove : add).Remove(id);
				if (!selected.Add(id)) selected.Remove(id);
				data = data with { Add = add.ToArray(), Remove = remove.ToArray() };
				break;
			default:
				actor.OutputHandler.Send(Help.SubstituteANSIColour());
				return false;
		}

		if (data.Knowledge is null && data.Prog is null)
		{
			return Error("Set a knowledge or prog first. Use recognition clear to remove the rule.");
		}

		var updated = new RecognitionRule(world, data);
		if (Encoding.UTF8.GetByteCount(updated.Save()) > 65535) return Error("The recognition text is too long.");
		apply(updated);
		actor.OutputHandler.Send(updated.Show(actor));
		return true;
	}
}
