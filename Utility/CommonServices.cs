using BigBossClone.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using BigBossClone.ViewModels.Casino;

namespace BigBossClone.Utility
{
    public class CommonServices
    {
        public static async Task<RootObjects> getMatchOddsAndInPlay(string MarketIds)
        {
            try
            {
                //var URL = "http://www.betfair.com.au/www/sports/exchange/readonly/v1/bymarket?_ak=nzIFcwyWhrlwYMrh&alt=json&currencyCode=USD&locale=en&marketIds=" + MarketIds + "&rollupLimit=25&rollupModel=STAKE&types=MARKET_STATE%2CRUNNER_STATE%2CRUNNER_EXCHANGE_PRICES_BEST%2CRUNNER_DESCRIPTION";
                //var URL = "http://platinumbet.in/AjaxSession.asmx/getMatchOddsAndInPlay?MarketIds=" + MarketIds;
                var URL = "https://world.jetnew.co/AjaxSession.asmx/getMatchOddsAndInPlay?MarketIds=" + MarketIds;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<RootObjects>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<fairModel> GetMyMarket(string spID, string mktID, string eventID)
        {
            try
            {
                var URL= "https://4exch.wizardnew.com/api/MatchOdds/GetOddslite/4/" + mktID + "/" + eventID;
                //var URL= "https://alldata.wizardnew.com/api/MatchOdds/GetOddslite/4/" + mktID + "/" + eventID;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<fairModel>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<fairModel> GetBookMakerMarket(string spID, string mktID, string eventID)
        {
            try
            {
                var URL = "https://4exch.wizardnew.com/api/MatchOdds/GetOddslite/4/" + mktID + "/" + eventID;
                //var URL = "https://alldata.wizardnew.com/api/MatchOdds/GetOddslite/4/" + mktID + "/" + eventID;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<fairModel>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<ScoreModel> GetCricketScore(string eventID)
        {
            try
            {
                var URL = "https://lmt.fn.sportradar.com/common/en/Etc:UTC/cricket/get_scorecard/" +  eventID;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<ScoreModel>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                ScoreModel model = new ScoreModel();
                return model;
            }
        }

        public static async Task<DaimondModel3.Custome.Oneday.Example> GetTeenPattiOddsOneDay()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoOneDay";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.Oneday.Example>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.Oneday.Example();
                }
                else
                {
                    foreach (var item in str.data.bf)
                    {
                        if (item.b1 == "98.00")
                        {
                            item.b1 = "95";
                        }

                        if (item.l1 == "98.00")
                        {
                            item.l1 = "95";
                        }
                    }
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.Oneday.Example();
            }
        }

        public static async Task<DaimondModel3.Custome.T20.Example> GetTeenPattiOddsT20()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoT20";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.T20.Example>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.T20.Example();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.T20.Example();
            }
        }

        public static async Task<DaimondModel3.Custome.Test.Example> GetTeenPattiOddsTest()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoTest";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.Test.Example>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.Test.Example();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.Test.Example();
            }
        }

        public static async Task<DaimondModel.MyModels.Example> GetTeenPattiOddsTestCustom()
        {

            DaimondModel.MyModels.Example obj = new DaimondModel.MyModels.Example();
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoTest";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = Newtonsoft.Json.JsonConvert.DeserializeObject<DaimondModel2.Custome.Test.Example>(res, settings);

                DaimondModel.MyModels.Detail d = new DaimondModel.MyModels.Detail();
                DaimondModel.MyModels.Lastresult rst = new DaimondModel.MyModels.Lastresult();
                List<DaimondModel.MyModels.Runner> lstr = new List<DaimondModel.MyModels.Runner>();

                if (str != null && str.data != null && str.data.t1 != null)
                {
                    d.roundId = str.data.t1[0].mid;
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = str.data.t1[0].autotime;
                    d.Competition = "test";

                    var cc = str.data.t1[0];

                    foreach (var item in str.data.t2.Where(x => x.nation == "Winner").ToList())
                    {
                        DaimondModel.MyModels.Runner rTiger = new DaimondModel.MyModels.Runner()
                        {
                            backprice = item.trate.ToString(),
                            nation = "Tiger", //item.nation,
                            status = Convert.ToBoolean(item.tstatus) == true ? "1" : "0",
                            backsize = "10000",
                            layprice = "",
                            laysize = "",
                            srno = 1
                        };
                        lstr.Add(rTiger);

                        DaimondModel.MyModels.Runner rLion = new DaimondModel.MyModels.Runner()
                        {
                            backprice = item.lrate.ToString(),
                            nation = "Lion", //item.nation,
                            status = Convert.ToBoolean(item.lstatus) == true ? "1" : "0",
                            backsize = "10000",
                            layprice = "",
                            laysize = "",
                            srno = 2
                        };
                        lstr.Add(rLion);

                        DaimondModel.MyModels.Runner rDragon = new DaimondModel.MyModels.Runner()
                        {
                            backprice = item.drate.ToString(),
                            nation = "Dragon", //item.nation,
                            status = Convert.ToBoolean(item.dstatus) == true ? "1" : "0",
                            backsize = "10000",
                            layprice = "",
                            laysize = "",
                            srno = 3
                        };
                        lstr.Add(rDragon);
                    }

                    if (lstr.Count > 0)
                    {
                        var r1 = lstr.FirstOrDefault(x => x.srno == 1);
                        if (r1 != null)
                        {
                            r1.c1 = "<img src='/images/cards/" + cc.C1 + ".png'>";
                            r1.c2 = "<img src='/images/cards/" + cc.C2 + ".png'>";
                            r1.c3 = "<img src='/images/cards/" + cc.C3 + ".png'>";
                        }

                        var r2 = lstr.FirstOrDefault(x => x.srno == 2);
                        if (r2 != null)
                        {
                            r2.c1 = "<img src='/images/cards/" + cc.C4 + ".png'>";
                            r2.c2 = "<img src='/images/cards/" + cc.C5 + ".png'>";
                            r2.c3 = "<img src='/images/cards/" + cc.C6 + ".png'>";
                        }

                        var r3 = lstr.FirstOrDefault(x => x.srno == 3);
                        if (r3 != null)
                        {
                            r3.c1 = "<img src='/images/cards/" + cc.C7 + ".png'>";
                            r3.c2 = "<img src='/images/cards/" + cc.C8 + ".png'>";
                            r3.c3 = "<img src='/images/cards/" + cc.C9 + ".png'>";
                        }
                    }
                }
                else
                {
                    d.roundId = "0";
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = "0";
                    d.Competition = "test";
                }

                obj.detail = d;
                obj.lastresult = rst;
                obj.runner = lstr;
                return obj;
            }
            catch (Exception ex)
            {
                return new DaimondModel.MyModels.Example();
            }
        }

        public static async Task<DaimondModel3.Custome.Lucky7.Luck7Model> GetTeenPattiOddsLucky7()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoLucky";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.Lucky7.Luck7Model>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.Lucky7.Luck7Model();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.Lucky7.Luck7Model();
            }
        }

        public static async Task<DaimondModel3.Custome.Lucky7B.Luck7BModel> GetTeenPattiOddsLucky7B()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoLuckyB";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.Lucky7B.Luck7BModel>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.Lucky7B.Luck7BModel();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.Lucky7B.Luck7BModel();
            }
        }


        public static async Task<DaimondModel.MyModels.Example> GetTeenPattiOddsLucky7Custom()
        {

            DaimondModel.MyModels.Example obj = new DaimondModel.MyModels.Example();
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoLucky";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel2.Custome.Lucky7.Luck7Model>(res, settings);

                DaimondModel.MyModels.Detail d = new DaimondModel.MyModels.Detail();
                DaimondModel.MyModels.Lastresult rst = new DaimondModel.MyModels.Lastresult();
                List<DaimondModel.MyModels.Runner> lstr = new List<DaimondModel.MyModels.Runner>();

                if (str != null && str.data != null && str.data.t1 != null)
                {
                    d.roundId = str.data.t1[0].mid;
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = str.data.t1[0].autotime;
                    d.Competition = "lucky7";

                    var cc = str.data.t1[0];
                    int i = 1;
                    foreach (var item in str.data.t2.Where(x => x.sid == "1" || x.sid == "2").ToList())
                    {
                        DaimondModel.MyModels.Runner r = new DaimondModel.MyModels.Runner()
                        {
                            backprice = "1.98",
                            nation = item.nat,
                            status = item.gstatus,
                            backsize = "10000",
                            layprice = "",
                            laysize = "",
                            srno = i
                        };
                        i++;
                        lstr.Add(r);
                    }
                    DaimondModel.MyModels.Runner r3 = new DaimondModel.MyModels.Runner()
                    {
                        backprice = "2.94",
                        nation = "Draw",
                        status = "1",
                        backsize = "10000",
                        layprice = "",
                        laysize = "",
                        srno = 3
                    };
                    if (lstr.Count > 0)
                    {
                        lstr.Add(r3);
                        var r1 = lstr.FirstOrDefault(x => x.srno == 1);
                        if (r1 != null)
                        {
                            r1.c1 = "<img src='/images/cards/" + cc.C1 + ".png'>";

                        }
                    }

                }
                else
                {
                    d.roundId = "0";
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = "0";
                    d.Competition = "lucky7";
                }
                obj.lastresult = rst;
                obj.runner = lstr;
                obj.detail = d;
                
                return obj;
            }
            catch (Exception ex)
            {
                return new DaimondModel.MyModels.Example() ;
            }
        }

        public static async Task<DaimondModel3.Custome.AB2.Model> GetTeenPattiOddsAB2()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoAB";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.AB2.Model>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.AB2.Model();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.AB2.Model();
            }
        }

        public static async Task<DaimondModel.MyModels.Example> GetTeenPattiOddsAB2Custom()
        {

            DaimondModel.MyModels.Example obj = new DaimondModel.MyModels.Example();
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoAB";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel2.Custome.AB2.Model>(res, settings);
                DaimondModel.MyModels.Detail d = new DaimondModel.MyModels.Detail();
                DaimondModel.MyModels.Lastresult rst = new DaimondModel.MyModels.Lastresult();
                List<DaimondModel.MyModels.Runner> lstr = new List<DaimondModel.MyModels.Runner>();

                if (str != null && str.data != null && str.data.t1 != null)
                {
                    d.roundId = str.data.t1[0].mid;
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = str.data.t1[0].autotime;
                    d.Competition = "ab2";

                    var cc = str.data.t1[0];
                    int i = 1;
                    foreach (var item in str.data.t2.Where(x => x.sid == "2" || x.sid == "5").ToList())
                    {
                        DaimondModel.MyModels.Runner r = new DaimondModel.MyModels.Runner()
                        {
                            backprice = "1.98",
                            nation = (i == 1 ? "andar" : "bahar"),
                            status = item.gstatus,
                            backsize = "10000",
                            layprice = "",
                            laysize = "",
                            srno = i
                        };
                        i++;
                        lstr.Add(r);
                    }
                    d.cardindex = "";
                    var cards = cc.Cards.Split(',');

                    List<string> mcy = new List<string>();
                    List<string> mcy2 = new List<string>();
                    int c = 1;

                    for (int p = 1; p < cards.Length - 1; p++)
                    {
                        if (cards[p] != "1")
                        {
                            if (c % 2 == 0)
                            {
                                mcy.Add("<img src='/images/cards/" + cards[p] + ".png'>");
                            }
                            else
                            {
                                mcy2.Add("<img src='/images/cards/" + cards[p] + ".png'>");
                            }
                        }
                        c++;
                    }

                    if (cards.Length >= 1)
                    {
                        if (cards[0] != "1")
                        {
                            d.cardindexmain = "<img src='/images/cards/" + cards[0] + ".png'>";
                        }
                    }


                    d.cardindex = string.Join(",", mcy);
                    d.cardindex2 = string.Join(",", mcy2);
                }
                else
                {
                    d.roundId = "0";
                    d.Sport = "TeenPatti";
                    d.SportID = 5;
                    d.autotime = "0";
                    d.Competition = "ab2";
                }
                obj.lastresult = rst;
                obj.runner = lstr;
                obj.detail = d;
                
                return obj;
            }
            catch (Exception ex)
            {
                return new DaimondModel.MyModels.Example();
            }
        }

        public static async Task<DaimondModel3.Custome.DragonTiger2020.Example> GetTeenPattiOddsDT2020()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoDT2020";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.DragonTiger2020.Example>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.DragonTiger2020.Example();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.DragonTiger2020.Example();
            }
        }

        public static async Task<DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel> GetTeenPattiOddsAmarAkbarAnthony()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoAmarAkbarAnthony";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.AAA.AmarAkbarAnthonyModel();
            }
        }

        public static async Task<DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel> GetTeenPattiOddsBollyWoodCasino()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoBollyWoodCasino";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.BollyWood.BollyWoodCasinoModel();
            }
        }

        public static async Task<DaimondModel3.Custome.Card32A.Card32AModel> GetTeenPattiOddsCard32A()
        {
            try
            {
                var URL = "http://casnew.jetnew.co/api/matchodds/casinoCard32A";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DaimondModel3.Custome.Card32A.Card32AModel>(res, settings);
                if (str == null)
                {
                    str = new DaimondModel3.Custome.Card32A.Card32AModel();
                }
                return str;
            }
            catch (Exception ex)
            {
                return new DaimondModel3.Custome.Card32A.Card32AModel();
            }
        }


        public static async Task<CasinoResult> GetTeenPattiResultOneDay()
        {
            try
            {
                var URL = "http://cas.jetnew.co/api/matchodds/casinoResult/OneDay";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultT20()
        {
            try
            {
                var URL = "http://cas.jetnew.co/api/matchodds/casinoResult/T20";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultTest()
        {
            try
            {
                var URL = "http://cas.jetnew.co/api/matchodds/casinoResult/DTL";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultLucky7()
        {
            try
            {
                var URL = "http://cas.jetnew.co/api/matchodds/casinoResult/Lucky7";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultLucky7B()
        {
            try
            {
                var URL = "https://casresult.jetnew.co/api/matchodds/casinoResult/Lucky7B";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultAB2()
        {
            try
            {
                var URL = "http://cas.jetnew.co/api/matchodds/casinoResult/AndarBhar";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultDT2020()
        {
            try
            {
                var URL = "https://casresult.jetnew.co/api/matchodds/casinoResult/DT2020";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultAmarAkbarAnthony()
        {
            try
            {
                var URL = "https://casresult.jetnew.co/api/matchodds/casinoResult/AMARAKBARANTHONY";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultBollyWoodCasino()
        {
            try
            {
                var URL = "https://casresult.jetnew.co/api/matchodds/casinoResult/BOLLYWOODCASINO";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public static async Task<CasinoResult> GetTeenPattiResultCard32A()
        {
            try
            {
                var URL = "https://casresult.jetnew.co/api/matchodds/casinoResult/CARD32A";
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<CasinoResult>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public static async Task<OneDayDiamondResults> GetTeenPattiCardsDetailsOneDay(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetOneDayResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<OneDayDiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<T20DiamondResults> GetTeenPattiCardsDetailsT20(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetT20Result?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<T20DiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<TestDiamondResults> GetTeenPattiCardsDetailsTest(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetTestResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<TestDiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<Lucky7DiamondResults> GetTeenPattiCardsDetailsLucky7(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetLucky7Result?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<Lucky7DiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<Lucky7DiamondResults> GetTeenPattiCardsDetailsLucky7B(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetLucky7BResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<Lucky7DiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<AB2DiamondResults> GetTeenPattiCardsDetailsAB2(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetAB2Result?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<AB2DiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<DT2020DiamondResults> GetTeenPattiCardsDetailsDT2020(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetDT2020Result?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<DT2020DiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<AAADiamondResults> GetTeenPattiCardsDetailsAmarAkbarAnthony(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetAmarAkbarAnthonyResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<AAADiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<BollyWoodCasinoDiamondResults> GetTeenPattiCardsDetailsBollyWoodCasino(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetBollyWoodCasinoResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<BollyWoodCasinoDiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static async Task<Card32ADiamondResults> GetTeenPattiCardsDetailsCard32A(string RoundId)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetCard32AResult?RoundId=" + RoundId;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<Card32ADiamondResults>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public static async Task<ResultList> GetTeenPattiResultsList(string Date, string Competition)
        {
            try
            {
                var URL = "http://98bih.jetnew.co/AjaxSession.asmx/GetResultList?Date=" + Date + "&Competition=" + Competition;
                string res = await CallServices.GetResponce(URL);
                var settings = new JsonSerializerSettings { Formatting = Formatting.None };
                var str = JsonConvert.DeserializeObject<ResultList>(res, settings);
                return str;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
