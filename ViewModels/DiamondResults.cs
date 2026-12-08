using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace BigBossClone.ViewModels.Casino
{
    public class OneDayDiamondResults
    {
        public OneDayDiamondResults()
        {
            PlayerA = new CardsBlock();
            PlayerB = new CardsBlock();
        }
        public string RoundId { get; set; }
        public string Winner { get; set; }
        public CardsBlock PlayerA { get; set; }
        public CardsBlock PlayerB { get; set; }
    }

    public class T20DiamondResults
    {
        public T20DiamondResults()
        {
            PlayerA = new CardsBlock();
            PlayerB = new CardsBlock();
        }

        public string RoundId { get; set; }
        public string Winner { get; set; }
        public CardsBlock PlayerA { get; set; }
        public CardsBlock PlayerB { get; set; }
    }

    public class TestDiamondResults
    {
        public TestDiamondResults()
        {
            PlayerA = new CardsBlock();
            PlayerB = new CardsBlock();
            PlayerC = new CardsBlock();
        }
        public string RoundId { get; set; }
        public string Winner { get; set; }
        public CardsBlock PlayerA { get; set; }
        public CardsBlock PlayerB { get; set; }
        public CardsBlock PlayerC { get; set; }
    }

    public class Lucky7DiamondResults
    {
        public string RoundId { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        public string Colour { get; set; }
        public string EvenOdd { get; set; }
        public string Card { get; set; }
    }

    public class AB2DiamondResults
    {
        public string RoundId { get; set; }
        public string Winner { get; set; }
        public string IndexCard { get; set; }
        public string PlayerA { get; set; }
        public string PlayerB { get; set; }
    }

    public class DT2020DiamondResults
    {
        public DT2020DiamondResults()
        {
            PlayerA = new CardDetails();
            PlayerB = new CardDetails();
        }

        public string RoundId { get; set; }
        public string Result { get; set; }
        public string IsPair { get; set; }
        public CardDetails PlayerA { get; set; }
        public CardDetails PlayerB { get; set; }
    }

    public class AAADiamondResults
    {
        public string Result { get; set; }
        public string RoundId { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        public string Colour { get; set; }
        public string EvenOdd { get; set; }
        public string Card { get; set; }
        public string Suit { get; set; }
    }

    public class BollyWoodCasinoDiamondResults
    {
        public string Result { get; set; }
        public string RoundId { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }
        public string Colour { get; set; }
        public string EvenOdd { get; set; }
        public string Card { get; set; }
        public string Suit { get; set; }
        public string Type { get; set; }
    }

    public class Card32ADiamondResults
    {
        public string Result { get; set; }
        public string RoundId { get; set; }
        public string Player8 { get; set; }
        public string Player9 { get; set; }
        public string Player10 { get; set; }
        public string Player11 { get; set; }
    }


    public class CommonDiamondResults
    {
        public string RoundId { get; set; }
        public string Winner { get; set; }
        public string Competition { get; set; }
    }

    public class CardsBlock
    {
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
    }

    public class ResultData
    {
        public string RoundId { get; set; }
        public string Winner { get; set; }
    }

    public class ResultList
    {
        public ResultList()
        {
            ResultData = new List<ResultData>();
        }
        public List<ResultData> ResultData { get; set; }
    }

    public class CardDetails
    {
        public string CardName { get; set; }
        public string CardType { get; set; }
        public string Colour { get; set; }
        public string EvenOdd { get; set; }
        public string Card { get; set; }
        public string Suit { get; set; }
    }
}