using Asp.Versioning;

namespace TodoBackend.Extensions
{
    public static class VersioningExtension
    {
        public static void AddVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(
               config =>
               {
                   config.ReportApiVersions = true;
                   config.AssumeDefaultVersionWhenUnspecified = true;
                   config.DefaultApiVersion = new ApiVersion(1, 0);
                   config.ApiVersionReader = ApiVersionReader.Combine(
                       new UrlSegmentApiVersionReader(),
                       new HeaderApiVersionReader("api-version"));
               }).AddMvc().AddApiExplorer(
                options =>
                {
                    options.GroupNameFormat = "'v'VVV";

                    // note: this option is only necessary when versioning by url segment. the SubstitutionFormat
                    // can also be used to control the format of the API version in route templates
                    options.SubstituteApiVersionInUrl = true;
                })
                .AddOpenApi(options =>
                {
                    // One OpenAPI document per API version (v1, v2)
                    options.Document.AddDocumentTransformer((document, context, cancellationToken) =>
                    {
                        document.Info.Title = "Sample Todo API";
                        document.Info.Description = "A sample todo application with OpenAPI, Scalar, and API versioning.";

                        if (options.Description.IsDeprecated)
                        {
                            document.Info.Description += " This API version has been deprecated.";
                        }

                        return Task.CompletedTask;
                    });
                });
        }
    }
}
