using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MudSharp.Form.Material
{
    public class ColourLiquidInstance : LiquidInstance
    {
        public Colour.IColour Colour { get; }

        public ColourLiquidInstance(ILiquid liquid, Colour.IColour colour, double amount)
        {
            Liquid = liquid;
            Colour = colour;
            Amount = amount;
        }

        public ColourLiquidInstance(ColourLiquidInstance rhs) : base(rhs)
        {
            Colour = rhs.Colour;
        }

        public ColourLiquidInstance(XElement root, IFuturemud gameworld) : base(root, gameworld)
        {
            Colour = gameworld.Colours.Get(long.Parse(root.Attribute("colour").Value));
        }

        public override bool CanMergeWith(LiquidInstance other)
        {
            return base.CanMergeWith(other) && other is ColourLiquidInstance cli && cli.Colour == Colour;
        }

        public override LiquidInstance SplitVolume(double volume)
        {
            var result = new ColourLiquidInstance(this) { Amount = volume };
            Amount -= volume;
            return result;
        }

        public override LiquidInstance Copy()
        {
            return new ColourLiquidInstance(this);
        }

        public override XElement SaveToXml()
        {
            XElement root = base.SaveToXml();
            root.Add(new XAttribute("instancetype", "colour"));
            root.Add(new XAttribute("colour", Colour.Id));
            return root;
        }

        public override string Describe(IPerceiver voyeur, bool longDescription = false)
        {
            var recognition = Liquid?.Recognition;
            var description = recognition?.Recognises(voyeur) == true
                ? (longDescription ? recognition.Long : recognition.Short)
                : null;
            return string.IsNullOrWhiteSpace(description)
                ? (longDescription ? LiquidLongDescription : LiquidDescription)
                : description.Replace("{0}", Colour.Name);
        }

        public override string LiquidDescription => string.Format(Liquid.MaterialDescription, Colour.Name);
        public override string LiquidLongDescription => string.Format(Liquid.Description, Colour.Name);
    }
}
