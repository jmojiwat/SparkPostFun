using System.Threading.Tasks;
using LanguageExt;
using static SparkPostFun.Infrastructure.NameValueCollectionExtensions;
using static LanguageExt.Prelude;

namespace SparkPostFun.Sending
{
    public static class RecipientValidationExtensions
    {
        public static Eff<SparkPostEnvironment, Either<ErrorResponse, EmailAddressValidationResponse>> 
            EmailAddressValidation(string address)
        {
        return Eff.lift<SparkPostEnvironment, Either<ErrorResponse, EmailAddressValidationResponse>>(
            env => env.Client.Get<EmailAddressValidationResponse>(($"/api/{env.Version}/recipient-validation/single/{EscapePath(address)}"))
            );
        }
    }
}