using Microsoft.EntityFrameworkCore.Internal;
using MudSharp.Character.Name;
using MudSharp.Database;

namespace MudSharp.Community;

public class ClanInviteProposal : Proposal, IProposal
{
    public ICharacter Recruiter { get; set; }
    public ICharacter Recruit { get; set; }
    public IClan Clan { get; set; }
    public IRank Rank { get; set; }

    #region IProposal Members

    public override void Accept(string message = "")
    {
        var recruitIdentityId = CharacterInstanceIdentityComparer.IdentityId(Recruit);
		var prior = Clan.Memberships.FirstOrDefault(x => x.MemberId == recruitIdentityId);
		if (prior is not null)
		{
			if (!prior.IsArchivedMembership)
			{
				Recruit.Send("You are already a member of that clan.");
				return;
			}

			ClanMembership.Reactivate(prior, Recruit, Rank, Rank.Paygrades.FirstOrDefault(),
				CharacterInstanceIdentityComparer.IdentityId(Recruiter));
        }
        else
        {
            using (new FMDB())
            {
                Models.ClanMembership dbitem = new()
                {
                    CharacterId = recruitIdentityId,
                    ClanId = Clan.Id,
                    RankId = Rank.Id,
                    PaygradeId = Rank.Paygrades.Any() ? Rank.Paygrades.First().Id : (long?)null,
                    PersonalName = Recruit.CurrentName.SaveToXml().ToString(),
                    JoinDate = Clan.Calendar.CurrentDate.GetDateString(),
                    ManagerId = CharacterInstanceIdentityComparer.IdentityId(Recruiter)
                };
                FMDB.Context.ClanMemberships.Add(dbitem);
                FMDB.Context.SaveChanges();
                ClanMembership newMembership = new(dbitem, Clan, Recruit.Gameworld);
                Recruit.AddMembership(newMembership);
                Clan.Memberships.Add(newMembership);
            }
        }

        Recruit.Gameworld.SystemMessage(
            $"{Recruiter.PersonalName.GetName(NameStyle.FullWithNickname)} recruits {Recruit.PersonalName.GetName(NameStyle.FullWithNickname)} into {Clan.FullName.TitleCase()} with a rank of {Rank.Title(Recruit).TitleCase()}.",
            true);

        EmoteOutput emote = new(new Emote(
            $"@ recruit|recruits $0 into {Clan.FullName.TitleCase().Colour(Telnet.Green)}, with a rank of {Rank.Title(Recruit).TitleCase().Colour(Telnet.Green)}.",
            Recruiter, Recruit));
        Recruiter.OutputHandler.Send(emote);
        Recruit.OutputHandler.Send(emote);
    }

    public override void Reject(string message = "")
    {
        EmoteOutput emote = new(new Emote(
            $"@ decline|declines $0's invitation to join {Clan.FullName.TitleCase().Colour(Telnet.Green)}.", Recruit,
            Recruiter));
        Recruiter.OutputHandler.Send(emote);
        Recruit.OutputHandler.Send(emote);
    }

    public override void Expire()
    {
        EmoteOutput emote = new(new Emote(
            $"$0's offer to recruit @ into {Clan.FullName.TitleCase().Colour(Telnet.Green)} has expired.", Recruit,
            Recruiter));
        Recruiter.OutputHandler.Send(emote);
        Recruit.OutputHandler.Send(emote);
    }

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"{Recruiter.HowSeen(voyeur, true)} has invited {Recruit.HowSeen(voyeur)} to join {Clan.FullName.TitleCase().Colour(Telnet.Green)} with a rank of {Rank.Title(Recruit).TitleCase().Colour(Telnet.Green)}.";
    }

    #endregion

    #region IKeyworded Members

    protected static List<string> _keywords = new() { "clan", "invite" };
    public override IEnumerable<string> Keywords => _keywords;

    #endregion
}
