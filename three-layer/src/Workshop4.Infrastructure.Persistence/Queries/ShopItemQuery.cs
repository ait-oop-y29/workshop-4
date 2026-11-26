using SourceKit.Generators.Builder.Annotations;

namespace Workshop4.Infrastructure.Persistence.Queries;

[GenerateBuilder]
public sealed partial record ShopItemQuery(long[] ShopIds, long[] ItemIds);
