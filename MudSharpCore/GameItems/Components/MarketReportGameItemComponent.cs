#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using MudSharp.Communication;
using MudSharp.Communication.Language;
using MudSharp.Economy;
using MudSharp.Economy.Appraisal;
using MudSharp.Framework.Save;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

/// <summary>A report carries an immutable survey and a single ordinary, comprehensible writing.</summary>
public sealed class MarketReportGameItemComponent : GameItemComponent, IReadable
{
	private MarketReportGameItemComponentProto _prototype;
	private IWriting? _writing;
	private MarketSurvey? _survey;
	public override IGameItemComponentProto Prototype => _prototype;
	public override InitialisationPhase InitialisationPhase => InitialisationPhase.AfterFirstDatabaseHit;
	internal MarketSurvey? Survey => _survey;
	internal IWriting? Writing => _writing;

	internal bool ReadReport(ICharacter reader, IWriting writing) =>
		_survey is { } survey && ReferenceEquals(_writing, writing) &&
		MarketKnowledge.ReadReport(reader, survey);

	public MarketReportGameItemComponent(MarketReportGameItemComponentProto proto, IGameItem parent, bool temporary = false)
		: base(parent, proto, temporary) => _prototype = proto;

	public MarketReportGameItemComponent(MudSharp.Models.GameItemComponent component,
		MarketReportGameItemComponentProto proto, IGameItem parent) : base(component, parent)
	{
		_prototype = proto;
		_noSave = true;
		var root = XElement.Parse(component.Definition);
		if (long.TryParse((string?)root.Element("Writing"), out var writingId) && writingId > 0 &&
		    Gameworld.Writings.Get(writingId) is { } writing)
		{
			_writing = writing;
			// A damaged survey is still an ordinary readable document.
			if (MarketSurvey.TryParse(root.Element("Survey"), out var survey))
			{
				_survey = survey;
			}
		}
		_noSave = false;
	}

	private MarketReportGameItemComponent(MarketReportGameItemComponent rhs, IGameItem parent, bool temporary)
		: base(rhs, parent, temporary)
	{
		_prototype = rhs._prototype;
		_survey = rhs._survey;
		if (rhs._writing is not { } writing) return;
		_writing = temporary ? writing : writing.Copy();
		if (!temporary) Gameworld.Add(_writing);
	}

	protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto) =>
		_prototype = (MarketReportGameItemComponentProto)newProto;

	public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false) =>
		new MarketReportGameItemComponent(this, newParent, temporary);

	public IEnumerable<IWriting> Writings => _writing is null ? [] : [_writing];
	public IEnumerable<IDrawing> Drawings => [];
	public IEnumerable<ICanBeRead> Readables => Writings;

	public override bool DescriptionDecorator(DescriptionType type) =>
		type is DescriptionType.Short or DescriptionType.Full;

	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags)
	{
		if (_survey is not { } stamp || Gameworld.Markets.Get(stamp.MarketId) is not { } market)
		{
			return description;
		}

		if (type == DescriptionType.Short)
		{
			return $"{description} for {market.Name}";
		}

		var date = MarketClock.SurveyDate(stamp, Gameworld.Calendars.Get(stamp.CalendarId), Gameworld.Clocks.Get(stamp.ClockId));
		return $"{description}\nThe cover reads \"{market.Name} — {date ?? "date illegible"} — {stamp.Stage.DescribeEnum(true)} survey\".";
	}

	/// <summary>Idempotent completion. An incomplete report has no readable survey.</summary>
	internal bool Stamp(MarketSurvey survey, IWriting writing)
	{
		if (!survey.IsValid) return false;
		if (_survey.HasValue || _writing is not null)
			return _survey == survey && _writing?.Id == writing.Id;
		_survey = survey;
		_writing = writing;
		Gameworld.Add(writing);
		Changed = true;
		return true;
	}

	protected override string SaveToXml() => new XElement("Definition",
		_survey?.ToXml(), _writing is null ? null : new XElement("Writing", _writing.Id)).ToString();
}
