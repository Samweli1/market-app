using System.ComponentModel.DataAnnotations;

namespace Auth.Infrastructure.Options;

public sealed class DbOptions
{
    public const string SectionName = "ConnectionStrings";
    
    [Required(AllowEmptyStrings = false, ErrorMessage = "Connection string 'AuthDb' is required.")] 
        public string AuthDb {get; init;} = string.Empty;
}