using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class fairModel
{
    public List<Market> market { get; set; }
    public List<Sessions> session { get; set; }
    public List<Market> bookMakerMarket { get; set; }
    public string commentary { get; set; }
}
public class Events
{
    public string SelectionId { get; set; }
    public string RunnerName { get; set; }
    public string LayPrice1 { get; set; }
    public string LaySize1 { get; set; }
    public string LayPrice2 { get; set; }
    public string LaySize2 { get; set; }
    public string LayPrice3 { get; set; }
    public string LaySize3 { get; set; }
    public string BackPrice1 { get; set; }
    public string BackSize1 { get; set; }
    public string BackPrice2 { get; set; }
    public string BackSize2 { get; set; }
    public string BackPrice3 { get; set; }
    public string BackSize3 { get; set; }
}

public class Market
{
    public string marketId { get; set; }

    public string priceStatus { get; set; }
    public List<Events> events { get; set; }
}

public class Sessions
{
    public string SelectionId { get; set; }
    public string RunnerName { get; set; }
    public string LayPrice1 { get; set; }
    public string LaySize1 { get; set; }
    public string BackPrice1 { get; set; }
    public string BackSize1 { get; set; }
    public string GameStatus { get; set; } 
    public string FinalStatus { get; set; }
    public bool isActive { get; set; }
    public double min { get; set; }
    public double max { get; set; }

}

public class Team1
{
    public string score { get; set; }
    public string RR { get; set; }
    public string over { get; set; }
}

public class Team2
{
    public string score { get; set; }
    public string RR { get; set; }
    public string over { get; set; }
}

public class Score
{
    public Team1 Team1 { get; set; }
    public Team2 Team2 { get; set; }
    public string comm { get; set; }
}

