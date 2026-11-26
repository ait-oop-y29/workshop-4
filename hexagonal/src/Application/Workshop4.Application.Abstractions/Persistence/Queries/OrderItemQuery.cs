using SourceKit.Generators.Builder.Annotations;

namespace Workshop4.Application.Abstractions.Persistence.Queries;

[GenerateBuilder]
public sealed partial record OrderItemQuery(long[] OrderIds);
