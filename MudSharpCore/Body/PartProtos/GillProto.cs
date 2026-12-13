
namespace MudSharp.Body.PartProtos;

public class GillProto : DrapeableBodypartProto
{
    public GillProto(DrapeableBodypartProto rhs, string newName) : base(rhs, newName)
    {
    }

    public GillProto(Models.BodypartProto proto, IFuturemud game) : base(proto, game)
    {
    }

    public override BodypartTypeEnum BodypartType => BodypartTypeEnum.Gill;

    public override IBodypart Clone(string newName) => new GillProto(this, newName);
}
