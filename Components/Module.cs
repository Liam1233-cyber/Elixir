using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elixir.Components
{
    public class Module
    {
        public string? Title { get; set; }
        public string? Tooltip { get; set; }
        public bool Toggled { get; set; }
        public bool IsToggleable { get; set; }
        public Action? Action { get; set; }
        public Action? DisableAction { get; set; }
    }
}
