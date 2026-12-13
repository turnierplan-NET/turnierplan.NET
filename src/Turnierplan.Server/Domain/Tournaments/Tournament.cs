using Turnierplan.Core.TeamSelectors;
using Turnierplan.Server.Domain.Projects;

namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class Tournament : EntityBase<long>, IEntityWithPublicId
{
    public Tournament(string name)
    {
        Id = 0;
        PublicId = new PublicId();
        CreatedAt = DateTime.UtcNow;
        Name = name;
    }

    public Tournament(long id, PublicId publicId, DateTime createdAt, string name)
    {
        Id = id;
        PublicId = publicId;
        CreatedAt = createdAt;
        Name = name;
    }

    public override long Id { get; protected set; }

    [InheritPermissions]
    public Project Project { get; private set; } = null!;

    public PublicId PublicId { get; }

    public DateTime CreatedAt { get; }

    public string Name { get; set; }

    public Visibility Visibility { get; set; }

    public bool IsPublic => Visibility is Visibility.Public;

    public List<Team> Teams { get; set; } = [];

    public List<Group> Groups { get; set; } = [];

    public List<Match> Matches { get; set; } = [];

    public List<RankingOverwrite> RankingOverwrites { get; set; } = [];

    public Core.Tournament CoreTournament
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(InitializeCore)}()' first before accessing '{nameof(CoreTournament)}'.");
        private set;
    }

    public void InitializeCore()
    {
        CoreTournament = new Core.Tournament(Name);

        foreach (var team in Teams)
        {
            team.CoreTeam = CoreTournament.AddTeam(team.Name);
        }

        foreach (var group in Groups)
        {
            group.CoreGroup = CoreTournament.AddGroup(group.AlphabeticalId, group.DisplayName);

            foreach (var participant in group.Participants.OrderBy(x => x.OrderIndex))
            {
                participant.CoreGroupParticipant = CoreTournament.AddGroupParticipant(participant.Group.CoreGroup, participant.Team.CoreTeam, participant.Priority);
            }
        }

        foreach (var match in Matches.OrderBy(x => x.Index))
        {
            var teamSelectorA = ParseTeamSelector(match.TeamSelectorA);
            var teamSelectorB = ParseTeamSelector(match.TeamSelectorB);

            if (match.Group is null)
            {
                match.CoreMatch = CoreTournament.AddMatch(match.Index, teamSelectorA, teamSelectorB, match.FinalsRound, match.PlayoffPosition);
            }
            else
            {
                match.CoreMatch = CoreTournament.AddMatch(match.Index, teamSelectorA, teamSelectorB, match.Group.CoreGroup);
            }
        }

        foreach (var rankingOverwrite in RankingOverwrites)
        {
            if (rankingOverwrite.AssignTeam is null)
            {
                rankingOverwrite.CoreRankingOverwrite = CoreTournament.AddRankingOverwrite(rankingOverwrite.PlacementRank, rankingOverwrite.HideRanking);
            }
            else
            {
                rankingOverwrite.CoreRankingOverwrite = CoreTournament.AddRankingOverwrite(rankingOverwrite.PlacementRank, rankingOverwrite.AssignTeam.CoreTeam);
            }
        }
    }

    private TeamSelectorBase ParseTeamSelector(string input)
    {
        // TODO:
        return new NullTeamSelector();
    }
}
