using IncidentDesk;

namespace IncidentDesk.Tests;

public class NewTests
{
    private static readonly User ReporterA = new("reporter-a", "alpha", Role.Reporter);
    private static readonly User ReporterB = new("reporter-b", "alpha", Role.Reporter);
    private static readonly User CoordinatorA = new("coordinator-a", "alpha", Role.Coordinator);
    private static readonly User Responder1 = new("resp1", "alpha", Role.Responder);
    private static readonly User Responder2 = new("resp2", "alpha", Role.Responder);

    // T04: Reporter не получает через Get чужой инцидент (Вес 5)
    [Fact]
    public void Get_Reporter_CannotGet_IncidentOfAnotherAuthorInSameTeam()
    {
        var desk = new IncidentDeskService();
        var incidentB = desk.Create(ReporterB, "Incident B", Severity.Normal);

        Assert.Throws<AccessDeniedException>(() => desk.Get(ReporterA, incidentB.Id));
    }

    // T06: List(Reporter) не содержит чужой инцидент (Вес 5) - ТУТ БУДЕТ ПАДЕНИЕ (БАГ)
    [Fact]
    public void List_Reporter_DoesNotContain_IncidentOfAnotherAuthorInSameTeam()
    {
        var desk = new IncidentDeskService();
        var incidentA = desk.Create(ReporterA, "Incident A", Severity.Normal);
        var incidentB = desk.Create(ReporterB, "Incident B", Severity.Normal);

        var listForReporterA = desk.List(ReporterA);

        Assert.Contains(listForReporterA, i => i.Id == incidentA.Id);
        // Этот ассерт упадет, так как метод List показывает чужие инциденты
        Assert.DoesNotContain(listForReporterA, i => i.Id == incidentB.Id); 
    }

    // T13: Coordinator не назначает исполнителя из другой команды (Вес 4)
    [Fact]
    public void Assign_Coordinator_CannotAssign_ResponderFromAnotherTeam()
    {
        var desk = new IncidentDeskService();
        var incident = desk.Create(ReporterA, "Test", Severity.Normal);
        var anotherTeamResponder = new User("resp-beta", "beta", Role.Responder);

        Assert.Throws<AccessDeniedException>(() => desk.Assign(CoordinatorA, incident.Id, anotherTeamResponder));
    }

    // T15: Другой Responder не начинает работу над назначенным инцидентом (Вес 4)
    [Fact]
    public void Start_Responder_CannotStart_IncidentAssignedToAnother()
    {
        var desk = new IncidentDeskService();
        var incident = desk.Create(ReporterA, "Test", Severity.Normal);
        desk.Assign(CoordinatorA, incident.Id, Responder1);

        Assert.Throws<AccessDeniedException>(() => desk.Start(Responder2, incident.Id));
        Assert.Equal(IncidentStatus.New, desk.Get(Responder1, incident.Id).Status); // Состояние не изменилось
    }
}