namespace UniversityManagement.Domain;

/// Violation of a business rule of the university domain.
/// Derives from InvalidOperationException, so existing catch blocks still work,
/// but the application can catch it separately and knows which rule was broken.
public class DomainRuleViolationException : InvalidOperationException
{
    public string Rule { get; }

    public DomainRuleViolationException(string rule, string message) : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rule);
        Rule = rule;
    }
}
