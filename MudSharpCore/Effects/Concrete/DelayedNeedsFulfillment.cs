using MudSharp.Body.Needs;
using MudSharp.Body.Implementations;

namespace MudSharp.Effects.Concrete;

public class DelayedNeedsFulfillment : Effect, IEffectSubtype
{
    public DelayedNeedsFulfillment(IPerceivable owner, NeedFulfiller payload, bool voluntary = false)
        : base(owner)
    {
        Payload = payload;
        Voluntary = voluntary;
    }

    protected DelayedNeedsFulfillment(XElement effect, IPerceivable owner)
        : base(effect, owner)
    {
        XElement definition = effect.Element("Effect");
        Voluntary = (bool?)definition.Attribute("Voluntary") ?? false;
        Payload = new NeedFulfiller
        {
            SatiationPoints = double.Parse(definition.Attribute("SatiationPoints").Value),
            ThirstPoints = double.Parse(definition.Attribute("ThirstPoints").Value),
            WaterLitres = double.Parse(definition.Attribute("WaterLitres").Value),
            AlcoholLitres = double.Parse(definition.Attribute("AlcoholLitres").Value)
        };
    }

    public NeedFulfiller Payload { get; set; }
    public bool Voluntary { get; }

    public override bool SavingEffect => true;

    protected override string SpecificEffectType => "DelayedNeedsFulfillment";

    public static void InitialiseEffectType()
    {
        RegisterFactory("DelayedNeedsFulfillment", (effect, owner) => new DelayedNeedsFulfillment(effect, owner));
    }

    protected override XElement SaveDefinition()
    {
        return
            new XElement("Effect", new XAttribute("Voluntary", Voluntary), new XAttribute("SatiationPoints", Payload.SatiationPoints),
                new XAttribute("ThirstPoints", Payload.ThirstPoints),
                new XAttribute("AlcoholLitres", Payload.AlcoholLitres),
                new XAttribute("WaterLitres", Payload.WaterLitres));
    }

    public override void ExpireEffect()
    {
        IHaveNeeds needs = Owner as IHaveNeeds;
        if (Voluntary && Owner is Body body && body.NeedsModel is ChangingNeedsModelBase)
        {
            body.FulfilVoluntaryNeeds(Payload, true);
        }
        else
        {
            needs?.FulfilNeeds(Payload, true);
        }

        Owner.RemoveEffect(this);
    }

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"Delayed Needs Fulfillment - {Payload.WaterLitres:N4} {Payload.SatiationPoints:N2} {Payload.ThirstPoints:N2} {Payload.AlcoholLitres:N4}";
    }

    public override string ToString()
    {
        return
            $"Delayed Needs Fulfillment - {Payload.WaterLitres:N4} {Payload.SatiationPoints:N2} {Payload.ThirstPoints:N2} {Payload.AlcoholLitres:N4}";
    }
}
