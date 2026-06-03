using Lab2.Distributions;

namespace Lab2.ImEx.PortClasses
{
    public class SessionData
    {
        public List<DistributionData> Session { get; set; }

        public SessionData()
        {
            Session = new List<DistributionData>();
        }

        public void AddData(DistributionData data)
        {
            Session.Add(data);
        }

        public void ClearSession()
        {
            Session.Clear();
        }
    }
}
