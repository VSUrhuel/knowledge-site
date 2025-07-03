using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Lurnyx.Services.ServiceModels
{
    /// <summary>
    /// Represents a single new resource being added, which can be a file or a URL, with metadata.
    /// </summary>
    public class NewResourceInputViewModel
    {
        [AllowNull]
        public string Name { get; set; }
        
        [AllowNull]
        public IFormFile File { get; set; } = null;

        [Url]
        [AllowNull]
        public string Url { get; set; } = "";

        [StringLength(15)]
        [AllowNull]
        public string Metadata { get; set; } = null;
    }
}