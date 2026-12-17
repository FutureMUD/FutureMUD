using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.CharacterCreation;
using MudSharp.CharacterCreation.Screens;
using MudSharp.Database;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp.Menus;
#nullable enable
public abstract class CharacterLoginMenu : Menu
{
    public ICharacter Character { get; }
    public IAccount Account => Character.Account;

    protected CharacterLoginMenu(ICharacter character)
    {
        Gameworld = character.Gameworld;
        Character = character;
    }

    protected CharacterLoginMenu(string text, IFuturemud gameworld, ICharacter character) : base(text, gameworld)
    {
        Character = character;
    }

    public void DoLogin(bool firstTime, bool initializeCharacter = true, HashSet<long>? deferredEventIds = null)
    {
        if (initializeCharacter)
        {
            Gameworld.Add(Character, false);
            Character.Register(OutputHandler);
        }

        if (firstTime && initializeCharacter)
        {
            CompleteFirstEntry(Character);
        }

        if (InvalidCharacteristicsMenu.IsRequired(Character))
        {
            _nextContext = new InvalidCharacteristicsMenu(Character, firstTime);
            return;
        }

        long characterIdentity = CharacterInstanceIdentityComparer.IdentityId(Character);
        deferredEventIds ??= [];
        IScriptedEvent? scriptedEvent = ScriptedEventAvailability
            .DueForCharacter(Gameworld, characterIdentity, deferredEventIds)
            .FirstOrDefault();
        if (scriptedEvent is not null)
        {
            _nextContext = new ScriptedEventMenu(Character, scriptedEvent, firstTime,
                characterAlreadyInitialized: true, deferredEventIds: deferredEventIds);
            return;
        }

        if (Character.Location != null)
        {
            Character.Location.Login(Character);
        }
        else
        {
            Gameworld.Rooms.First().Login(Character);
        }

        _nextContext = Character;
        Character.Body.Look(false);
        Economy.Lending.LoanService.NotifyBorrower(Character);
    }

    internal static void CompleteFirstEntry(ICharacter character)
    {
        using (new FMDB())
        {
            var row = FMDB.Context.Characters.Find(character.Id)!;
            if (!row.ShownIntroductionMessage)
            {
                row.ShownIntroductionMessage = true;
                FMDB.Context.SaveChanges();
                if (character.Gameworld.ChargenStoryboard.StageScreenMap.TryGetValue(ChargenStage.SelectStartingLocation, out var screen)
                    && screen is StartingLocationPickerScreenStoryboard picker)
                {
                    picker.Locations.FirstOrDefault(x => character.Roles.Contains(x.Role))?.OnCommenceProg?.Execute(character);
                }
            }
        }

        QuestionnaireHistory.Deliver(character, true);
        PendingRoleCurrency.OnEntry(character);
    }

    public override int Timeout => 3600000;
    public override bool HasPrompt => true;

    public override void AssumeControl(IController controller)
    {
        Controller = controller;
        OutputHandler = controller.OutputHandler;
    }

    public override void SilentAssumeControl(IController controller)
    {
        Controller = controller;
        OutputHandler = controller.OutputHandler;
    }

    public override void LoseControl(IController controller)
    {
        OutputHandler = null;
        Controller = null;
    }
}
