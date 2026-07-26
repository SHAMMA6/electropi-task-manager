using ElectroPi.TaskManager.Domain.Projects;
using ElectroPi.TaskManager.Domain.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElectroPi.TaskManager.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds a small, demo-friendly dataset: 3 projects and 10 tasks spread across every status
/// with a mix of due dates (including one already overdue) so the Kanban board and the overdue
/// badge are visible the moment the app loads. Idempotent — it no-ops if any project exists.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, ILogger? logger = null, CancellationToken cancellationToken = default)
    {
        if (await db.Projects.AnyAsync(cancellationToken))
        {
            return;
        }

        logger?.LogInformation("Seeding initial demo data...");

        var now = DateTime.UtcNow;

        // Stable Guids keep the seed reproducible across environments.
        var website = new Project
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Website Redesign",
            Description = "Revamp the marketing site with a new design system and CMS.",
            CreatedAt = now.AddDays(-20)
        };

        var mobile = new Project
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Mobile App Launch",
            Description = "Ship the v1 iOS and Android apps to the stores.",
            CreatedAt = now.AddDays(-12)
        };

        var infra = new Project
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Infrastructure Hardening",
            Description = "Improve observability, backups, and CI/CD reliability.",
            CreatedAt = now.AddDays(-5)
        };

        var tasks = new List<TaskItem>
        {
            // Website Redesign
            NewTask(website.Id, "Audit current pages", "Catalogue every page and its owner.", TaskItemStatus.Done, now.AddDays(-10), now),
            NewTask(website.Id, "Design new homepage", "High-fidelity mockups in Figma.", TaskItemStatus.InProgress, now.AddDays(3), now),
            NewTask(website.Id, "Migrate blog to CMS", "Move 40 articles into the new CMS.", TaskItemStatus.ToDo, now.AddDays(10), now),
            NewTask(website.Id, "Accessibility pass", "WCAG AA review of key flows.", TaskItemStatus.ToDo, now.AddDays(-2), now), // overdue

            // Mobile App Launch
            NewTask(mobile.Id, "Set up CI pipeline", "Fastlane build + TestFlight upload.", TaskItemStatus.Done, now.AddDays(-6), now),
            NewTask(mobile.Id, "Implement push notifications", "APNs + FCM integration.", TaskItemStatus.InProgress, now.AddDays(5), now),
            NewTask(mobile.Id, "Store listing copy", "Screenshots and descriptions for both stores.", TaskItemStatus.ToDo, now.AddDays(7), now),

            // Infrastructure Hardening
            NewTask(infra.Id, "Add centralized logging", "Ship logs to a single dashboard.", TaskItemStatus.InProgress, now.AddDays(2), now),
            NewTask(infra.Id, "Automate nightly backups", "Verified restores, offsite copy.", TaskItemStatus.ToDo, null, now),
            NewTask(infra.Id, "Document runbooks", "On-call playbooks for common incidents.", TaskItemStatus.ToDo, now.AddDays(14), now)
        };

        db.Projects.AddRange(website, mobile, infra);
        db.Tasks.AddRange(tasks);

        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Seeded {ProjectCount} projects and {TaskCount} tasks.", 3, tasks.Count);
    }

    private static TaskItem NewTask(
        Guid projectId, string title, string description, TaskItemStatus status, DateTime? dueDate, DateTime createdAt) =>
        new()
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Title = title,
            Description = description,
            Status = status,
            DueDate = dueDate,
            CreatedAt = createdAt,
            UpdatedAt = status == TaskItemStatus.Done ? createdAt : null
        };
}
