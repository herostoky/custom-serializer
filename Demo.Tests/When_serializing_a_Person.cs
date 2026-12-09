using Demo.Domain.Entities;

namespace Demo.Tests;

public class WhenSerializingAPerson
{
    private const string Expected =
        """
        {
          "EmailAddress": "john.smith@mailinator.com",
          "FirstName": "Joh\u0022n",
          "LastName": "Smith",
          "PhoneNumber": "1234567890"
        }
        """;

    private static readonly Person Person = new()
    {
        EmailAddress = "john.smith@mailinator.com",
        FirstName = "Joh\"n",
        LastName = "Smith",
        PhoneNumber = "1234567890"
    };

    [Fact]
    public void Then_ToJson_returns_expected()
    {
        Assert.Equal(Expected, Person.ToJson());
    }

    [Fact]
    public void Then_ToJsonViaReflection_returns_expected()
    {
        Assert.Equal(Expected, Person.ToJsonViaReflection());
    }

    [Fact]
    public void Then_ToJsonViaSystemText_returns_expected()
    {
        Assert.Equal(Expected, Person.ToJsonViaSystemText());
    }

    [Fact]
    public void Then_ToJsonViaSystemTextGenerated_returns_expected()
    {
        Assert.Equal(Expected, Person.ToJsonViaSystemTextGenerated());
    }
}