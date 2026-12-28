using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signio.API.Models
{
    public static class Constants
    {
        public const String MATCHPATTERN = @"[ ]{2,}";
        public const String MATCHPATTERNNULLS = @"null";
        public const String REPLACEMENTPATTERN = @"";
        public const String REPLACEMENTPATTERNNULLS = "\"\"";
    }
}
