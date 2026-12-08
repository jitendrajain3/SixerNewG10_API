using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class ScoreModel
{
    public string queryUrl { get; set; }
    public List<Document> doc { get; set; }
}
public class Document
{
    public Datas data { get; set; }
}

public class Datas
{
    public ScoreData score { get; set; }
}

public class ScoreData
{
    public string currentInningsNumber { get; set; }
    public string matchId { get; set; }
    public string matchTitle { get; set; }
    public string matchCommentary { get; set; }
    public List<Innings> innings { get; set; }
    public List<RecentOvers> recentOvers { get; set; }
}

public class Innings
{
    public string teamName { get; set; }
    public string inningsNumber { get; set; }
    public string runs { get; set; }
    public string wickets { get; set; }
    public string overs { get; set; }
    public List<Batsmen> batsmen { get; set; }

}

public class Batsmen
{
    public string BatsmanName { get; set; }
    public string Runs { get; set; }
    public string Balls { get; set; }
    public string Fours { get; set; }
    public string Sixes { get; set; }
    public string StrikeRate { get; set; }
    public bool Active { get; set; }

}

public class RecentOvers
{
    public string overNumber { get; set; }
    public List<string> balls { get; set; }
    public bool isCurrentOver { get; set; }
}
