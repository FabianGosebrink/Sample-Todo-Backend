namespace TodoBackend.Extensions
{
    public static class OpenApiExtension
    {
        // One OpenAPI document per API version. The ApiExplorer group names
        // ("v1", "v2") come from the versioning setup, and Microsoft.AspNetCore.OpenApi
        // puts each endpoint into the document whose name matches its group.
        public static void AddOpenApiDocuments(this IServiceCollection services, params string[] versions)
        {
            foreach (var version in versions)
            {
                services.AddOpenApi(version, options =>
                {
                    options.AddDocumentTransformer((document, context, cancellationToken) =>
                    {
                        document.Info.Title = "Sample Todo API";
                        document.Info.Version = version;
                        document.Info.Description = "A sample todo application with OpenAPI, Scalar, and API versioning.";
                        return Task.CompletedTask;
                    });
                });
            }
        }
    }
}
