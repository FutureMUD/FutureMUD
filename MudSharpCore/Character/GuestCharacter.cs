using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.CharacterCreation;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Events.Hooks;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.PerceptionEngine.Handlers;

namespace MudSharp.Character;

public class GuestCharacter : Character
{
    private static IRoom _guestLoungeRoom;

    public GuestCharacter(ICharacterTemplate template, IFuturemud gameworld) : base(gameworld, template)
    {
        Register(new NonPlayerOutputHandler());
    }

    public GuestCharacter(MudSharp.Models.Character character, IFuturemud gameworld, bool temporary = false)
        : this(character, gameworld, temporary, null) { }

#nullable enable annotations
    internal GuestCharacter(MudSharp.Models.Character character, IFuturemud gameworld, bool temporary, IHook? deferredDefaultHook)
#nullable restore annotations
        : base(character, gameworld, temporary, deferredDefaultHook)
    {
        Register(new NonPlayerOutputHandler());
        State = CharacterState.Awake;
        SetPosition(PositionStanding.Instance, PositionModifier.None, null, null);
    }

    public static IRoom GuestLoungeRoom
    {
        get
        {
            if (_guestLoungeRoom == null)
            {
                IFuturemud gameworld = Futuremud.Games.First();
                try
                {
                    _guestLoungeRoom =
                        gameworld.Rooms.Get(gameworld.GetStaticLong("GuestLoungeCell"));
                    if (_guestLoungeRoom is not null)
                    {
                        _guestLoungeRoom.RoomProposedForDeletion -= GuestLoungeRoom_RoomProposedForDeletion;
                        _guestLoungeRoom.RoomProposedForDeletion += GuestLoungeRoom_RoomProposedForDeletion;
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }

            return _guestLoungeRoom;
        }
    }

    private static void GuestLoungeRoom_RoomProposedForDeletion(IRoom room, ProposalRejectionResponse response)
    {
        response.RejectWithReason("That room is the guest lounge room");
    }

    public static ICharacter GetRandomGuestCharacter(IFuturemud gameworld)
    {
        return gameworld.Guests.Where(x => !gameworld.Characters.Contains(x)).GetRandomElement();
    }

    public override object DatabaseInsert()
    {
        object result = base.DatabaseInsert();
        Guest dbitem = new();
        FMDB.Context.Guests.Add(dbitem);
        dbitem.Character = (MudSharp.Models.Character)result;
        return result;
    }

    #region Overrides of Character

    public override bool IsGuest => true;

    #region Overrides of Character

    public override IGameItem Die()
    {
        // Guest avatars don't die
        OutputHandler.Handle(
            new EmoteOutput(
                new Emote(
                    "@ are|is slain, and explode|explodes into a million tiny shards of light before disappearing completely.",
                    this)));
        OutputHandler.Send("\n");
        OutputHandler.QuietMode = true;
        Location?.Leave(this);
        Quit();
        Controller.SetContext(_nextContext);
        _nextContext = null;
        Location = null;
        OutputHandler.QuietMode = false;
        return null;
    }

    #region Overrides of Character

    public override bool Quit(bool silent = false)
    {
        OutputHandler.QuietMode = true;
        State = CharacterState.Awake;
        SetPosition(PositionStanding.Instance, PositionModifier.None, null, null);
        Body.HeldBreathTime = TimeSpan.Zero;
        foreach (IBodypart part in Body.SeveredRoots.ToList())
        {
            Body.RestoreBodypart(part);
        }

        Body.Sober();
        Body.CureAllWounds();
        Body.CurrentStamina = Body.MaximumStamina;
        Body.CurrentBloodVolumeLitres = Body.TotalBloodVolumeLitres;
        Body.EndHealthTick();
        base.Quit(silent);
        foreach (IGameItem item in Body.ExternalItems)
        {
            item.RemoveAllEffects();
        }

        EffectHandler.RemoveAllEffects();
        Body.RemoveAllEffects();
        OutputHandler.QuietMode = false;
        return true;
    }

    #endregion

    #endregion

    #endregion
}
