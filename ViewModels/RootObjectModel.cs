using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BigBossClone.ViewModels
{
    [Serializable]
    public class AvailableToBack
    {
        public double price { get; set; }
        public double size { get; set; }
    }

    [Serializable]
    public class AvailableToLay
    {
        public double price { get; set; }
        public double size { get; set; }
    }

    [Serializable]
    public class Description
    {
        public string runnerName { get; set; }
    }

    [Serializable]
    public class State2
    {
        public int sortPriority { get; set; }
        public string status { get; set; }
    }

    [Serializable]

    public class Exchange
    {
        public List<AvailableToBack> availableToBack { get; set; }
        public List<AvailableToLay> availableToLay { get; set; }
    }

    [Serializable]
    public class State
    {
        public int sortPriority { get; set; }
        public double lastPriceTraded { get; set; }

        public int betDelay { get; set; }
        public bool bspReconciled { get; set; }
        public bool complete { get; set; }
        public bool inplay { get; set; }
        public int numberOfWinners { get; set; }
        public int numberOfRunners { get; set; }
        public int numberOfActiveRunners { get; set; }
        public DateTime lastMatchTime { get; set; }
        public double totalMatched { get; set; }
        public double totalAvailable { get; set; }
        public bool crossMatching { get; set; }
        public bool runnersVoidable { get; set; }
        public long version { get; set; }
        public string status { get; set; }
    }

    [Serializable]
    public class Runneres
    {
        public int selectionId { get; set; }
        public double handicap { get; set; }
        public Description description { get; set; }
        public State2 state { get; set; }
        public Exchange exchange { get; set; }
    }

    [Serializable]
    public class MarketNode
    {
        public string marketId { get; set; }
        public bool isMarketDataDelayed { get; set; }
        public State state { get; set; }
        public List<Runneres> runners { get; set; }
        public bool isMarketDataVirtual { get; set; }
    }

    [Serializable]
    public class EventNode
    {
        public int eventId { get; set; }
        public List<MarketNode> marketNodes { get; set; }
    }

    [Serializable]
    public class EventTypes
    {
        public int eventTypeId { get; set; }
        public List<EventNode> eventNodes { get; set; }
    }

    [Serializable]
    public class RootObjects
    {
        public string currencyCode { get; set; }
        public List<EventTypes> eventTypes { get; set; }
        public bool indicative { get; set; }
    }

}
