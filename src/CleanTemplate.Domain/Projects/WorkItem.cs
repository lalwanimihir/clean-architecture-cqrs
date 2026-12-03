namespace CleanTemplate.Domain.Projects;

public enum WorkItemStatus
{
    Todo,
    InProgress,
    Done
}

/// <summary>Part of a project. Other layers can change it only through <see cref="Project"/>.</summary>
public class WorkItem
{
    public const int MaxTitleLength = 200;

    private WorkItem()
    {
    }

    internal WorkItem(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
        Status = WorkItemStatus.Todo;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = "";

    public WorkItemStatus Status { get; private set; }

    internal void Start() => Move(WorkItemStatus.Todo, WorkItemStatus.InProgress);

    internal void Complete() => Move(WorkItemStatus.InProgress, WorkItemStatus.Done);

    private void Move(WorkItemStatus from, WorkItemStatus to)
    {
        if (Status != from)
        {
            throw new DomainException($"A work item cannot go from {Status} to {to}.");
        }

        Status = to;
    }
}
