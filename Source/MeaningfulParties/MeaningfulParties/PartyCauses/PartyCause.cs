using Verse;

namespace MeaningfulParties.PartyCauses
{
    public class PartyCause
    {
        public int Day { get; set; }
        public PartyCauseDef Def { get; set; }
        public Map OriginMap { get; set; }

        public object Target { get; set; }
        public object Target2 { get; set; }

        public PartyCause(int day, PartyCauseDef def)
        {
            Day = day;
            Def = def;
        }

        public bool IsDuplicateOf(PartyCause otherCause) =>
            Def.defName == otherCause.Def.defName
            && OriginMap == otherCause.OriginMap
            && Target == otherCause.Target
            && Target2 == otherCause.Target2;
    }
}