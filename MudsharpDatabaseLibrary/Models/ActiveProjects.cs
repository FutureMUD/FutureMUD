using System;
using System.Collections.Generic;

namespace MudSharp.Models
{
    public partial class ActiveProject
    {
        public ActiveProject()
        {
            ActiveProjectLabours = new HashSet<ActiveProjectLabour>();
            ActiveProjectMaterials = new HashSet<ActiveProjectMaterial>();
            Characters = new HashSet<Character>();
            ProjectLabourQueues = new HashSet<ProjectLabourQueue>();
        }

        public long Id { get; set; }
        public long ProjectId { get; set; }
        public int ProjectRevisionNumber { get; set; }
        public long CurrentPhaseId { get; set; }
        public long? CharacterId { get; set; }
        public long? RoomId { get; set; }
		public int RoomLayer { get; set; }
		public decimal? RoutePosition { get; set; }
		public string CompletionCheckpoint { get; set; }
        public long? PaymentCurrencyId { get; set; }

        public virtual Room Room { get; set; }
        public virtual Character Character { get; set; }
        public virtual ProjectPhase CurrentPhase { get; set; }
        public virtual Currency PaymentCurrency { get; set; }
        public virtual Project Project { get; set; }
        public virtual AgricultureProjectContext AgricultureProjectContext { get; set; }
        public virtual ICollection<ActiveProjectLabour> ActiveProjectLabours { get; set; }
        public virtual ICollection<ActiveProjectMaterial> ActiveProjectMaterials { get; set; }
        public virtual ICollection<Character> Characters { get; set; }
        public virtual ICollection<ProjectLabourQueue> ProjectLabourQueues { get; set; }
    }
}
