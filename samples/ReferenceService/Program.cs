using ReferenceService;

await using var app = ReferenceServiceApp.Build(args);
await app.RunAsync();
