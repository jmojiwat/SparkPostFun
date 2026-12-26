using System.Collections.Specialized;
using System.Text.Json;
using LanguageExt;
using static SparkPostFun.ClientExtensions;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;

namespace SparkPostFun.Sending
{
    public static class TemplateExtensions
    {
        public static Eff<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>> CreateTemplate(CreateTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/templates", request, envIO.Token)
                    .MapAsync(msg => ToResponse<TemplateErrorResponse, CreateTemplateResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>> CreateRfc822Template(CreateRfc822Template request)
        {
            return Eff.lift<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/templates", request, envIO.Token)
                    .MapAsync(msg => ToResponse<TemplateErrorResponse, CreateTemplateResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteTemplate(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                (envIO, env) => env.Client.Delete($"/api/{env.Version}/templates/{EscapePath(id)}", envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>> ListTemplates() =>
            ListTemplates(null, null);

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>> ListTemplates(bool? draft, bool? sharedWithSubaccounts)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>>(
                (envIO, env) =>
                {
                    var collection = new NameValueCollection();
                    AddIfNotNull("draft", draft, collection);
                    AddIfNotNull("shared_with_subaccounts", sharedWithSubaccounts, collection);
                    return env.Client.Get<ListTemplatesResponse>(WithQueryString($"/api/{env.Version}/templates", collection), envIO.Token);
                });
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewInlineTemplateResponse>> PreviewInlineTemplate(PreviewInlineTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewInlineTemplateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/utils/content-previewer", request, envIO.Token)
                    .MapAsync(msg => ToResponse<PreviewInlineTemplateResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>> PreviewTemplate(string id, PreviewTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/templates/{EscapePath(id)}/preview", request, envIO.Token)
                    .MapAsync(msg => ToResponse<PreviewTemplateResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>> PreviewTemplate(string id, PreviewTemplate request, bool draft)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>>(
                (envIO, env) => env.Client.Post($"/api/{env.Version}/templates/{EscapePath(id)}/preview?draft={ToApiValue(draft)}", request, envIO.Token)
                    .MapAsync(msg => ToResponse<PreviewTemplateResponse>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> PublishTemplateDraft(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                (envIO, env) => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}", new PublishTemplateDraft(), envIO.Token)
                    .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>> RetrieveTemplate(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>>(
                (envIO, env) => env.Client.Get<RetrieveTemplateResponse>($"/api/{env.Version}/templates/{EscapePath(id)}", envIO.Token)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>> RetrieveTemplate(string id, bool draft)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>>(
                (envIO, env) => env.Client.Get<RetrieveTemplateResponse>($"/api/{env.Version}/templates/{EscapePath(id)}?draft={ToApiValue(draft)}", envIO.Token)
            );
        }

        /// <summary>
        /// Updates the published version of the template directly (update_published=true).
        /// Use <see cref="UpdateTemplateDraft"/> to update the draft instead.
        /// </summary>
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdatePublishedTemplate(string id, UpdatePublishedTemplate request) =>
            UpdatePublishedTemplate(id, request, true);

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdatePublishedTemplate(string id, UpdatePublishedTemplate template, bool updatePublished)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                (envIO, env) => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}?update_published={ToApiValue(updatePublished)}", template, envIO.Token)
                    .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdateTemplateDraft(string id, UpdateTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                (envIO, env) => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}", request, envIO.Token)
                    .MapAsync(msg => ToResponse<Unit>(msg, envIO.Token))
            );
        }

        public static SenderAddress ParseTemplateContentFrom(TemplateContent content)
        {
            return content.From switch
            {
                SenderAddress sender => sender,
                string email => new SenderAddress(email),
                JsonElement { ValueKind: JsonValueKind.String } element => new SenderAddress(element.GetString() ?? string.Empty),
                JsonElement { ValueKind: JsonValueKind.Object } element => new SenderAddress(
                    element.TryGetProperty("email", out var email) ? email.GetString() ?? string.Empty : string.Empty)
                {
                    Name = element.TryGetProperty("name", out var name) ? name.GetString() : null
                },
                _ => new SenderAddress(string.Empty)
            };
        }
    }
}
