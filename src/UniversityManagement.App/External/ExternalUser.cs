namespace UniversityManagement.App.External;

// External DTO from JSONPlaceholder (/users/{id}).
// Only the fields the application needs; other JSON fields are ignored.
// This is NOT a domain Student: it has no rules and is not enrolled anywhere.
public sealed record ExternalUser(int Id, string Name, string Email);
