
namespace MudSharp.Body.PartProtos;

public class BlowholeProto : DrapeableBodypartProto
{
    public BlowholeProto(DrapeableBodypartProto rhs, string newName) : base(rhs, newName)
    {
    }

    public BlowholeProto(Models.BodypartProto proto, IFuturemud game) : base(proto, game)
    {
    }

    public override BodypartTypeEnum BodypartType => BodypartTypeEnum.Blowhole;

    public override IBodypart Clone(string newName) => new BlowholeProto(this, newName);
}
