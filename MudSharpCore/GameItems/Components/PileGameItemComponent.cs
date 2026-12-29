using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.GameItems.Prototypes;

#nullable enable annotations

namespace MudSharp.GameItems.Components;

public class PileGameItemComponent : GameItemComponent, IContainer
{
	internal override Action CaptureCustodyRollback()
	{
		var contents = _contents.ToArray();
		return () =>
		{
			_contents.Clear();
			_contents.AddRange(contents);
		};
	}

    protected PileGameItemComponentProto _prototype;
    public override IGameItemComponentProto Prototype => _prototype;

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (PileGameItemComponentProto)newProto;
    }

    public override void Delete()
    {
        base.Delete();
        foreach (IGameItem item in Contents.ToList())
        {
            DeleteOwnedContainedChild(item);
            _contents.Remove(item);
        }
    }

    public override void Quit()
    {
        foreach (IGameItem item in Contents.ToArray())
        {
            if (ReferenceEquals(item.ContainedIn, Parent)) item.Quit();
        }
    }

    public override void Login()
    {
        foreach (IGameItem item in Contents.ToArray())
        {
            if (ReferenceEquals(item.ContainedIn, Parent)) item.Login();
        }
    }

    public override bool Take(IGameItem item)
    {
        if (Contents.Contains(item))
        {
            _contents.Remove(item);
            item.ContainedIn = null;
            Changed = true;
            CheckPileEmpty();
            return true;
        }

        return false;
    }

    public override double ComponentWeight => Contents.Sum(x => x.Weight);

    public override double ComponentBuoyancy(double fluidDensity)
    {
        return Contents.Sum(x => x.Buoyancy(fluidDensity));
    }

    public override bool SwapInPlace(IGameItem existingItem, IGameItem newItem)
    {
        if (_contents.Contains(existingItem))
        {
            _contents[_contents.IndexOf(existingItem)] = newItem;
            newItem.ContainedIn = Parent;
            Changed = true;
            existingItem.ContainedIn = null;
            return true;
        }

        return false;
    }

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        foreach (IGameItem item in Contents.ToList())
        {
            if (location != null)
            {
                InsertAtParentSpatialLocation(item, location);
                item.ContainedIn = null;
            }
            else
            {
                item.Delete();
            }
        }

        _contents.Clear();
        return false;
    }

    public override bool HandleEvent(EventType type, params dynamic[] arguments)
    {
        bool truth = false;
        foreach (IGameItem content in Contents)
        {
            truth = truth || content.HandleEvent(type, arguments);
        }

        return truth;
    }

    public override bool PreventsMerging(IGameItemComponent component)
    {
        return true;
    }

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type.In(DescriptionType.Short, DescriptionType.Full);
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
		if (Parent.AffectedBy<MorgueBelongings>())
		{
			return type == DescriptionType.Short
				? "a sealed bundle of personal effects"
				: "A numbered receipt is tied across the folds. The contents are under seal.";
		}

        switch (type)
        {
            case DescriptionType.Short:
                if (!Contents.Any())
                {
                    return "a bundle";
                }

                IEnumerable<string> things = Contents.Select(x => x.Name.ToLowerInvariant()).Distinct();
                List<(string Thing, int Count)> counts = things
                             .Select(
                                 x => (Thing: x, Count: Contents.Where(y => y.Name.EqualTo(x)).Sum(y => y.Quantity)))
                             .OrderByDescending(x => x.Count)
                             .ThenBy(x => x.Thing)
                             .ToList();
                string output = counts.Select(x => x.Count == 1 ? x.Thing.A_An_RespectPlurals() : x.Thing.Pluralise())
                                   .ListToString();
                return $"a bundle of {output}";
            // return $"a bundle of {counts.Select(x => _prototype.Decorator.Describe(x.Thing, x.Thing, x.Count).Strip_A_An()).ListToString()}";
            case DescriptionType.Full:
                return
                    $"This is a pile of items, bundled together. It contains:\n\n{Contents.Select(x => $"\t{x.HowSeen(voyeur)}").ListToCommaSeparatedValues("\n")}";
        }

        return base.Decorate(voyeur, name, description, type, colour, flags);
    }

    public override ISolid OverridenMaterial => Contents.First().Material;

    public override bool OverridesMaterial => Contents.Any();

    public override bool WarnBeforePurge => true;

    #region Constructors

    public PileGameItemComponent(PileGameItemComponentProto proto, IGameItem parent, bool temporary = false) : base(
        parent, proto, temporary)
    {
        _prototype = proto;
    }

    public PileGameItemComponent(MudSharp.Models.GameItemComponent component, PileGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public PileGameItemComponent(PileGameItemComponent rhs, IGameItem newParent, bool temporary = false) : base(rhs,
        newParent, temporary)
    {
        _prototype = rhs._prototype;
    }

    protected void LoadFromXml(XElement root)
    {
        foreach (var reference in root.Elements("Contained"))
        {
            if (RestoreOwnedChild(reference) is not { } item) continue;
            _contents.Add(item);
            item.Get(null);
            item.LoadTimeSetContainedIn(Parent);
        }
    }

    public override void FinaliseLoad()
    {
        foreach (IGameItem item in Contents.ToArray())
        {
            item.FinaliseLoadTimeTasks();
        }
    }

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new PileGameItemComponent(this, newParent, temporary);
    }

    #endregion

    #region Saving

    protected override string SaveToXml()
    {
        return new XElement("Definition", Contents.Select(x => new XElement("Contained", x.Id)),
                AmbiguousLegacyChildClaims("Contained"))
            .ToString();
    }

    #endregion

    #region IContainer Implementation

    private readonly List<IGameItem> _contents = new();
    public IEnumerable<IGameItem> Contents => _contents;

    public void SetContents(IEnumerable<IGameItem> items)
    {
        foreach (IGameItem item in items.Distinct())
        {
            item.ContainedIn?.Take(item);
            item.InInventoryOf?.Take(item);
            item.Location?.Extract(item);
            _contents.Add(item);
            item.ContainedIn = Parent;
        }

        Changed = true;
    }

    // An unissued bundle has no inventory or room to receive a last item.
    // Ordinary Take would collapse it, potentially dropping or deleting that item.
    internal void DissolveUnissuedBundle()
    {
        if (!ComponentItemTransfer.IsDetached(Parent))
        {
            throw new InvalidOperationException("Cannot dissolve a bundle that has already been placed.");
        }

        foreach (var item in _contents.ToList())
        {
            _contents.Remove(item);
            if (ReferenceEquals(item.ContainedIn, Parent))
            {
                item.ContainedIn = null;
            }
        }

        Parent.Delete();
    }

    public string ContentsPreposition => "in";
    public bool Transparent => true;

    public bool CanPut(IGameItem item)
    {
        if (item == Parent)
        {
            return false;
        }

        return true;
    }

    public void Put(ICharacter? putter, IGameItem item, bool allowMerge = true)
    {
        if (_contents.Contains(item))
        {
#if DEBUG
            throw new ApplicationException("Item duplication in container.");
#else
            return;
#endif
        }

        if (allowMerge)
        {
            IGameItem mergeTarget = _contents.FirstOrDefault(x => x.CanMerge(item));
            if (mergeTarget != null)
            {
                mergeTarget.Merge(item);
                item.Delete();
                return;
            }
        }

        _contents.Add(item);
        item.ContainedIn = Parent;
        Changed = true;
    }

    // Completion of one exact participant already detached by component unloading.
    // No ambient scope is cleared, and no public operation is authorized here.
    internal bool PutPreparedUnload(IGameItem item)
    {
        if (item is not GameItem native || !ComponentItemTransfer.IsDetached(item) ||
            Parent.Deleted || Parent.Destroyed || _contents.Contains(item)) return false;
        var committed = native.TrySetContainedIn(Parent,
            () => ComponentItemTransfer.IsDetached(item) && !Parent.Deleted && !Parent.Destroyed,
            () => { _contents.Add(item); Changed = true; });
        // A callback may move/delete this item without invoking the original container.
        if (item.Deleted || item.Destroyed || !ReferenceEquals(item.ContainedIn, Parent))
        {
            if (_contents.Remove(item)) Changed = true;
        }
        return committed;
    }

    public WhyCannotPutReason WhyCannotPut(IGameItem item)
    {
        return WhyCannotPutReason.CantPutContainerInItself;
    }

    public bool CanTake(ICharacter taker, IGameItem item, int quantity)
    {
        return _contents.Contains(item) && item.CanGet(quantity).AsBool();
    }

    public IGameItem Take(ICharacter taker, IGameItem item, int quantity)
    {
        Changed = true;
        if (quantity == 0 || item.DropsWhole(quantity))
        {
            _contents.Remove(item);
            item.ContainedIn = null;
            CheckPileEmpty();
            return item;
        }

        return item.Get(null, quantity);
    }

    private bool CheckPileEmpty()
    {
		// A final article in a receipted bundle remains in custody until separately released.
		if (Parent.AffectedBy<MorgueBelongings>() || Parent.AffectedBy<PrisonerBelongings>())
		{
			return false;
		}

        if (Parent is GameItem { NativeDeletionInProgress: true } || AmbiguousLegacyChildClaims("Contained").Any())
        {
            return false;
        }

        if (_contents.Count == 1)
        {
            IGameItem content = _contents.Single();
            _contents.Clear();
            content.ContainedIn = null;
            if (Parent.ContainedIn != null)
            {
                Parent.ContainedIn.SwapInPlace(Parent, content);
            }
            else if (Parent.InInventoryOf != null)
            {
                Parent.InInventoryOf.SwapInPlace(Parent, content);
            }
            else
            {
                content.RoomLayer = Parent.RoomLayer;
                content.InsertAtSource(Parent);
            }

            Parent.Delete();
            return true;
        }

        return false;
    }

    public WhyCannotGetContainerReason WhyCannotTake(ICharacter taker, IGameItem item)
    {
        if (!_contents.Contains(item))
        {
            return WhyCannotGetContainerReason.NotContained;
        }

        return WhyCannotGetContainerReason.NotContainer;
    }

    public int CanPutAmount(IGameItem item)
    {
        return item.Quantity;
    }

    public void Empty(ICharacter emptier, IContainer intoContainer, IEmote? emote = null)
    {
        if (emptier is not null)
        {
            var targets = intoContainer is null ? new[] { Parent } : new[] { Parent, intoContainer.Parent };
            if (!ItemManipulationGuard.CanManipulate(emptier, out var reason, targets))
            {
				emptier.Send(reason);
				return;
            }

            if (Contents.Any(x => !CanTake(emptier, x, 0)))
            {
				emptier.Send("You cannot empty that container while some of its contents cannot be taken.");
				return;
            }
        }

        IRoom location = emptier?.Location ?? Parent.TrueLocations.FirstOrDefault();
        List<IGameItem> contents = Contents.ToList();
        _contents.Clear();
        if (emptier is not null)
        {
            if (intoContainer == null)
            {
                emptier.OutputHandler.Handle(
                    new MixedEmoteOutput(new Emote("@ empty|empties $0 onto the ground.", emptier, Parent)).Append(
                        emote));
            }
            else
            {
                emptier.OutputHandler.Handle(
                    new MixedEmoteOutput(new Emote($"@ empty|empties $1 {intoContainer.ContentsPreposition}to $2.",
                        emptier, emptier, Parent, intoContainer.Parent)).Append(emote));
            }
        }

        foreach (IGameItem item in contents)
        {
            item.ContainedIn = null;
            if (intoContainer != null)
            {
                if (intoContainer.CanPut(item))
                {
                    intoContainer.Put(emptier, item);
                }
                else if (location != null)
                {
                    InsertAtParentSpatialLocation(item, location, preferredSource: emptier);
                    emptier?.OutputHandler.Handle(new EmoteOutput(new Emote(
                            "@ cannot put $1 into $2, so #0 set|sets it down on the ground.", emptier, emptier, item,
                            intoContainer.Parent)));
                }
                else
                {
                    item.Delete();
                }

                continue;
            }

            if (location != null)
            {
                InsertAtParentSpatialLocation(item, location, preferredSource: emptier);
            }
            else
            {
                item.Delete();
            }
        }

        Parent.Delete();
    }

    #endregion
}
