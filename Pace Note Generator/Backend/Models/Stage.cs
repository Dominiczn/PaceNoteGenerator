using System;
using System.Collections.Generic;
using System.Text;

namespace Pace_Note_Generator.Backend.Models
{
    public class Stage
    {
        public int StageId { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Distance { get; set; }

        public string DistanceText { get { return $"{Distance / 1000.0:0.0} km"; } }
    }
}
