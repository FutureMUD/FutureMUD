using MudSharp.Models;

namespace MudSharp.Body.PartProtos
{
    public class NonImmobilisingBonyDrapeableBodypartProto : BonyDrapeableBodypartProto
    {
        /// <inheritdoc />
        public NonImmobilisingBonyDrapeableBodypartProto(BodypartProto proto, IFuturemud game) : base(proto, game)
        {
        }

        /// <inheritdoc />
        protected NonImmobilisingBonyDrapeableBodypartProto(BonyDrapeableBodypartProto rhs, string newName) : base(rhs, newName)
        {
        }

        #region Overrides of BonyDrapeableBodypartProto

        /// <inheritdoc />
        public override bool CanBeImmobilised => false;

        public override BodypartTypeEnum BodypartType => BodypartTypeEnum.NonImmobilisingBonyDrapeable;

        public override IBodypart Clone(string newName) => new NonImmobilisingBonyDrapeableBodypartProto(this, newName);

        #endregion
    }
}
