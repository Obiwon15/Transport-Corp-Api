using System.Collections.Generic;

namespace LME.Core.Entities
{
    public class State : Entity
    {
        public string Name { get; set; }
        public ICollection<Terminal> Terminals { get; set; }
        public int RegionId { get; set; }
        public Region Region { get; set; }
        public string MappedId { get; set; }
    }
}
