namespace Application.Queries.User.User.Schedule;

public sealed record SchedulePerson(Guid Id, string UserName, string ProfilePicturePath, string Role, bool Plays);

// Answer null: nothing said yet.
public sealed record SessionAnswer(SchedulePerson Person, string? Answer, string? Comment, DateTime? AnsweredAt);
public sealed record SessionSeries(Guid Id, string Repeat, int Every, string[] Days, DateOnly? Until, int? Count, bool Stopped);

public sealed record PlannedSession(
    Guid Id, Guid CampaignId, string Campaign, string Title, string Notes, string Place,
    DateTime StartsAt, int Minutes, string TimeZone, int? MinPlayers, int? AnswerHours, DateTime? AnswerBy,
    string State, string? CancelReason, SessionSeries? Series, Guid PlannedBy, bool CanPlan, bool CanCancel, bool CanRemind,
    string? MyAnswer, string? MyComment, SessionAnswer[] Answers, DateTime? NudgedAt, Guid? PlanId);

public sealed record PollVote(Guid UserId, string Vote);
public sealed record PollOption(Guid Id, DateTime StartsAt, PollVote[] Votes);

public sealed record SessionPoll(
    Guid Id, Guid CampaignId, string Campaign, string Title, string Notes, int Minutes, string TimeZone,
    DateTime CreatedAt, DateTime? ClosesAt, bool TakesVotes, string State, Guid? SessionId, Guid StartedBy, bool CanSettle, bool CanDrop,
    SchedulePerson[] People, PollOption[] Options);

public sealed record ScheduleCampaign(Guid Id, string Title, bool CanPlan, SchedulePerson[] People);
public sealed record BusyTime(Guid Id, DateTime From, DateTime To, string? Note);
public sealed record UserSchedule(ScheduleCampaign[] Campaigns, PlannedSession[] Sessions, SessionPoll[] Polls, BusyTime[] Busy);

public sealed record BusySpan(DateTime From, DateTime To);
public sealed record MemberAvailability(Guid UserId, string Role, BusySpan[] Busy);
