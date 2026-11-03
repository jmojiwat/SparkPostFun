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
                env => env.Client.Post($"/api/{env.Version}/templates", request)
                    .MapAsync(ToResponse<TemplateErrorResponse, CreateTemplateResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>> CreateRfc822Template(CreateRfc822Template request)
        {
            return Eff.lift<SparkPostEnvironment, Either<TemplateErrorResponse, CreateTemplateResponse>>(
                env => env.Client.Post($"/api/{env.Version}/templates", request)
                    .MapAsync(ToResponse<TemplateErrorResponse, CreateTemplateResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> DeleteTemplate(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                env => env.Client.Delete($"/api/{env.Version}/templates/{EscapePath(id)}")
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>> ListTemplates() =>
            ListTemplates(null, null);

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>> ListTemplates(bool? draft, bool? sharedWithSubaccounts)
        {
            var collection = new NameValueCollection();
            AddIfNotNull("draft", draft, collection);
            AddIfNotNull("shared_with_subaccounts", sharedWithSubaccounts, collection);

            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, ListTemplatesResponse>>(
                env => env.Client.Get<ListTemplatesResponse>(WithQueryString($"/api/{env.Version}/templates", collection))
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewInlineTemplateResponse>> PreviewInlineTemplate(PreviewInlineTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewInlineTemplateResponse>>(
                env => env.Client.Post($"/api/{env.Version}/utils/content-previewer", request)
                    .MapAsync(ToResponse<PreviewInlineTemplateResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>> PreviewTemplate(string id, PreviewTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>>(
                env => env.Client.Post($"/api/{env.Version}/templates/{EscapePath(id)}/preview", request)
                    .MapAsync(ToResponse<PreviewTemplateResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>> PreviewTemplate(string id, PreviewTemplate request, bool draft)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, PreviewTemplateResponse>>(
                env => env.Client.Post($"/api/{env.Version}/templates/{EscapePath(id)}/preview?draft={ToApiValue(draft)}", request)
                    .MapAsync(ToResponse<PreviewTemplateResponse>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> PublishTemplateDraft(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                env => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}", new PublishTemplateDraft())
                    .MapAsync(ToResponse<Unit>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>> RetrieveTemplate(string id)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>>(
                env => env.Client.Get<RetrieveTemplateResponse>($"/api/{env.Version}/templates/{EscapePath(id)}")
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>> RetrieveTemplate(string id, bool draft)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, RetrieveTemplateResponse>>(
                env => env.Client.Get<RetrieveTemplateResponse>($"/api/{env.Version}/templates/{EscapePath(id)}?draft={ToApiValue(draft)}")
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
                env => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}?update_published={ToApiValue(updatePublished)}", template)
                    .MapAsync(ToResponse<Unit>)
            );
        }

        public static Eff<SparkPostEnvironment, Either<ErrorResponse, Unit>> UpdateTemplateDraft(string id, UpdateTemplate request)
        {
            return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, Unit>>(
                env => env.Client.Put($"/api/{env.Version}/templates/{EscapePath(id)}", request)
                    .MapAsync(ToResponse<Unit>)
            );
        }

        public static SenderAddress ParseTemplateContentFrom(TemplateContent content)
        {
            return content.From switch
            {
                SenderAddress sender => sender,
                string email => new SenderAddress(email),
                JsonElement { ValueKind: JsonValueKind.String } element => new SenderAddress(element.GetString()),
                JsonElement { ValueKind: JsonValueKind.Object } element => new SenderAddress(
                    element.TryGetProperty("email", out var email) ? email.GetString() : string.Empty)
                {
                    Name = element.TryGetProperty("name", out var name) ? name.GetString() : null
                },
                _ => new SenderAddress(string.Empty)
            };
        }
    }
}
