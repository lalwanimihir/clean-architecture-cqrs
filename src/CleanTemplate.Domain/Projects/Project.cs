namespace CleanTemplate.Domain.Projects;

/// <summary>The aggregate root: every change to a project or its work items goes through here.</summary>
public class Project
{
    public const int MaxNameLength = 100;

    private readonly List<WorkItem> _workItems = [];

    private Project()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = "";

    public bool IsArchived { get; private set; }

    public DateTime CreatedAt { get; private set; }

    /// <summary>Changes with every update, so two people cannot silently overwrite each other.</summary>
    public Guid Version { get; private set; }

    public IReadOnlyList<WorkItem> WorkItems => _workItems;

    public static Project Create(string name, DateTime now) => new()
    {
        Id = Guid.NewGuid(),
        Name = Clean(name, MaxNameLength, "Project name"),
        CreatedAt = now,
        Version = Guid.NewGuid()
    };

    public WorkItem AddWorkItem(string title)
    {
        EnsureActive();
        var item = new WorkItem(Clean(title, WorkItem.MaxTitleLength, "Work item title"));
        _workItems.Add(item);
        Version = Guid.NewGuid();
        return item;
    }

    public void StartWorkItem(Guid workItemId) => Change(workItemId, item => item.Start());

    public void CompleteWorkItem(Guid workItemId) => Change(workItemId, item => item.Complete());

    public void Archive()
    {
        EnsureActive();
        if (_workItems.Any(item => item.Status != WorkItemStatus.Done))
        {
            throw new DomainException("A project with unfinished work items cannot be archived.");
        }

        IsArchived = true;
        Version = Guid.NewGuid();
    }

    private void Change(Guid workItemId, Action<WorkItem> change)
    {
        EnsureActive();
        var item = _workItems.SingleOrDefault(i => i.Id == workItemId)
            ?? throw new DomainException("The work item is not part of this project.");
        change(item);
        Version = Guid.NewGuid();
    }

    private void EnsureActive()
    {
        if (IsArchived)
        {
            throw new DomainException("An archived project cannot be changed.");
        }
    }

    private static string Clean(string value, int maxLength, string field)
    {
        var clean = value?.Trim() ?? "";
        return clean.Length is 0 || clean.Length > maxLength
            ? throw new DomainException($"{field} must have 1 to {maxLength} characters.")
            : clean;
    }
}
