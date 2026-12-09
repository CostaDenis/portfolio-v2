using System.Text.Json.Serialization;

namespace portfolio_v2.Features.Projects;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ETech
{
    Access,
    Azure,
    CSharp,
    Blazor,
    CSS,
    Docker,
    DotNet,
    HTML,
    JavaScript,
    PostgreSQL,
    SQL,
    SQLite,
    TailwindCSS,
    VisualBasic
}