#nullable enable

namespace MudSharp.Body.AnatomyPackages;

/// <summary>One change to a published anatomy field, stored in an anatomy package.</summary>
public sealed record AnatomyEdit(long PrototypeId, long PartId, string Field, string Before, string After);
