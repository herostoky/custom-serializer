using System.Text;

namespace Demo.Domain.Entities;

public class Person
{
    public string Name { get; set; } = null!;

    public string ToJson()
    {
        var sb = new StringBuilder();

        return sb.ToString();
    }
}
