using MudSharp.Construction;
using MudSharp.Form.Material;

namespace MudSharp.Framework;

public class DummyPerceivable : TemporaryPerceivable
{
	// Emotes can be parsed after the source has been emptied. Snapshot composition, never a viewer's wording.
	public static DummyPerceivable ForLiquid(LiquidMixture source)
	{
		var sample = new LiquidMixture(source);
		return new DummyPerceivable(viewer => sample.Describe(viewer),
			viewer => sample.Describe(viewer, longDescription: true));
	}

    public string SDesc { get; set; }
    public string FDesc { get; set; }
    public Func<IPerceiver, string> SDescFunc { get; set; }
    public Func<IPerceiver, string> FDescFunc { get; set; }
    public ANSIColour CustomColour { get; set; }

    public DummyPerceivable(string sdesc = "a thing", string fdesc = "it is a thing", IRoom location = null,
        bool sentient = false, double illumination = 0.0, ANSIColour customColour = null)
    {
        SDesc = sdesc;
        FDesc = fdesc;
        _location = location;
        _sentient = sentient;
        _illuminationProvided = illumination;
        CustomColour = customColour;
    }

    public DummyPerceivable(Func<IPerceiver, string> sdescFunc, Func<IPerceiver, string> fdescFunc = null,
        IRoom location = null, bool sentient = false, double illumination = 0.0, ANSIColour customColour = null)
    {
        SDescFunc = sdescFunc;
        FDescFunc = fdescFunc ?? (voyeur => "it is a thing");
        _location = location;
        _sentient = sentient;
        _illuminationProvided = illumination;
        CustomColour = customColour;
    }

    private bool _sentient;
    public override bool Sentient => _sentient;

    private double _illuminationProvided;
    public override double IlluminationProvided => _illuminationProvided;

    public override string HowSeen(IPerceiver voyeur, bool proper = false, DescriptionType type = DescriptionType.Short,
        bool colour = true, PerceiveIgnoreFlags flags = PerceiveIgnoreFlags.None)
    {
        switch (type)
        {
            case DescriptionType.Short:
                return (SDescFunc?.Invoke(voyeur) ?? SDesc).FluentProper(proper)
                                                           .FluentColourIncludingReset(
                                                               CustomColour ??
                                                               (Sentient ? Telnet.Magenta : Telnet.Green), colour);
            case DescriptionType.Possessive:
                return $"{SDescFunc?.Invoke(voyeur) ?? SDesc}'s".FluentProper(proper)
                                                                .FluentColourIncludingReset(
                                                                    CustomColour ?? (Sentient
                                                                        ? Telnet.Magenta
                                                                        : Telnet.Green), colour);
            case DescriptionType.Long:
                return
                    $"{(SDescFunc?.Invoke(voyeur) ?? SDesc).FluentProper(proper).FluentColourIncludingReset(CustomColour ?? (Sentient ? Telnet.Magenta : Telnet.Green), colour)} is here";
            case DescriptionType.Full:
            case DescriptionType.Contents:
            case DescriptionType.Evaluate:
                return (FDescFunc?.Invoke(voyeur) ?? FDesc).FluentProper(proper);
        }

        return "";
    }

    private IRoom _location;
    public override IRoom Location => _location;

    #region Overrides of TemporaryPerceivable

    /// <inheritdoc />
    public override bool ColocatedWith(IPerceivable otherThing)
    {
        return Location == otherThing?.Location && RoomLayer == otherThing?.RoomLayer;
    }

    #endregion

    public override string FrameworkItemType => "DummyPerceivable";
}