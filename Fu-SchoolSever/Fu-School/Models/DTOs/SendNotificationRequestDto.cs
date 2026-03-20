namespace Fu_School.Models.DTOs;

public class SendNotificationRequestDto
{
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
    public string? Type { get; set; }

    // Supported values: User, Users, Class, StudentAndRelated, Broadcast
    public string TargetScope { get; set; } = null!;

    public int? UserId { get; set; }
    public List<int>? UserIds { get; set; }
    public int? ClassId { get; set; }
    public int? StudentId { get; set; }

    // Extra options for Class / StudentAndRelated
    public bool IncludeParents { get; set; } = false;
    public bool IncludeHomeRoomTeacher { get; set; } = false;
}

public class SendNotificationResultDto
{
    public int CreatedCount { get; set; }
    public string TargetScope { get; set; } = null!;
    public List<int> RecipientUserIds { get; set; } = new();
}
