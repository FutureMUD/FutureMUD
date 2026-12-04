using MudSharp.Database;
using MudSharp.Models;

namespace MudSharp.Body.PartProtos;

public abstract class ExternalBodypartProto : BodypartPrototype, IExternalBodypart
{
    protected ExternalBodypartProto(BodypartProto proto, IFuturemud game) : base(proto, game)
    {
    }

    protected ExternalBodypartProto(BodypartPrototype rhs, string newName) : base(rhs, newName)
    {
    }

    public int DisplayOrder { get; protected set; }

    public override bool BuildingCommand(ICharacter builder, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
            case "upstream":
                return BuildingCommandUpstream(builder, command);
            default:
                return base.BuildingCommand(builder,
                    new StringStack($"\"{command.Last}\" {command.RemainingArgument}"));
        }
    }

    private bool BuildingCommandUpstream(ICharacter builder, StringStack command)
    {
        if (command.IsFinished)
        {
            builder.OutputHandler.Send(
                "You must specify a bodypart to be upstream of this one, or use the keyword 'none' to set none.");
            return false;
        }

        string name = command.PopSpeech().ToLowerInvariant();
        if (name.EqualTo("none"))
        {
            using (new FMDB())
            {
                FMDB.Context.BodypartProtoBodypartProtoUpstream.RemoveRange(
                    FMDB.Context.BodypartProtoBodypartProtoUpstream.Where(x => x.Child == Id));
                FMDB.Context.SaveChanges();
            }
            UpstreamConnection = null;
            if (Body is MudSharp.Body.Implementations.BodyPrototype owner) owner.RefreshLimbMemberships();

            builder.OutputHandler.Send(
                "This bodypart no longer has any upstream connections. It will be treated as a root part.");
            return true;
        }

        IExternalBodypart part = Body.AllExternalBodyparts.FirstOrDefault(x => x.Name.EqualTo(name));
        if (part == null)
        {
            builder.OutputHandler.Send($"The {Body.Name.Colour(Telnet.Yellow)} body has no such bodypart.");
            return false;
        }

        if (part.CountsAs(this) || CountsAs(part))
        {
            builder.OutputHandler.Send("You cannot set a part to be downstream of a part it counts as.");
            return false;
        }

        if (part.DownstreamOfPart(this))
        {
            builder.OutputHandler.Send(
                "You cannot set a part to be downstream of a part that would create a loop of downstreamness.");
            return false;
        }

        using (new FMDB())
        {
            var existingConnections = FMDB.Context.BodypartProtoBodypartProtoUpstream
                .Where(x => x.Child == Id)
                .ToList();
            if (existingConnections.Count == 1 && existingConnections[0].Parent == part.Id)
            {
                UpstreamConnection = part;
                builder.OutputHandler.Send(
                    $"The {FullDescription().Colour(Telnet.Yellow)} bodypart is already downstream of part {part.FullDescription().Colour(Telnet.Yellow)}.");
                return true;
            }

            FMDB.Context.BodypartProtoBodypartProtoUpstream.RemoveRange(existingConnections);
            FMDB.Context.BodypartProtoBodypartProtoUpstream.Add(new BodypartProtoBodypartProtoUpstream
            {
                Child = Id,
                Parent = part.Id
            });
            FMDB.Context.SaveChanges();
        }
        UpstreamConnection = part;
        if (Body is MudSharp.Body.Implementations.BodyPrototype prototype) prototype.RefreshLimbMemberships();

        builder.OutputHandler.Send(
            $"The {FullDescription().Colour(Telnet.Yellow)} bodypart is now downstream of part {part.FullDescription().Colour(Telnet.Yellow)}.");
        return true;
    }

    public override string ShowToBuilder(ICharacter builder)
    {
        StringBuilder sb = new(base.ShowToBuilder(builder));
        sb.AppendLine();
        sb.AppendLine("Contained Organs:");
        sb.AppendLine();
        sb.AppendLine(StringUtilities.GetTextTable(
            from part in OrganInfo
            select new List<string>
            {
                part.Key.FullDescription(),
                (part.Value.HitChance/100.0).ToStringP2Colour(builder),
                part.Value.ProximityGroup ?? "",
                part.Value.IsPrimaryInternalLocation.ToColouredString()
            },
            new List<string>
            {
                "Organ",
                "Hit %",
                "Group",
                "Primary Location?"
            },
            builder,
            Telnet.Yellow));
        sb.AppendLine();
        sb.AppendLine("Contained Bones:");
        sb.AppendLine();
        sb.AppendLine(StringUtilities.GetTextTable(
            from bone in BoneInfo
            select new List<string>
            {
                bone.Key.FullDescription(),
                (bone.Value.HitChance/100.0).ToStringP2Colour(builder),
            },
            new List<string>
            {
                "Bone",
                "Cover %",
            },
            builder,
            Telnet.Yellow));
        return sb.ToString();
    }
}
