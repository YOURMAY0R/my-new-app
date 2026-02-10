using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Models
{
    public class PaginationItem
    {
        public string Display { get; set; }  // e.g., "1", "...", "<", ">"
        public int? Page { get; set; }       // null for non-page items like "..."
        public bool IsEllipsis => Display == "...";
        public bool IsNavigation => Display == "<" || Display == ">";
    }

}
