namespace ElectroPi.TaskManager.Tests.Integration;

/// <summary>
/// Shares a single <see cref="ApiFactory"/> (one in-memory database, one host build) across the
/// integration test classes and runs them sequentially, avoiding a parallel host-startup race.
/// Tests scope their assertions to the data they create, so the shared database is safe.
/// </summary>
[CollectionDefinition("Api")]
public class ApiCollection : ICollectionFixture<ApiFactory>;
