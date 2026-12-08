using BigBossClone.Enums;
using BigBossClone.JWT;
using BigBossClone.Services;
using BigBossClone.Utility;
using BigBossClone.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;

namespace BigBossClone.Controllers
{
    public class CasinoController : BaseController
    {
        private readonly ICasinoServices _casinoService;
        private readonly ILogger<CasinoController> _logger;

        public CasinoController(ICasinoServices casinoService, ILogger<CasinoController> logger)
        {
            _casinoService = casinoService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoBetReport")]
        public async Task<IActionResult> GetCasinoBetReport([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCasinoBetReportReqModel model = new GetCasinoBetReportReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoBetReportReqModel>(data);

                    var casinoBetData = _casinoService.GetCasinoBetReport(User.GetUserIdOfLoginUser(), model);

                    CasinoBetReportList objCasinoBetReportList = new CasinoBetReportList();
                    CasinoBetReportDetails objCasinoBetReportDetails = new CasinoBetReportDetails();

                    decimal sumTotal = 0, sumPF = 0;

                    if (casinoBetData != null)
                    {
                        if (casinoBetData.Tables.Count > 0)
                        {
                            if (casinoBetData.Tables[0] != null)
                            {
                                if (casinoBetData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < casinoBetData.Tables[0].Rows.Count; i++)
                                    {
                                        objCasinoBetReportDetails = new CasinoBetReportDetails();
                                        objCasinoBetReportDetails.UserName = casinoBetData.Tables[0].Rows[i]["UserName"].ToString();
                                        objCasinoBetReportDetails.EventId = casinoBetData.Tables[0].Rows[i]["Match"].ToString();
                                        objCasinoBetReportDetails.Market = casinoBetData.Tables[0].Rows[i]["Team"].ToString();
                                        objCasinoBetReportDetails.Rate = casinoBetData.Tables[0].Rows[i]["Rate"].ToString();
                                        objCasinoBetReportDetails.Amount = casinoBetData.Tables[0].Rows[i]["Amount"].ToString();
                                        objCasinoBetReportDetails.ProfitLoss = casinoBetData.Tables[0].Rows[i]["ProfitLoss"].ToString();
                                        objCasinoBetReportDetails.Won = casinoBetData.Tables[0].Rows[i]["Winner"].ToString();
                                        objCasinoBetReportDetails.Date = casinoBetData.Tables[0].Rows[i]["DateCreation"].ToString();

                                        objCasinoBetReportList.casinoBetReportDetails.Add(objCasinoBetReportDetails);

                                        // Add Sum 
                                        sumTotal += Convert.ToDecimal(casinoBetData.Tables[0].Rows[i]["Amount"].ToString());
                                        sumPF += Convert.ToDecimal(casinoBetData.Tables[0].Rows[i]["ProfitLoss"].ToString());
                                    }
                                }
                                objCasinoBetReportList.AmountTotal = sumTotal.ToString();
                                objCasinoBetReportList.ProfitLossTotal = sumPF.ToString();
                            }
                        }
                    }
                    response = Ok(new { Data = objCasinoBetReportList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMSPMDCasino_ADM")]
        public async Task<IActionResult> GetMSPMDCasino_ADM([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCasinoMSPMDReqModel model = new GetCasinoMSPMDReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoMSPMDReqModel>(data);

                    if (!string.IsNullOrEmpty(model.CDate))
                    {
                        var PLMSPMDData = _casinoService.GetMSPMDCasinoData(User.GetUserTypeOfLoginUser().ToUpper(), User.GetUserIdOfLoginUser(), model.CDate, model.CompetetionList, model.UserList);
                        var UserListDS = _casinoService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                        MSPMDCasinoList_PL ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();
                        MSPMDCasinoList_DL ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();
                        MSPMDCasinoList_MDL ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                        MSPMDCasinoList_ADL ObjMSPMDCasinoList_ADL = new MSPMDCasinoList_ADL();
                        MSPMDCasinoList_SBA ObjMSPMDCasinoList_SBA = new MSPMDCasinoList_SBA();
                        MSPMDCasinoList_ADM ObjMSPMDCasinoList_ADM = new MSPMDCasinoList_ADM();


                        List<MSPMDCasinoList_PL> MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();
                        List<MSPMDCasinoList_DL> MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                        List<MSPMDCasinoList_MDL> MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();
                        List<MSPMDCasinoList_ADL> MSPMDCasinoList_ADL = new List<MSPMDCasinoList_ADL>();
                        List<MSPMDCasinoList_SBA> MSPMDCasinoList_SBA = new List<MSPMDCasinoList_SBA>();
                        List<MSPMDCasinoList_ADM> MSPMDCasinoList_ADM = new List<MSPMDCasinoList_ADM>();


                        decimal ADMTotal_CasinoAmount = 0, ADMTotal_ClientComm = 0, ADMTotal_FinalAmt = 0,
                                               ADMTotal_Comm_DL = 0, ADMTotal_NetAmt_DL = 0, ADMTotal_ShareAmt_DL = 0, ADMTotal_Final_DL = 0,
                                               ADMTotal_Comm_MDL = 0, ADMTotal_NetAmt_MDL = 0, ADMTotal_ShareAmt_MDL = 0, ADMTotal_Final_MDL = 0,
                                               ADMTotal_Comm_ADL = 0, ADMTotal_NetAmt_ADL = 0, ADMTotal_ShareAmt_ADL = 0, ADMTotal_Final_ADL = 0,
                                               ADMTotal_Comm_SBA = 0, ADMTotal_NetAmt_SBA = 0, ADMTotal_ShareAmt_SBA = 0, ADMTotal_Final_SBA = 0,
                                               ADMTotal_Comm_ADM = 0, ADMTotal_NetAmt_ADM = 0, ADMTotal_ShareAmt_ADM = 0, ADMTotal_Final_ADM = 0;

                        foreach (DataRow row in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDCasinoList_SBA = new MSPMDCasinoList_SBA();
                            MSPMDCasinoList_ADL = new List<MSPMDCasinoList_ADL>();

                            DataRow[] DRAdl = UserListDS.Tables[1].Select("MasterId = '" + row["UserId"] + "'");
                            decimal SBATotal_CasinoAmount = 0, SBATotal_ClientComm = 0, SBATotal_FinalAmt = 0,
                                                SBATotal_Comm_DL = 0, SBATotal_NetAmt_DL = 0, SBATotal_ShareAmt_DL = 0, SBATotal_Final_DL = 0,
                                                SBATotal_Comm_MDL = 0, SBATotal_NetAmt_MDL = 0, SBATotal_ShareAmt_MDL = 0, SBATotal_Final_MDL = 0,
                                                SBATotal_Comm_ADL = 0, SBATotal_NetAmt_ADL = 0, SBATotal_ShareAmt_ADL = 0, SBATotal_Final_ADL = 0,
                                                SBATotal_Comm_SBA = 0, SBATotal_NetAmt_SBA = 0, SBATotal_ShareAmt_SBA = 0, SBATotal_Final_SBA = 0,
                                                SBATotal_Comm_ADM = 0, SBATotal_NetAmt_ADM = 0, SBATotal_ShareAmt_ADM = 0, SBATotal_Final_ADM = 0;

                            foreach (DataRow row1 in DRAdl)
                            {
                                ObjMSPMDCasinoList_ADL = new MSPMDCasinoList_ADL();
                                MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();
                                DataRow[] DRMdl = UserListDS.Tables[2].Select("MasterId = '" + row1["UserId"] + "'");
                                decimal ADLTotal_CasinoAmount = 0, ADLTotal_ClientComm = 0, ADLTotal_FinalAmt = 0,
                                                ADLTotal_Comm_DL = 0, ADLTotal_NetAmt_DL = 0, ADLTotal_ShareAmt_DL = 0, ADLTotal_Final_DL = 0,
                                                ADLTotal_Comm_MDL = 0, ADLTotal_NetAmt_MDL = 0, ADLTotal_ShareAmt_MDL = 0, ADLTotal_Final_MDL = 0,
                                                ADLTotal_Comm_ADL = 0, ADLTotal_NetAmt_ADL = 0, ADLTotal_ShareAmt_ADL = 0, ADLTotal_Final_ADL = 0,
                                                ADLTotal_Comm_SBA = 0, ADLTotal_NetAmt_SBA = 0, ADLTotal_ShareAmt_SBA = 0, ADLTotal_Final_SBA = 0,
                                                ADLTotal_Comm_ADM = 0, ADLTotal_NetAmt_ADM = 0, ADLTotal_ShareAmt_ADM = 0, ADLTotal_Final_ADM = 0;

                                foreach (DataRow row2 in DRMdl)
                                {
                                    ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                                    MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                                    DataRow[] DRDl = UserListDS.Tables[3].Select("MasterId = '" + row2["UserId"] + "'");

                                    decimal MDLTotal_CasinoAmount = 0, MDLTotal_ClientComm = 0, MDLTotal_FinalAmt = 0,
                                                MDLTotal_Comm_DL = 0, MDLTotal_NetAmt_DL = 0, MDLTotal_ShareAmt_DL = 0, MDLTotal_Final_DL = 0,
                                                MDLTotal_Comm_MDL = 0, MDLTotal_NetAmt_MDL = 0, MDLTotal_ShareAmt_MDL = 0, MDLTotal_Final_MDL = 0,
                                                MDLTotal_Comm_ADL = 0, MDLTotal_NetAmt_ADL = 0, MDLTotal_ShareAmt_ADL = 0, MDLTotal_Final_ADL = 0,
                                                MDLTotal_Comm_SBA = 0, MDLTotal_NetAmt_SBA = 0, MDLTotal_ShareAmt_SBA = 0, MDLTotal_Final_SBA = 0,
                                                MDLTotal_Comm_ADM = 0, MDLTotal_NetAmt_ADM = 0, MDLTotal_ShareAmt_ADM = 0, MDLTotal_Final_ADM = 0;


                                    foreach (DataRow row3 in DRDl)
                                    {
                                        ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();

                                        MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();

                                        DataTable dt = new DataTable();
                                        dt = PLMSPMDData.Tables[0].Clone();
                                        DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                        foreach (DataRow dr in result)
                                        {
                                            object[] rowClient = dr.ItemArray;
                                            dt.Rows.Add(rowClient);
                                        }

                                        if (dt.Rows.Count > 0)
                                        {
                                            decimal DLTotal_CasinoAmount = 0, DLTotal_ClientComm = 0, DLTotal_FinalAmt = 0,
                                                DLTotal_Comm_DL = 0, DLTotal_NetAmt_DL = 0, DLTotal_ShareAmt_DL = 0, DLTotal_Final_DL = 0,
                                                DLTotal_Comm_MDL = 0, DLTotal_NetAmt_MDL = 0, DLTotal_ShareAmt_MDL = 0, DLTotal_Final_MDL = 0,
                                                DLTotal_Comm_ADL = 0, DLTotal_NetAmt_ADL = 0, DLTotal_ShareAmt_ADL = 0, DLTotal_Final_ADL = 0,
                                                DLTotal_Comm_SBA = 0, DLTotal_NetAmt_SBA = 0, DLTotal_ShareAmt_SBA = 0, DLTotal_Final_SBA = 0,
                                                DLTotal_Comm_ADM = 0, DLTotal_NetAmt_ADM = 0, DLTotal_ShareAmt_ADM = 0, DLTotal_Final_ADM = 0;

                                            for (int i = 0; i < dt.Rows.Count; i++)
                                            {
                                                ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();


                                                ObjMSPMDCasinoList_PL.Client = dt.Rows[i]["Name"].ToString();
                                                ObjMSPMDCasinoList_PL.CasinoAmount = dt.Rows[i]["MPF"].ToString();
                                                // PL Section
                                                ObjMSPMDCasinoList_PL.ClientComm = dt.Rows[i]["MCO"].ToString();
                                                ObjMSPMDCasinoList_PL.FinalAmt = dt.Rows[i]["TOTAL_PL"].ToString();
                                                // DL Section
                                                ObjMSPMDCasinoList_PL.Comm_DL = dt.Rows[i]["MCOP"].ToString();
                                                ObjMSPMDCasinoList_PL.NetAmt_DL = dt.Rows[i]["TOTAL_DL"].ToString();
                                                ObjMSPMDCasinoList_PL.ShareAmt_DL = dt.Rows[i]["DL"].ToString();
                                                ObjMSPMDCasinoList_PL.Final_DL = dt.Rows[i]["MDL"].ToString();
                                                // MDL Section
                                                ObjMSPMDCasinoList_PL.Comm_MDL = dt.Rows[i]["MCOSA"].ToString();
                                                ObjMSPMDCasinoList_PL.NetAmt_MDL = dt.Rows[i]["TOTAL_SA"].ToString();
                                                ObjMSPMDCasinoList_PL.ShareAmt_MDL = dt.Rows[i]["DL_SA"].ToString();
                                                ObjMSPMDCasinoList_PL.Final_MDL = dt.Rows[i]["MDL_SA"].ToString();
                                                // ADL Section
                                                ObjMSPMDCasinoList_PL.Comm_ADL = dt.Rows[i]["MCOMA"].ToString();
                                                ObjMSPMDCasinoList_PL.NetAmt_ADL = dt.Rows[i]["TOTAL_MA"].ToString();
                                                ObjMSPMDCasinoList_PL.ShareAmt_ADL = dt.Rows[i]["DL_MA"].ToString();
                                                ObjMSPMDCasinoList_PL.Final_ADL = dt.Rows[i]["MDL_MA"].ToString();
                                                // SBA Section
                                                ObjMSPMDCasinoList_PL.Comm_SBA = dt.Rows[i]["MCOSBA"].ToString();
                                                ObjMSPMDCasinoList_PL.NetAmt_SBA = dt.Rows[i]["TOTAL_SBA"].ToString();
                                                ObjMSPMDCasinoList_PL.ShareAmt_SBA = dt.Rows[i]["DL_SBA"].ToString();
                                                ObjMSPMDCasinoList_PL.Final_SBA = dt.Rows[i]["MDL_SBA"].ToString();
                                                // ADM Section
                                                ObjMSPMDCasinoList_PL.Comm_ADM = dt.Rows[i]["MCOADM"].ToString();
                                                ObjMSPMDCasinoList_PL.NetAmt_ADM = dt.Rows[i]["TOTAL_ADM"].ToString();
                                                ObjMSPMDCasinoList_PL.ShareAmt_ADM = dt.Rows[i]["DL_ADM"].ToString();
                                                ObjMSPMDCasinoList_PL.Final_ADM = dt.Rows[i]["MDL_ADM"].ToString();


                                                DLTotal_CasinoAmount += Convert.ToDecimal(dt.Rows[i]["MPF"].ToString());
                                                // PL Section
                                                DLTotal_ClientComm += Convert.ToDecimal(dt.Rows[i]["MCO"].ToString());
                                                DLTotal_FinalAmt += Convert.ToDecimal(dt.Rows[i]["TOTAL_PL"].ToString());
                                                // DL Section
                                                DLTotal_Comm_DL += Convert.ToDecimal(dt.Rows[i]["MCOP"].ToString());
                                                DLTotal_NetAmt_DL += Convert.ToDecimal(dt.Rows[i]["TOTAL_DL"].ToString());
                                                DLTotal_ShareAmt_DL += Convert.ToDecimal(dt.Rows[i]["DL"].ToString());
                                                DLTotal_Final_DL += Convert.ToDecimal(dt.Rows[i]["MDL"].ToString());
                                                // MDL Section
                                                DLTotal_Comm_MDL += Convert.ToDecimal(dt.Rows[i]["MCOSA"].ToString());
                                                DLTotal_NetAmt_MDL += Convert.ToDecimal(dt.Rows[i]["TOTAL_SA"].ToString());
                                                DLTotal_ShareAmt_MDL += Convert.ToDecimal(dt.Rows[i]["DL_SA"].ToString());
                                                DLTotal_Final_MDL += Convert.ToDecimal(dt.Rows[i]["MDL_SA"].ToString());
                                                // ADL Section
                                                DLTotal_Comm_ADL += Convert.ToDecimal(dt.Rows[i]["MCOMA"].ToString());
                                                DLTotal_NetAmt_ADL += Convert.ToDecimal(dt.Rows[i]["TOTAL_MA"].ToString());
                                                DLTotal_ShareAmt_ADL += Convert.ToDecimal(dt.Rows[i]["DL_MA"].ToString());
                                                DLTotal_Final_ADL += Convert.ToDecimal(dt.Rows[i]["MDL_MA"].ToString());
                                                // SBA Section
                                                DLTotal_Comm_SBA += Convert.ToDecimal(dt.Rows[i]["MCOSBA"].ToString());
                                                DLTotal_NetAmt_SBA += Convert.ToDecimal(dt.Rows[i]["TOTAL_SBA"].ToString());
                                                DLTotal_ShareAmt_SBA += Convert.ToDecimal(dt.Rows[i]["DL_SBA"].ToString());
                                                DLTotal_Final_SBA += Convert.ToDecimal(dt.Rows[i]["MDL_SBA"].ToString());
                                                // ADM Section
                                                DLTotal_Comm_ADM += Convert.ToDecimal(dt.Rows[i]["MCOADM"].ToString());
                                                DLTotal_NetAmt_ADM += Convert.ToDecimal(dt.Rows[i]["TOTAL_ADM"].ToString());
                                                DLTotal_ShareAmt_ADM += Convert.ToDecimal(dt.Rows[i]["DL_ADM"].ToString());
                                                DLTotal_Final_ADM += Convert.ToDecimal(dt.Rows[i]["MDL_ADM"].ToString());


                                                MSPMDCasinoList_PL.Add(ObjMSPMDCasinoList_PL);
                                            }

                                            if (MSPMDCasinoList_PL.Count > 0)
                                            {
                                                ObjMSPMDCasinoList_DL.AgentCode = row3["UserName"].ToString();
                                                ObjMSPMDCasinoList_DL.AgentName = row3["Name"].ToString();

                                                ObjMSPMDCasinoList_DL.Total_CasinoAmount = DLTotal_CasinoAmount.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ClientComm = DLTotal_ClientComm.ToString();
                                                ObjMSPMDCasinoList_DL.Total_FinalAmt = DLTotal_FinalAmt.ToString();

                                                ObjMSPMDCasinoList_DL.Total_Comm_DL = DLTotal_Comm_DL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_NetAmt_DL = DLTotal_NetAmt_DL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ShareAmt_DL = DLTotal_ShareAmt_DL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_Final_DL = DLTotal_Final_DL.ToString();

                                                ObjMSPMDCasinoList_DL.Total_Comm_MDL = DLTotal_Comm_MDL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_NetAmt_MDL = DLTotal_NetAmt_MDL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ShareAmt_MDL = DLTotal_ShareAmt_MDL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_Final_MDL = DLTotal_Final_MDL.ToString();

                                                ObjMSPMDCasinoList_DL.Total_Comm_ADL = DLTotal_Comm_ADL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_NetAmt_ADL = DLTotal_NetAmt_ADL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ShareAmt_ADL = DLTotal_ShareAmt_ADL.ToString();
                                                ObjMSPMDCasinoList_DL.Total_Final_ADL = DLTotal_Final_ADL.ToString();

                                                ObjMSPMDCasinoList_DL.Total_Comm_SBA = DLTotal_Comm_SBA.ToString();
                                                ObjMSPMDCasinoList_DL.Total_NetAmt_SBA = DLTotal_NetAmt_SBA.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ShareAmt_SBA = DLTotal_ShareAmt_SBA.ToString();
                                                ObjMSPMDCasinoList_DL.Total_Final_SBA = DLTotal_Final_SBA.ToString();

                                                ObjMSPMDCasinoList_DL.Total_Comm_ADM = DLTotal_Comm_ADM.ToString();
                                                ObjMSPMDCasinoList_DL.Total_NetAmt_ADM = DLTotal_NetAmt_ADM.ToString();
                                                ObjMSPMDCasinoList_DL.Total_ShareAmt_ADM = DLTotal_ShareAmt_ADM.ToString();
                                                ObjMSPMDCasinoList_DL.Total_Final_ADM = DLTotal_Final_ADM.ToString();

                                                ObjMSPMDCasinoList_DL.MSPMDCasino_PL = MSPMDCasinoList_PL;
                                                MSPMDCasinoList_DL.Add(ObjMSPMDCasinoList_DL);
                                            }

                                            MDLTotal_CasinoAmount += DLTotal_CasinoAmount;
                                            MDLTotal_ClientComm += DLTotal_ClientComm;
                                            MDLTotal_FinalAmt += DLTotal_FinalAmt;

                                            MDLTotal_Comm_DL += DLTotal_Comm_DL;
                                            MDLTotal_NetAmt_DL += DLTotal_NetAmt_DL;
                                            MDLTotal_ShareAmt_DL += DLTotal_ShareAmt_DL;
                                            MDLTotal_Final_DL += DLTotal_Final_DL;

                                            MDLTotal_Comm_MDL += DLTotal_Comm_MDL;
                                            MDLTotal_NetAmt_MDL += DLTotal_NetAmt_MDL;
                                            MDLTotal_ShareAmt_MDL += DLTotal_ShareAmt_MDL;
                                            MDLTotal_Final_MDL += DLTotal_Final_MDL;

                                            MDLTotal_Comm_ADL += DLTotal_Comm_ADL;
                                            MDLTotal_NetAmt_ADL += DLTotal_NetAmt_ADL;
                                            MDLTotal_ShareAmt_ADL += DLTotal_ShareAmt_ADL;
                                            MDLTotal_Final_ADL += DLTotal_Final_ADL;

                                            MDLTotal_Comm_SBA += DLTotal_Comm_SBA;
                                            MDLTotal_NetAmt_SBA += DLTotal_NetAmt_SBA;
                                            MDLTotal_ShareAmt_SBA += DLTotal_ShareAmt_SBA;
                                            MDLTotal_Final_SBA += DLTotal_Final_SBA;

                                            MDLTotal_Comm_ADM += DLTotal_Comm_ADM;
                                            MDLTotal_NetAmt_ADM += DLTotal_NetAmt_ADM;
                                            MDLTotal_ShareAmt_ADM += DLTotal_ShareAmt_ADM;
                                            MDLTotal_Final_ADM += DLTotal_Final_ADM;
                                        }

                                    }
                                    if (MSPMDCasinoList_DL.Count > 0)
                                    {
                                        ObjMSPMDCasinoList_MDL.SAgentCode = row2["UserName"].ToString();
                                        ObjMSPMDCasinoList_MDL.SAgentName = row2["Name"].ToString();

                                        ObjMSPMDCasinoList_MDL.Total_CasinoAmount = MDLTotal_CasinoAmount.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ClientComm = MDLTotal_ClientComm.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_FinalAmt = MDLTotal_FinalAmt.ToString();

                                        ObjMSPMDCasinoList_MDL.Total_Comm_DL = MDLTotal_Comm_DL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_NetAmt_DL = MDLTotal_NetAmt_DL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ShareAmt_DL = MDLTotal_ShareAmt_DL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_Final_DL = MDLTotal_Final_DL.ToString();

                                        ObjMSPMDCasinoList_MDL.Total_Comm_MDL = MDLTotal_Comm_MDL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_NetAmt_MDL = MDLTotal_NetAmt_MDL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ShareAmt_MDL = MDLTotal_ShareAmt_MDL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_Final_MDL = MDLTotal_Final_MDL.ToString();

                                        ObjMSPMDCasinoList_MDL.Total_Comm_ADL = MDLTotal_Comm_ADL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_NetAmt_ADL = MDLTotal_NetAmt_ADL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ShareAmt_ADL = MDLTotal_ShareAmt_ADL.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_Final_ADL = MDLTotal_Final_ADL.ToString();

                                        ObjMSPMDCasinoList_MDL.Total_Comm_SBA = MDLTotal_Comm_SBA.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_NetAmt_SBA = MDLTotal_NetAmt_SBA.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ShareAmt_SBA = MDLTotal_ShareAmt_SBA.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_Final_SBA = MDLTotal_Final_SBA.ToString();

                                        ObjMSPMDCasinoList_MDL.Total_Comm_ADM = MDLTotal_Comm_ADM.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_NetAmt_ADM = MDLTotal_NetAmt_ADM.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_ShareAmt_ADM = MDLTotal_ShareAmt_ADM.ToString();
                                        ObjMSPMDCasinoList_MDL.Total_Final_ADM = MDLTotal_Final_ADM.ToString();


                                        ObjMSPMDCasinoList_MDL.MSPMDCasino_DL = MSPMDCasinoList_DL;
                                        MSPMDCasinoList_MDL.Add(ObjMSPMDCasinoList_MDL);
                                    }

                                    ADLTotal_CasinoAmount += MDLTotal_CasinoAmount;
                                    ADLTotal_ClientComm += MDLTotal_ClientComm;
                                    ADLTotal_FinalAmt += MDLTotal_FinalAmt;

                                    ADLTotal_Comm_DL += MDLTotal_Comm_DL;
                                    ADLTotal_NetAmt_DL += MDLTotal_NetAmt_DL;
                                    ADLTotal_ShareAmt_DL += MDLTotal_ShareAmt_DL;
                                    ADLTotal_Final_DL += MDLTotal_Final_DL;

                                    ADLTotal_Comm_MDL += MDLTotal_Comm_MDL;
                                    ADLTotal_NetAmt_MDL += MDLTotal_NetAmt_MDL;
                                    ADLTotal_ShareAmt_MDL += MDLTotal_ShareAmt_MDL;
                                    ADLTotal_Final_MDL += MDLTotal_Final_MDL;

                                    ADLTotal_Comm_ADL += MDLTotal_Comm_ADL;
                                    ADLTotal_NetAmt_ADL += MDLTotal_NetAmt_ADL;
                                    ADLTotal_ShareAmt_ADL += MDLTotal_ShareAmt_ADL;
                                    ADLTotal_Final_ADL += MDLTotal_Final_ADL;

                                    ADLTotal_Comm_SBA += MDLTotal_Comm_SBA;
                                    ADLTotal_NetAmt_SBA += MDLTotal_NetAmt_SBA;
                                    ADLTotal_ShareAmt_SBA += MDLTotal_ShareAmt_SBA;
                                    ADLTotal_Final_SBA += MDLTotal_Final_SBA;

                                    ADLTotal_Comm_ADM += MDLTotal_Comm_ADM;
                                    ADLTotal_NetAmt_ADM += MDLTotal_NetAmt_ADM;
                                    ADLTotal_ShareAmt_ADM += MDLTotal_ShareAmt_ADM;
                                    ADLTotal_Final_ADM += MDLTotal_Final_ADM;

                                }
                                if (MSPMDCasinoList_MDL.Count > 0)
                                {
                                    ObjMSPMDCasinoList_ADL.MSPMDCasino_MDL = MSPMDCasinoList_MDL;
                                    ObjMSPMDCasinoList_ADL.AdminCode = row1["UserName"].ToString();
                                    ObjMSPMDCasinoList_ADL.AdminName = row1["Name"].ToString();

                                    ObjMSPMDCasinoList_ADL.Total_CasinoAmount = ADLTotal_CasinoAmount.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ClientComm = ADLTotal_ClientComm.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_FinalAmt = ADLTotal_FinalAmt.ToString();

                                    ObjMSPMDCasinoList_ADL.Total_Comm_DL = ADLTotal_Comm_DL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_NetAmt_DL = ADLTotal_NetAmt_DL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ShareAmt_DL = ADLTotal_ShareAmt_DL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_Final_DL = ADLTotal_Final_DL.ToString();

                                    ObjMSPMDCasinoList_ADL.Total_Comm_MDL = ADLTotal_Comm_MDL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_NetAmt_MDL = ADLTotal_NetAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ShareAmt_MDL = ADLTotal_ShareAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_Final_MDL = ADLTotal_Final_MDL.ToString();

                                    ObjMSPMDCasinoList_ADL.Total_Comm_ADL = ADLTotal_Comm_ADL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_NetAmt_ADL = ADLTotal_NetAmt_ADL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ShareAmt_ADL = ADLTotal_ShareAmt_ADL.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_Final_ADL = ADLTotal_Final_ADL.ToString();

                                    ObjMSPMDCasinoList_ADL.Total_Comm_SBA = ADLTotal_Comm_SBA.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_NetAmt_SBA = ADLTotal_NetAmt_SBA.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ShareAmt_SBA = ADLTotal_ShareAmt_SBA.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_Final_SBA = ADLTotal_Final_SBA.ToString();

                                    ObjMSPMDCasinoList_ADL.Total_Comm_ADM = ADLTotal_Comm_ADM.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_NetAmt_ADM = ADLTotal_NetAmt_ADM.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_ShareAmt_ADM = ADLTotal_ShareAmt_ADM.ToString();
                                    ObjMSPMDCasinoList_ADL.Total_Final_ADM = ADLTotal_Final_ADM.ToString();


                                    MSPMDCasinoList_ADL.Add(ObjMSPMDCasinoList_ADL);
                                }

                                SBATotal_CasinoAmount += ADLTotal_CasinoAmount;
                                SBATotal_ClientComm += ADLTotal_ClientComm;
                                SBATotal_FinalAmt += ADLTotal_FinalAmt;
                                SBATotal_Comm_DL += ADLTotal_Comm_DL;
                                SBATotal_NetAmt_DL += ADLTotal_NetAmt_DL;
                                SBATotal_ShareAmt_DL += ADLTotal_ShareAmt_DL;
                                SBATotal_Final_DL += ADLTotal_Final_DL;
                                SBATotal_Comm_MDL += ADLTotal_Comm_MDL;
                                SBATotal_NetAmt_MDL += ADLTotal_NetAmt_MDL;
                                SBATotal_ShareAmt_MDL += ADLTotal_ShareAmt_MDL;
                                SBATotal_Final_MDL += ADLTotal_Final_MDL;
                                SBATotal_Comm_ADL += ADLTotal_Comm_ADL;
                                SBATotal_NetAmt_ADL += ADLTotal_NetAmt_ADL;
                                SBATotal_ShareAmt_ADL += ADLTotal_ShareAmt_ADL;
                                SBATotal_Final_ADL += ADLTotal_Final_ADL;
                                SBATotal_Comm_SBA += ADLTotal_Comm_SBA;
                                SBATotal_NetAmt_SBA += ADLTotal_NetAmt_SBA;
                                SBATotal_ShareAmt_SBA += ADLTotal_ShareAmt_SBA;
                                SBATotal_Final_SBA += ADLTotal_Final_SBA;
                                SBATotal_Comm_ADM += ADLTotal_Comm_ADM;
                                SBATotal_NetAmt_ADM += ADLTotal_NetAmt_ADM;
                                SBATotal_ShareAmt_ADM += ADLTotal_ShareAmt_ADM;
                                SBATotal_Final_ADM += ADLTotal_Final_ADM;

                            }
                            if (MSPMDCasinoList_ADL.Count > 0)
                            {
                                ObjMSPMDCasinoList_SBA.MSPMDCasino_ADL = MSPMDCasinoList_ADL;
                                ObjMSPMDCasinoList_SBA.SBACode = row["UserName"].ToString();
                                ObjMSPMDCasinoList_SBA.SBAName = row["Name"].ToString();

                                ObjMSPMDCasinoList_SBA.Total_CasinoAmount = SBATotal_CasinoAmount.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ClientComm = SBATotal_ClientComm.ToString();
                                ObjMSPMDCasinoList_SBA.Total_FinalAmt = SBATotal_FinalAmt.ToString();

                                ObjMSPMDCasinoList_SBA.Total_Comm_DL = SBATotal_Comm_DL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_NetAmt_DL = SBATotal_NetAmt_DL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ShareAmt_DL = SBATotal_ShareAmt_DL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_Final_DL = SBATotal_Final_DL.ToString();

                                ObjMSPMDCasinoList_SBA.Total_Comm_MDL = SBATotal_Comm_MDL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_NetAmt_MDL = SBATotal_NetAmt_MDL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ShareAmt_MDL = SBATotal_ShareAmt_MDL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_Final_MDL = SBATotal_Final_MDL.ToString();

                                ObjMSPMDCasinoList_SBA.Total_Comm_ADL = SBATotal_Comm_ADL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_NetAmt_ADL = SBATotal_NetAmt_ADL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ShareAmt_ADL = SBATotal_ShareAmt_ADL.ToString();
                                ObjMSPMDCasinoList_SBA.Total_Final_ADL = SBATotal_Final_ADL.ToString();

                                ObjMSPMDCasinoList_SBA.Total_Comm_SBA = SBATotal_Comm_SBA.ToString();
                                ObjMSPMDCasinoList_SBA.Total_NetAmt_SBA = SBATotal_NetAmt_SBA.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ShareAmt_SBA = SBATotal_ShareAmt_SBA.ToString();
                                ObjMSPMDCasinoList_SBA.Total_Final_SBA = SBATotal_Final_SBA.ToString();

                                ObjMSPMDCasinoList_SBA.Total_Comm_ADM = SBATotal_Comm_ADM.ToString();
                                ObjMSPMDCasinoList_SBA.Total_NetAmt_ADM = SBATotal_NetAmt_ADM.ToString();
                                ObjMSPMDCasinoList_SBA.Total_ShareAmt_ADM = SBATotal_ShareAmt_ADM.ToString();
                                ObjMSPMDCasinoList_SBA.Total_Final_ADM = SBATotal_Final_ADM.ToString();


                                MSPMDCasinoList_SBA.Add(ObjMSPMDCasinoList_SBA);
                            }

                            ADMTotal_CasinoAmount += SBATotal_CasinoAmount;
                            ADMTotal_ClientComm += SBATotal_ClientComm;
                            ADMTotal_FinalAmt += SBATotal_FinalAmt;

                            ADMTotal_Comm_DL += SBATotal_Comm_DL;
                            ADMTotal_NetAmt_DL += SBATotal_NetAmt_DL;
                            ADMTotal_ShareAmt_DL += SBATotal_ShareAmt_DL;
                            ADMTotal_Final_DL += SBATotal_Final_DL;

                            ADMTotal_Comm_MDL += SBATotal_Comm_MDL;
                            ADMTotal_NetAmt_MDL += SBATotal_NetAmt_MDL;
                            ADMTotal_ShareAmt_MDL += SBATotal_ShareAmt_MDL;
                            ADMTotal_Final_MDL += SBATotal_Final_MDL;

                            ADMTotal_Comm_ADL += SBATotal_Comm_ADL;
                            ADMTotal_NetAmt_ADL += SBATotal_NetAmt_ADL;
                            ADMTotal_ShareAmt_ADL += SBATotal_ShareAmt_ADL;
                            ADMTotal_Final_ADL += SBATotal_Final_ADL;

                            ADMTotal_Comm_SBA += SBATotal_Comm_SBA;
                            ADMTotal_NetAmt_SBA += SBATotal_NetAmt_SBA;
                            ADMTotal_ShareAmt_SBA += SBATotal_ShareAmt_SBA;
                            ADMTotal_Final_SBA += SBATotal_Final_SBA;

                            ADMTotal_Comm_ADM += SBATotal_Comm_ADM;
                            ADMTotal_NetAmt_ADM += SBATotal_NetAmt_ADM;
                            ADMTotal_ShareAmt_ADM += SBATotal_ShareAmt_ADM;
                            ADMTotal_Final_ADM += SBATotal_Final_ADM;
                        }
                        if (MSPMDCasinoList_SBA.Count > 0)
                        {
                            ObjMSPMDCasinoList_ADM.MSPMDCasino_SBA = MSPMDCasinoList_SBA;
                            ObjMSPMDCasinoList_ADM.ADMName = User.GetUserNameOfLoginUser().ToString();
                            ObjMSPMDCasinoList_ADM.ADMName = _casinoService.GetName(User.GetUserIdOfLoginUser());


                            ObjMSPMDCasinoList_ADM.Total_CasinoAmount = ADMTotal_CasinoAmount.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ClientComm = ADMTotal_ClientComm.ToString();
                            ObjMSPMDCasinoList_ADM.Total_FinalAmt = ADMTotal_FinalAmt.ToString();

                            ObjMSPMDCasinoList_ADM.Total_Comm_DL = ADMTotal_Comm_DL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_NetAmt_DL = ADMTotal_NetAmt_DL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ShareAmt_DL = ADMTotal_ShareAmt_DL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_Final_DL = ADMTotal_Final_DL.ToString();

                            ObjMSPMDCasinoList_ADM.Total_Comm_MDL = ADMTotal_Comm_MDL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_NetAmt_MDL = ADMTotal_NetAmt_MDL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ShareAmt_MDL = ADMTotal_ShareAmt_MDL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_Final_MDL = ADMTotal_Final_MDL.ToString();

                            ObjMSPMDCasinoList_ADM.Total_Comm_ADL = ADMTotal_Comm_ADL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_NetAmt_ADL = ADMTotal_NetAmt_ADL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ShareAmt_ADL = ADMTotal_ShareAmt_ADL.ToString();
                            ObjMSPMDCasinoList_ADM.Total_Final_ADL = ADMTotal_Final_ADL.ToString();

                            ObjMSPMDCasinoList_ADM.Total_Comm_SBA = ADMTotal_Comm_SBA.ToString();
                            ObjMSPMDCasinoList_ADM.Total_NetAmt_SBA = ADMTotal_NetAmt_SBA.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ShareAmt_SBA = ADMTotal_ShareAmt_SBA.ToString();
                            ObjMSPMDCasinoList_ADM.Total_Final_SBA = ADMTotal_Final_SBA.ToString();

                            ObjMSPMDCasinoList_ADM.Total_Comm_ADM = ADMTotal_Comm_ADM.ToString();
                            ObjMSPMDCasinoList_ADM.Total_NetAmt_ADM = ADMTotal_NetAmt_ADM.ToString();
                            ObjMSPMDCasinoList_ADM.Total_ShareAmt_ADM = ADMTotal_ShareAmt_ADM.ToString();
                            ObjMSPMDCasinoList_ADM.Total_Final_ADM = ADMTotal_Final_ADM.ToString();


                        }
                        response = Ok(new { Data = ObjMSPMDCasinoList_ADM, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMSPMDCasino_SBA")]
        public async Task<IActionResult> GetMSPMDCasino_SBA([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCasinoMSPMDReqModel model = new GetCasinoMSPMDReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoMSPMDReqModel>(data);

                    if (!string.IsNullOrEmpty(model.CDate))
                    {
                        var PLMSPMDData = _casinoService.GetMSPMDCasinoData(User.GetUserTypeOfLoginUser().ToUpper(), User.GetUserIdOfLoginUser(), model.CDate, model.CompetetionList, model.UserList);

                        var UserListDS = _casinoService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        MSPMDCasinoList_PL ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();
                        MSPMDCasinoList_DL ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();
                        MSPMDCasinoList_MDL ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                        MSPMDCasinoList_ADL ObjMSPMDCasinoList_ADL = new MSPMDCasinoList_ADL();
                        MSPMDCasinoList_SBA ObjMSPMDCasinoList_SBA = new MSPMDCasinoList_SBA();


                        List<MSPMDCasinoList_PL> MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();
                        List<MSPMDCasinoList_DL> MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                        List<MSPMDCasinoList_MDL> MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();
                        List<MSPMDCasinoList_ADL> MSPMDCasinoList_ADL = new List<MSPMDCasinoList_ADL>();
                        List<MSPMDCasinoList_SBA> MSPMDCasinoList_SBA = new List<MSPMDCasinoList_SBA>();



                        decimal SBATotal_CasinoAmount = 0, SBATotal_ClientComm = 0, SBATotal_FinalAmt = 0,
                                            SBATotal_Comm_DL = 0, SBATotal_NetAmt_DL = 0, SBATotal_ShareAmt_DL = 0, SBATotal_Final_DL = 0,
                                            SBATotal_Comm_MDL = 0, SBATotal_NetAmt_MDL = 0, SBATotal_ShareAmt_MDL = 0, SBATotal_Final_MDL = 0,
                                            SBATotal_Comm_ADL = 0, SBATotal_NetAmt_ADL = 0, SBATotal_ShareAmt_ADL = 0, SBATotal_Final_ADL = 0,
                                            SBATotal_Comm_SBA = 0, SBATotal_NetAmt_SBA = 0, SBATotal_ShareAmt_SBA = 0, SBATotal_Final_SBA = 0;

                        foreach (DataRow row1 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDCasinoList_ADL = new MSPMDCasinoList_ADL();
                            MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();
                            DataRow[] DRMdl = UserListDS.Tables[1].Select("MasterId = '" + row1["UserId"] + "'");
                            decimal ADLTotal_CasinoAmount = 0, ADLTotal_ClientComm = 0, ADLTotal_FinalAmt = 0,
                                            ADLTotal_Comm_DL = 0, ADLTotal_NetAmt_DL = 0, ADLTotal_ShareAmt_DL = 0, ADLTotal_Final_DL = 0,
                                            ADLTotal_Comm_MDL = 0, ADLTotal_NetAmt_MDL = 0, ADLTotal_ShareAmt_MDL = 0, ADLTotal_Final_MDL = 0,
                                            ADLTotal_Comm_ADL = 0, ADLTotal_NetAmt_ADL = 0, ADLTotal_ShareAmt_ADL = 0, ADLTotal_Final_ADL = 0,
                                            ADLTotal_Comm_SBA = 0, ADLTotal_NetAmt_SBA = 0, ADLTotal_ShareAmt_SBA = 0, ADLTotal_Final_SBA = 0;

                            foreach (DataRow row2 in DRMdl)
                            {
                                ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                                MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                                DataRow[] DRDl = UserListDS.Tables[2].Select("MasterId = '" + row2["UserId"] + "'");

                                decimal MDLTotal_CasinoAmount = 0, MDLTotal_ClientComm = 0, MDLTotal_FinalAmt = 0,
                                            MDLTotal_Comm_DL = 0, MDLTotal_NetAmt_DL = 0, MDLTotal_ShareAmt_DL = 0, MDLTotal_Final_DL = 0,
                                            MDLTotal_Comm_MDL = 0, MDLTotal_NetAmt_MDL = 0, MDLTotal_ShareAmt_MDL = 0, MDLTotal_Final_MDL = 0,
                                            MDLTotal_Comm_ADL = 0, MDLTotal_NetAmt_ADL = 0, MDLTotal_ShareAmt_ADL = 0, MDLTotal_Final_ADL = 0,
                                            MDLTotal_Comm_SBA = 0, MDLTotal_NetAmt_SBA = 0, MDLTotal_ShareAmt_SBA = 0, MDLTotal_Final_SBA = 0;


                                foreach (DataRow row3 in DRDl)
                                {
                                    ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();


                                    MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();

                                    DataTable dt = new DataTable();
                                    dt = PLMSPMDData.Tables[0].Clone();
                                    DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                    foreach (DataRow dr in result)
                                    {
                                        object[] rowClient = dr.ItemArray;
                                        dt.Rows.Add(rowClient);
                                    }

                                    if (dt.Rows.Count > 0)
                                    {
                                        decimal DLTotal_CasinoAmount = 0, DLTotal_ClientComm = 0, DLTotal_FinalAmt = 0,
                                            DLTotal_Comm_DL = 0, DLTotal_NetAmt_DL = 0, DLTotal_ShareAmt_DL = 0, DLTotal_Final_DL = 0,
                                            DLTotal_Comm_MDL = 0, DLTotal_NetAmt_MDL = 0, DLTotal_ShareAmt_MDL = 0, DLTotal_Final_MDL = 0,
                                            DLTotal_Comm_ADL = 0, DLTotal_NetAmt_ADL = 0, DLTotal_ShareAmt_ADL = 0, DLTotal_Final_ADL = 0,
                                            DLTotal_Comm_SBA = 0, DLTotal_NetAmt_SBA = 0, DLTotal_ShareAmt_SBA = 0, DLTotal_Final_SBA = 0;

                                        for (int i = 0; i < dt.Rows.Count; i++)
                                        {
                                            ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();


                                            ObjMSPMDCasinoList_PL.Client = dt.Rows[i]["Name"].ToString();
                                            ObjMSPMDCasinoList_PL.CasinoAmount = dt.Rows[i]["MPF"].ToString();
                                            // PL Section
                                            ObjMSPMDCasinoList_PL.ClientComm = dt.Rows[i]["MCO"].ToString();
                                            ObjMSPMDCasinoList_PL.FinalAmt = dt.Rows[i]["TOTAL_PL"].ToString();
                                            // DL Section
                                            ObjMSPMDCasinoList_PL.Comm_DL = dt.Rows[i]["MCOP"].ToString();
                                            ObjMSPMDCasinoList_PL.NetAmt_DL = dt.Rows[i]["TOTAL_DL"].ToString();
                                            ObjMSPMDCasinoList_PL.ShareAmt_DL = dt.Rows[i]["DL"].ToString();
                                            ObjMSPMDCasinoList_PL.Final_DL = dt.Rows[i]["MDL"].ToString();
                                            // MDL Section
                                            ObjMSPMDCasinoList_PL.Comm_MDL = dt.Rows[i]["MCOSA"].ToString();
                                            ObjMSPMDCasinoList_PL.NetAmt_MDL = dt.Rows[i]["TOTAL_SA"].ToString();
                                            ObjMSPMDCasinoList_PL.ShareAmt_MDL = dt.Rows[i]["DL_SA"].ToString();
                                            ObjMSPMDCasinoList_PL.Final_MDL = dt.Rows[i]["MDL_SA"].ToString();
                                            // ADL Section
                                            ObjMSPMDCasinoList_PL.Comm_ADL = dt.Rows[i]["MCOMA"].ToString();
                                            ObjMSPMDCasinoList_PL.NetAmt_ADL = dt.Rows[i]["TOTAL_MA"].ToString();
                                            ObjMSPMDCasinoList_PL.ShareAmt_ADL = dt.Rows[i]["DL_MA"].ToString();
                                            ObjMSPMDCasinoList_PL.Final_ADL = dt.Rows[i]["MDL_MA"].ToString();
                                            // SBA Section
                                            ObjMSPMDCasinoList_PL.Comm_SBA = dt.Rows[i]["MCOSBA"].ToString();
                                            ObjMSPMDCasinoList_PL.NetAmt_SBA = dt.Rows[i]["TOTAL_SBA"].ToString();
                                            ObjMSPMDCasinoList_PL.ShareAmt_SBA = dt.Rows[i]["DL_SBA"].ToString();
                                            ObjMSPMDCasinoList_PL.Final_SBA = dt.Rows[i]["MDL_SBA"].ToString();


                                            DLTotal_CasinoAmount += Convert.ToDecimal(dt.Rows[i]["MPF"].ToString());
                                            // PL Section
                                            DLTotal_ClientComm += Convert.ToDecimal(dt.Rows[i]["MCO"].ToString());
                                            DLTotal_FinalAmt += Convert.ToDecimal(dt.Rows[i]["TOTAL_PL"].ToString());
                                            // DL Section
                                            DLTotal_Comm_DL += Convert.ToDecimal(dt.Rows[i]["MCOP"].ToString());
                                            DLTotal_NetAmt_DL += Convert.ToDecimal(dt.Rows[i]["TOTAL_DL"].ToString());
                                            DLTotal_ShareAmt_DL += Convert.ToDecimal(dt.Rows[i]["DL"].ToString());
                                            DLTotal_Final_DL += Convert.ToDecimal(dt.Rows[i]["MDL"].ToString());
                                            // MDL Section
                                            DLTotal_Comm_MDL += Convert.ToDecimal(dt.Rows[i]["MCOSA"].ToString());
                                            DLTotal_NetAmt_MDL += Convert.ToDecimal(dt.Rows[i]["TOTAL_SA"].ToString());
                                            DLTotal_ShareAmt_MDL += Convert.ToDecimal(dt.Rows[i]["DL_SA"].ToString());
                                            DLTotal_Final_MDL += Convert.ToDecimal(dt.Rows[i]["MDL_SA"].ToString());
                                            // ADL Section
                                            DLTotal_Comm_ADL += Convert.ToDecimal(dt.Rows[i]["MCOMA"].ToString());
                                            DLTotal_NetAmt_ADL += Convert.ToDecimal(dt.Rows[i]["TOTAL_MA"].ToString());
                                            DLTotal_ShareAmt_ADL += Convert.ToDecimal(dt.Rows[i]["DL_MA"].ToString());
                                            DLTotal_Final_ADL += Convert.ToDecimal(dt.Rows[i]["MDL_MA"].ToString());
                                            // SBA Section
                                            DLTotal_Comm_SBA += Convert.ToDecimal(dt.Rows[i]["MCOSBA"].ToString());
                                            DLTotal_NetAmt_SBA += Convert.ToDecimal(dt.Rows[i]["TOTAL_SBA"].ToString());
                                            DLTotal_ShareAmt_SBA += Convert.ToDecimal(dt.Rows[i]["DL_SBA"].ToString());
                                            DLTotal_Final_SBA += Convert.ToDecimal(dt.Rows[i]["MDL_SBA"].ToString());


                                            MSPMDCasinoList_PL.Add(ObjMSPMDCasinoList_PL);
                                        }

                                        if (MSPMDCasinoList_PL.Count > 0)
                                        {
                                            ObjMSPMDCasinoList_DL.AgentCode = row3["UserName"].ToString();
                                            ObjMSPMDCasinoList_DL.AgentName = row3["Name"].ToString();

                                            ObjMSPMDCasinoList_DL.Total_CasinoAmount = DLTotal_CasinoAmount.ToString();
                                            ObjMSPMDCasinoList_DL.Total_ClientComm = DLTotal_ClientComm.ToString();
                                            ObjMSPMDCasinoList_DL.Total_FinalAmt = DLTotal_FinalAmt.ToString();

                                            ObjMSPMDCasinoList_DL.Total_Comm_DL = DLTotal_Comm_DL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_NetAmt_DL = DLTotal_NetAmt_DL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_ShareAmt_DL = DLTotal_ShareAmt_DL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_Final_DL = DLTotal_Final_DL.ToString();

                                            ObjMSPMDCasinoList_DL.Total_Comm_MDL = DLTotal_Comm_MDL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_NetAmt_MDL = DLTotal_NetAmt_MDL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_ShareAmt_MDL = DLTotal_ShareAmt_MDL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_Final_MDL = DLTotal_Final_MDL.ToString();

                                            ObjMSPMDCasinoList_DL.Total_Comm_ADL = DLTotal_Comm_ADL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_NetAmt_ADL = DLTotal_NetAmt_ADL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_ShareAmt_ADL = DLTotal_ShareAmt_ADL.ToString();
                                            ObjMSPMDCasinoList_DL.Total_Final_ADL = DLTotal_Final_ADL.ToString();

                                            ObjMSPMDCasinoList_DL.Total_Comm_SBA = DLTotal_Comm_SBA.ToString();
                                            ObjMSPMDCasinoList_DL.Total_NetAmt_SBA = DLTotal_NetAmt_SBA.ToString();
                                            ObjMSPMDCasinoList_DL.Total_ShareAmt_SBA = DLTotal_ShareAmt_SBA.ToString();
                                            ObjMSPMDCasinoList_DL.Total_Final_SBA = DLTotal_Final_SBA.ToString();

                                            ObjMSPMDCasinoList_DL.MSPMDCasino_PL = MSPMDCasinoList_PL;
                                            MSPMDCasinoList_DL.Add(ObjMSPMDCasinoList_DL);
                                        }

                                        MDLTotal_CasinoAmount += DLTotal_CasinoAmount;
                                        MDLTotal_ClientComm += DLTotal_ClientComm;
                                        MDLTotal_FinalAmt += DLTotal_FinalAmt;

                                        MDLTotal_Comm_DL += DLTotal_Comm_DL;
                                        MDLTotal_NetAmt_DL += DLTotal_NetAmt_DL;
                                        MDLTotal_ShareAmt_DL += DLTotal_ShareAmt_DL;
                                        MDLTotal_Final_DL += DLTotal_Final_DL;

                                        MDLTotal_Comm_MDL += DLTotal_Comm_MDL;
                                        MDLTotal_NetAmt_MDL += DLTotal_NetAmt_MDL;
                                        MDLTotal_ShareAmt_MDL += DLTotal_ShareAmt_MDL;
                                        MDLTotal_Final_MDL += DLTotal_Final_MDL;

                                        MDLTotal_Comm_ADL += DLTotal_Comm_ADL;
                                        MDLTotal_NetAmt_ADL += DLTotal_NetAmt_ADL;
                                        MDLTotal_ShareAmt_ADL += DLTotal_ShareAmt_ADL;
                                        MDLTotal_Final_ADL += DLTotal_Final_ADL;

                                        MDLTotal_Comm_SBA += DLTotal_Comm_SBA;
                                        MDLTotal_NetAmt_SBA += DLTotal_NetAmt_SBA;
                                        MDLTotal_ShareAmt_SBA += DLTotal_ShareAmt_SBA;
                                        MDLTotal_Final_SBA += DLTotal_Final_SBA;
                                    }

                                }
                                if (MSPMDCasinoList_DL.Count > 0)
                                {
                                    ObjMSPMDCasinoList_MDL.SAgentCode = row2["UserName"].ToString();
                                    ObjMSPMDCasinoList_MDL.SAgentName = row2["Name"].ToString();

                                    ObjMSPMDCasinoList_MDL.Total_CasinoAmount = MDLTotal_CasinoAmount.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_ClientComm = MDLTotal_ClientComm.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_FinalAmt = MDLTotal_FinalAmt.ToString();

                                    ObjMSPMDCasinoList_MDL.Total_Comm_DL = MDLTotal_Comm_DL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_NetAmt_DL = MDLTotal_NetAmt_DL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_ShareAmt_DL = MDLTotal_ShareAmt_DL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_Final_DL = MDLTotal_Final_DL.ToString();

                                    ObjMSPMDCasinoList_MDL.Total_Comm_MDL = MDLTotal_Comm_MDL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_NetAmt_MDL = MDLTotal_NetAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_ShareAmt_MDL = MDLTotal_ShareAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_Final_MDL = MDLTotal_Final_MDL.ToString();

                                    ObjMSPMDCasinoList_MDL.Total_Comm_ADL = MDLTotal_Comm_ADL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_NetAmt_ADL = MDLTotal_NetAmt_ADL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_ShareAmt_ADL = MDLTotal_ShareAmt_ADL.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_Final_ADL = MDLTotal_Final_ADL.ToString();

                                    ObjMSPMDCasinoList_MDL.Total_Comm_SBA = MDLTotal_Comm_SBA.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_NetAmt_SBA = MDLTotal_NetAmt_SBA.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_ShareAmt_SBA = MDLTotal_ShareAmt_SBA.ToString();
                                    ObjMSPMDCasinoList_MDL.Total_Final_SBA = MDLTotal_Final_SBA.ToString();


                                    ObjMSPMDCasinoList_MDL.MSPMDCasino_DL = MSPMDCasinoList_DL;
                                    MSPMDCasinoList_MDL.Add(ObjMSPMDCasinoList_MDL);
                                }

                                ADLTotal_CasinoAmount += MDLTotal_CasinoAmount;
                                ADLTotal_ClientComm += MDLTotal_ClientComm;
                                ADLTotal_FinalAmt += MDLTotal_FinalAmt;

                                ADLTotal_Comm_DL += MDLTotal_Comm_DL;
                                ADLTotal_NetAmt_DL += MDLTotal_NetAmt_DL;
                                ADLTotal_ShareAmt_DL += MDLTotal_ShareAmt_DL;
                                ADLTotal_Final_DL += MDLTotal_Final_DL;

                                ADLTotal_Comm_MDL += MDLTotal_Comm_MDL;
                                ADLTotal_NetAmt_MDL += MDLTotal_NetAmt_MDL;
                                ADLTotal_ShareAmt_MDL += MDLTotal_ShareAmt_MDL;
                                ADLTotal_Final_MDL += MDLTotal_Final_MDL;

                                ADLTotal_Comm_ADL += MDLTotal_Comm_ADL;
                                ADLTotal_NetAmt_ADL += MDLTotal_NetAmt_ADL;
                                ADLTotal_ShareAmt_ADL += MDLTotal_ShareAmt_ADL;
                                ADLTotal_Final_ADL += MDLTotal_Final_ADL;

                                ADLTotal_Comm_SBA += MDLTotal_Comm_SBA;
                                ADLTotal_NetAmt_SBA += MDLTotal_NetAmt_SBA;
                                ADLTotal_ShareAmt_SBA += MDLTotal_ShareAmt_SBA;
                                ADLTotal_Final_SBA += MDLTotal_Final_SBA;

                            }
                            if (MSPMDCasinoList_MDL.Count > 0)
                            {
                                ObjMSPMDCasinoList_ADL.MSPMDCasino_MDL = MSPMDCasinoList_MDL;
                                ObjMSPMDCasinoList_ADL.AdminCode = row1["UserName"].ToString();
                                ObjMSPMDCasinoList_ADL.AdminName = row1["Name"].ToString();

                                ObjMSPMDCasinoList_ADL.Total_CasinoAmount = ADLTotal_CasinoAmount.ToString();
                                ObjMSPMDCasinoList_ADL.Total_ClientComm = ADLTotal_ClientComm.ToString();
                                ObjMSPMDCasinoList_ADL.Total_FinalAmt = ADLTotal_FinalAmt.ToString();

                                ObjMSPMDCasinoList_ADL.Total_Comm_DL = ADLTotal_Comm_DL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_NetAmt_DL = ADLTotal_NetAmt_DL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_ShareAmt_DL = ADLTotal_ShareAmt_DL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_Final_DL = ADLTotal_Final_DL.ToString();

                                ObjMSPMDCasinoList_ADL.Total_Comm_MDL = ADLTotal_Comm_MDL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_NetAmt_MDL = ADLTotal_NetAmt_MDL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_ShareAmt_MDL = ADLTotal_ShareAmt_MDL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_Final_MDL = ADLTotal_Final_MDL.ToString();

                                ObjMSPMDCasinoList_ADL.Total_Comm_ADL = ADLTotal_Comm_ADL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_NetAmt_ADL = ADLTotal_NetAmt_ADL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_ShareAmt_ADL = ADLTotal_ShareAmt_ADL.ToString();
                                ObjMSPMDCasinoList_ADL.Total_Final_ADL = ADLTotal_Final_ADL.ToString();

                                ObjMSPMDCasinoList_ADL.Total_Comm_SBA = ADLTotal_Comm_SBA.ToString();
                                ObjMSPMDCasinoList_ADL.Total_NetAmt_SBA = ADLTotal_NetAmt_SBA.ToString();
                                ObjMSPMDCasinoList_ADL.Total_ShareAmt_SBA = ADLTotal_ShareAmt_SBA.ToString();
                                ObjMSPMDCasinoList_ADL.Total_Final_SBA = ADLTotal_Final_SBA.ToString();


                                MSPMDCasinoList_ADL.Add(ObjMSPMDCasinoList_ADL);
                            }

                            SBATotal_CasinoAmount += ADLTotal_CasinoAmount;
                            SBATotal_ClientComm += ADLTotal_ClientComm;
                            SBATotal_FinalAmt += ADLTotal_FinalAmt;
                            SBATotal_Comm_DL += ADLTotal_Comm_DL;
                            SBATotal_NetAmt_DL += ADLTotal_NetAmt_DL;
                            SBATotal_ShareAmt_DL += ADLTotal_ShareAmt_DL;
                            SBATotal_Final_DL += ADLTotal_Final_DL;
                            SBATotal_Comm_MDL += ADLTotal_Comm_MDL;
                            SBATotal_NetAmt_MDL += ADLTotal_NetAmt_MDL;
                            SBATotal_ShareAmt_MDL += ADLTotal_ShareAmt_MDL;
                            SBATotal_Final_MDL += ADLTotal_Final_MDL;
                            SBATotal_Comm_ADL += ADLTotal_Comm_ADL;
                            SBATotal_NetAmt_ADL += ADLTotal_NetAmt_ADL;
                            SBATotal_ShareAmt_ADL += ADLTotal_ShareAmt_ADL;
                            SBATotal_Final_ADL += ADLTotal_Final_ADL;
                            SBATotal_Comm_SBA += ADLTotal_Comm_SBA;
                            SBATotal_NetAmt_SBA += ADLTotal_NetAmt_SBA;
                            SBATotal_ShareAmt_SBA += ADLTotal_ShareAmt_SBA;
                            SBATotal_Final_SBA += ADLTotal_Final_SBA;

                        }
                        if (MSPMDCasinoList_ADL.Count > 0)
                        {
                            ObjMSPMDCasinoList_SBA.MSPMDCasino_ADL = MSPMDCasinoList_ADL;
                            ObjMSPMDCasinoList_SBA.SBACode = "";
                            ObjMSPMDCasinoList_SBA.SBAName = "";

                            ObjMSPMDCasinoList_SBA.Total_CasinoAmount = SBATotal_CasinoAmount.ToString();
                            ObjMSPMDCasinoList_SBA.Total_ClientComm = SBATotal_ClientComm.ToString();
                            ObjMSPMDCasinoList_SBA.Total_FinalAmt = SBATotal_FinalAmt.ToString();

                            ObjMSPMDCasinoList_SBA.Total_Comm_DL = SBATotal_Comm_DL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_NetAmt_DL = SBATotal_NetAmt_DL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_ShareAmt_DL = SBATotal_ShareAmt_DL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_Final_DL = SBATotal_Final_DL.ToString();

                            ObjMSPMDCasinoList_SBA.Total_Comm_MDL = SBATotal_Comm_MDL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_NetAmt_MDL = SBATotal_NetAmt_MDL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_ShareAmt_MDL = SBATotal_ShareAmt_MDL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_Final_MDL = SBATotal_Final_MDL.ToString();

                            ObjMSPMDCasinoList_SBA.Total_Comm_ADL = SBATotal_Comm_ADL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_NetAmt_ADL = SBATotal_NetAmt_ADL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_ShareAmt_ADL = SBATotal_ShareAmt_ADL.ToString();
                            ObjMSPMDCasinoList_SBA.Total_Final_ADL = SBATotal_Final_ADL.ToString();

                            ObjMSPMDCasinoList_SBA.Total_Comm_SBA = SBATotal_Comm_SBA.ToString();
                            ObjMSPMDCasinoList_SBA.Total_NetAmt_SBA = SBATotal_NetAmt_SBA.ToString();
                            ObjMSPMDCasinoList_SBA.Total_ShareAmt_SBA = SBATotal_ShareAmt_SBA.ToString();
                            ObjMSPMDCasinoList_SBA.Total_Final_SBA = SBATotal_Final_SBA.ToString();


                        }
                        response = Ok(new { Data = ObjMSPMDCasinoList_SBA, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMSPMDCasino_ADL")]
        public async Task<IActionResult> GetMSPMDCasino_ADL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCasinoMSPMDReqModel model = new GetCasinoMSPMDReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoMSPMDReqModel>(data);

                    if (!string.IsNullOrEmpty(model.CDate))
                    {

                        var PLMSPMDData = _casinoService.GetMSPMDCasinoData(User.GetUserTypeOfLoginUser().ToUpper(), User.GetUserIdOfLoginUser(), model.CDate, model.CompetetionList, model.UserList);

                        var UserListDS = _casinoService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                        MSPMDCasinoList_PL ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();
                        MSPMDCasinoList_DL ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();
                        MSPMDCasinoList_MDL ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                        MSPMDCasinoList_ADL ObjMSPMDCasinoList_ADL = new MSPMDCasinoList_ADL();


                        List<MSPMDCasinoList_PL> MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();
                        List<MSPMDCasinoList_DL> MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                        List<MSPMDCasinoList_MDL> MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();
                        List<MSPMDCasinoList_ADL> MSPMDCasinoList_ADL = new List<MSPMDCasinoList_ADL>();

                        decimal ADLTotal_CasinoAmount = 0, ADLTotal_ClientComm = 0, ADLTotal_FinalAmt = 0,
                                        ADLTotal_Comm_DL = 0, ADLTotal_NetAmt_DL = 0, ADLTotal_ShareAmt_DL = 0, ADLTotal_Final_DL = 0,
                                        ADLTotal_Comm_MDL = 0, ADLTotal_NetAmt_MDL = 0, ADLTotal_ShareAmt_MDL = 0, ADLTotal_Final_MDL = 0,
                                        ADLTotal_Comm_ADL = 0, ADLTotal_NetAmt_ADL = 0, ADLTotal_ShareAmt_ADL = 0, ADLTotal_Final_ADL = 0;

                        foreach (DataRow row2 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();
                            MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                            DataRow[] DRDl = UserListDS.Tables[1].Select("MasterId = '" + row2["UserId"] + "'");

                            decimal MDLTotal_CasinoAmount = 0, MDLTotal_ClientComm = 0, MDLTotal_FinalAmt = 0,
                                        MDLTotal_Comm_DL = 0, MDLTotal_NetAmt_DL = 0, MDLTotal_ShareAmt_DL = 0, MDLTotal_Final_DL = 0,
                                        MDLTotal_Comm_MDL = 0, MDLTotal_NetAmt_MDL = 0, MDLTotal_ShareAmt_MDL = 0, MDLTotal_Final_MDL = 0,
                                        MDLTotal_Comm_ADL = 0, MDLTotal_NetAmt_ADL = 0, MDLTotal_ShareAmt_ADL = 0, MDLTotal_Final_ADL = 0;


                            foreach (DataRow row3 in DRDl)
                            {
                                ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();

                                MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();

                                DataTable dt = new DataTable();
                                dt = PLMSPMDData.Tables[0].Clone();
                                DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                                foreach (DataRow dr in result)
                                {
                                    object[] rowClient = dr.ItemArray;
                                    dt.Rows.Add(rowClient);
                                }

                                if (dt.Rows.Count > 0)
                                {
                                    decimal DLTotal_CasinoAmount = 0, DLTotal_ClientComm = 0, DLTotal_FinalAmt = 0,
                                        DLTotal_Comm_DL = 0, DLTotal_NetAmt_DL = 0, DLTotal_ShareAmt_DL = 0, DLTotal_Final_DL = 0,
                                        DLTotal_Comm_MDL = 0, DLTotal_NetAmt_MDL = 0, DLTotal_ShareAmt_MDL = 0, DLTotal_Final_MDL = 0,
                                        DLTotal_Comm_ADL = 0, DLTotal_NetAmt_ADL = 0, DLTotal_ShareAmt_ADL = 0, DLTotal_Final_ADL = 0;

                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();


                                        ObjMSPMDCasinoList_PL.Client = dt.Rows[i]["Name"].ToString();
                                        ObjMSPMDCasinoList_PL.CasinoAmount = dt.Rows[i]["MPF"].ToString();
                                        // PL Section
                                        ObjMSPMDCasinoList_PL.ClientComm = dt.Rows[i]["MCO"].ToString();
                                        ObjMSPMDCasinoList_PL.FinalAmt = dt.Rows[i]["TOTAL_PL"].ToString();
                                        // DL Section
                                        ObjMSPMDCasinoList_PL.Comm_DL = dt.Rows[i]["MCOP"].ToString();
                                        ObjMSPMDCasinoList_PL.NetAmt_DL = dt.Rows[i]["TOTAL_DL"].ToString();
                                        ObjMSPMDCasinoList_PL.ShareAmt_DL = dt.Rows[i]["DL"].ToString();
                                        ObjMSPMDCasinoList_PL.Final_DL = dt.Rows[i]["MDL"].ToString();
                                        // MDL Section
                                        ObjMSPMDCasinoList_PL.Comm_MDL = dt.Rows[i]["MCOSA"].ToString();
                                        ObjMSPMDCasinoList_PL.NetAmt_MDL = dt.Rows[i]["TOTAL_SA"].ToString();
                                        ObjMSPMDCasinoList_PL.ShareAmt_MDL = dt.Rows[i]["DL_SA"].ToString();
                                        ObjMSPMDCasinoList_PL.Final_MDL = dt.Rows[i]["MDL_SA"].ToString();
                                        // ADL Section
                                        ObjMSPMDCasinoList_PL.Comm_ADL = dt.Rows[i]["MCOMA"].ToString();
                                        ObjMSPMDCasinoList_PL.NetAmt_ADL = dt.Rows[i]["TOTAL_MA"].ToString();
                                        ObjMSPMDCasinoList_PL.ShareAmt_ADL = dt.Rows[i]["DL_MA"].ToString();
                                        ObjMSPMDCasinoList_PL.Final_ADL = dt.Rows[i]["MDL_MA"].ToString();


                                        DLTotal_CasinoAmount += Convert.ToDecimal(dt.Rows[i]["MPF"].ToString());
                                        // PL Section
                                        DLTotal_ClientComm += Convert.ToDecimal(dt.Rows[i]["MCO"].ToString());
                                        DLTotal_FinalAmt += Convert.ToDecimal(dt.Rows[i]["TOTAL_PL"].ToString());
                                        // DL Section
                                        DLTotal_Comm_DL += Convert.ToDecimal(dt.Rows[i]["MCOP"].ToString());
                                        DLTotal_NetAmt_DL += Convert.ToDecimal(dt.Rows[i]["TOTAL_DL"].ToString());
                                        DLTotal_ShareAmt_DL += Convert.ToDecimal(dt.Rows[i]["DL"].ToString());
                                        DLTotal_Final_DL += Convert.ToDecimal(dt.Rows[i]["MDL"].ToString());
                                        // MDL Section
                                        DLTotal_Comm_MDL += Convert.ToDecimal(dt.Rows[i]["MCOSA"].ToString());
                                        DLTotal_NetAmt_MDL += Convert.ToDecimal(dt.Rows[i]["TOTAL_SA"].ToString());
                                        DLTotal_ShareAmt_MDL += Convert.ToDecimal(dt.Rows[i]["DL_SA"].ToString());
                                        DLTotal_Final_MDL += Convert.ToDecimal(dt.Rows[i]["MDL_SA"].ToString());
                                        // ADL Section
                                        DLTotal_Comm_ADL += Convert.ToDecimal(dt.Rows[i]["MCOMA"].ToString());
                                        DLTotal_NetAmt_ADL += Convert.ToDecimal(dt.Rows[i]["TOTAL_MA"].ToString());
                                        DLTotal_ShareAmt_ADL += Convert.ToDecimal(dt.Rows[i]["DL_MA"].ToString());
                                        DLTotal_Final_ADL += Convert.ToDecimal(dt.Rows[i]["MDL_MA"].ToString());


                                        MSPMDCasinoList_PL.Add(ObjMSPMDCasinoList_PL);
                                    }

                                    if (MSPMDCasinoList_PL.Count > 0)
                                    {
                                        ObjMSPMDCasinoList_DL.AgentCode = row3["UserName"].ToString();
                                        ObjMSPMDCasinoList_DL.AgentName = row3["Name"].ToString();

                                        ObjMSPMDCasinoList_DL.Total_CasinoAmount = DLTotal_CasinoAmount.ToString();
                                        ObjMSPMDCasinoList_DL.Total_ClientComm = DLTotal_ClientComm.ToString();
                                        ObjMSPMDCasinoList_DL.Total_FinalAmt = DLTotal_FinalAmt.ToString();

                                        ObjMSPMDCasinoList_DL.Total_Comm_DL = DLTotal_Comm_DL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_NetAmt_DL = DLTotal_NetAmt_DL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_ShareAmt_DL = DLTotal_ShareAmt_DL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_Final_DL = DLTotal_Final_DL.ToString();

                                        ObjMSPMDCasinoList_DL.Total_Comm_MDL = DLTotal_Comm_MDL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_NetAmt_MDL = DLTotal_NetAmt_MDL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_ShareAmt_MDL = DLTotal_ShareAmt_MDL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_Final_MDL = DLTotal_Final_MDL.ToString();

                                        ObjMSPMDCasinoList_DL.Total_Comm_ADL = DLTotal_Comm_ADL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_NetAmt_ADL = DLTotal_NetAmt_ADL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_ShareAmt_ADL = DLTotal_ShareAmt_ADL.ToString();
                                        ObjMSPMDCasinoList_DL.Total_Final_ADL = DLTotal_Final_ADL.ToString();

                                        ObjMSPMDCasinoList_DL.MSPMDCasino_PL = MSPMDCasinoList_PL;
                                        MSPMDCasinoList_DL.Add(ObjMSPMDCasinoList_DL);
                                    }

                                    MDLTotal_CasinoAmount += DLTotal_CasinoAmount;
                                    MDLTotal_ClientComm += DLTotal_ClientComm;
                                    MDLTotal_FinalAmt += DLTotal_FinalAmt;

                                    MDLTotal_Comm_DL += DLTotal_Comm_DL;
                                    MDLTotal_NetAmt_DL += DLTotal_NetAmt_DL;
                                    MDLTotal_ShareAmt_DL += DLTotal_ShareAmt_DL;
                                    MDLTotal_Final_DL += DLTotal_Final_DL;

                                    MDLTotal_Comm_MDL += DLTotal_Comm_MDL;
                                    MDLTotal_NetAmt_MDL += DLTotal_NetAmt_MDL;
                                    MDLTotal_ShareAmt_MDL += DLTotal_ShareAmt_MDL;
                                    MDLTotal_Final_MDL += DLTotal_Final_MDL;

                                    MDLTotal_Comm_ADL += DLTotal_Comm_ADL;
                                    MDLTotal_NetAmt_ADL += DLTotal_NetAmt_ADL;
                                    MDLTotal_ShareAmt_ADL += DLTotal_ShareAmt_ADL;
                                    MDLTotal_Final_ADL += DLTotal_Final_ADL;
                                }

                            }
                            if (MSPMDCasinoList_DL.Count > 0)
                            {
                                ObjMSPMDCasinoList_MDL.SAgentCode = row2["UserName"].ToString();
                                ObjMSPMDCasinoList_MDL.SAgentName = row2["Name"].ToString();

                                ObjMSPMDCasinoList_MDL.Total_CasinoAmount = MDLTotal_CasinoAmount.ToString();
                                ObjMSPMDCasinoList_MDL.Total_ClientComm = MDLTotal_ClientComm.ToString();
                                ObjMSPMDCasinoList_MDL.Total_FinalAmt = MDLTotal_FinalAmt.ToString();

                                ObjMSPMDCasinoList_MDL.Total_Comm_DL = MDLTotal_Comm_DL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_NetAmt_DL = MDLTotal_NetAmt_DL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_ShareAmt_DL = MDLTotal_ShareAmt_DL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_Final_DL = MDLTotal_Final_DL.ToString();

                                ObjMSPMDCasinoList_MDL.Total_Comm_MDL = MDLTotal_Comm_MDL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_NetAmt_MDL = MDLTotal_NetAmt_MDL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_ShareAmt_MDL = MDLTotal_ShareAmt_MDL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_Final_MDL = MDLTotal_Final_MDL.ToString();

                                ObjMSPMDCasinoList_MDL.Total_Comm_ADL = MDLTotal_Comm_ADL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_NetAmt_ADL = MDLTotal_NetAmt_ADL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_ShareAmt_ADL = MDLTotal_ShareAmt_ADL.ToString();
                                ObjMSPMDCasinoList_MDL.Total_Final_ADL = MDLTotal_Final_ADL.ToString();


                                ObjMSPMDCasinoList_MDL.MSPMDCasino_DL = MSPMDCasinoList_DL;
                                MSPMDCasinoList_MDL.Add(ObjMSPMDCasinoList_MDL);
                            }

                            ADLTotal_CasinoAmount += MDLTotal_CasinoAmount;
                            ADLTotal_ClientComm += MDLTotal_ClientComm;
                            ADLTotal_FinalAmt += MDLTotal_FinalAmt;

                            ADLTotal_Comm_DL += MDLTotal_Comm_DL;
                            ADLTotal_NetAmt_DL += MDLTotal_NetAmt_DL;
                            ADLTotal_ShareAmt_DL += MDLTotal_ShareAmt_DL;
                            ADLTotal_Final_DL += MDLTotal_Final_DL;

                            ADLTotal_Comm_MDL += MDLTotal_Comm_MDL;
                            ADLTotal_NetAmt_MDL += MDLTotal_NetAmt_MDL;
                            ADLTotal_ShareAmt_MDL += MDLTotal_ShareAmt_MDL;
                            ADLTotal_Final_MDL += MDLTotal_Final_MDL;

                            ADLTotal_Comm_ADL += MDLTotal_Comm_ADL;
                            ADLTotal_NetAmt_ADL += MDLTotal_NetAmt_ADL;
                            ADLTotal_ShareAmt_ADL += MDLTotal_ShareAmt_ADL;
                            ADLTotal_Final_ADL += MDLTotal_Final_ADL;

                        }
                        if (MSPMDCasinoList_MDL.Count > 0)
                        {
                            ObjMSPMDCasinoList_ADL.MSPMDCasino_MDL = MSPMDCasinoList_MDL;
                            ObjMSPMDCasinoList_ADL.AdminCode = "";
                            ObjMSPMDCasinoList_ADL.AdminName = "";

                            ObjMSPMDCasinoList_ADL.Total_CasinoAmount = ADLTotal_CasinoAmount.ToString();
                            ObjMSPMDCasinoList_ADL.Total_ClientComm = ADLTotal_ClientComm.ToString();
                            ObjMSPMDCasinoList_ADL.Total_FinalAmt = ADLTotal_FinalAmt.ToString();

                            ObjMSPMDCasinoList_ADL.Total_Comm_DL = ADLTotal_Comm_DL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_NetAmt_DL = ADLTotal_NetAmt_DL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_ShareAmt_DL = ADLTotal_ShareAmt_DL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_Final_DL = ADLTotal_Final_DL.ToString();

                            ObjMSPMDCasinoList_ADL.Total_Comm_MDL = ADLTotal_Comm_MDL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_NetAmt_MDL = ADLTotal_NetAmt_MDL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_ShareAmt_MDL = ADLTotal_ShareAmt_MDL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_Final_MDL = ADLTotal_Final_MDL.ToString();

                            ObjMSPMDCasinoList_ADL.Total_Comm_ADL = ADLTotal_Comm_ADL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_NetAmt_ADL = ADLTotal_NetAmt_ADL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_ShareAmt_ADL = ADLTotal_ShareAmt_ADL.ToString();
                            ObjMSPMDCasinoList_ADL.Total_Final_ADL = ADLTotal_Final_ADL.ToString();


                        }
                        response = Ok(new { Data = ObjMSPMDCasinoList_ADL, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMSPMDCasino_MDL")]
        public async Task<IActionResult> GetMSPMDCasino_MDL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {



                    GetCasinoMSPMDReqModel model = new GetCasinoMSPMDReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoMSPMDReqModel>(data);

                    if (!string.IsNullOrEmpty(model.CDate))
                    {

                        var PLMSPMDData = _casinoService.GetMSPMDCasinoData(User.GetUserTypeOfLoginUser().ToUpper(), User.GetUserIdOfLoginUser(), model.CDate, model.CompetetionList, model.UserList);

                        var UserListDS = _casinoService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));


                        //var PLMSPMDData = _casinoService.GetMSPMDCasinoData("MDL", "1860", "2024 - 03 - 05", "", "");
                        //var UserListDS = _casinoService.GetUserListDS(1860);


                        MSPMDCasinoList_PL ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();
                        MSPMDCasinoList_DL ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();
                        MSPMDCasinoList_MDL ObjMSPMDCasinoList_MDL = new MSPMDCasinoList_MDL();


                        List<MSPMDCasinoList_PL> MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();
                        List<MSPMDCasinoList_DL> MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();
                        List<MSPMDCasinoList_MDL> MSPMDCasinoList_MDL = new List<MSPMDCasinoList_MDL>();

                        decimal MDLTotal_CasinoAmount = 0, MDLTotal_ClientComm = 0, MDLTotal_FinalAmt = 0,
                                    MDLTotal_Comm_DL = 0, MDLTotal_NetAmt_DL = 0, MDLTotal_ShareAmt_DL = 0, MDLTotal_Final_DL = 0,
                                    MDLTotal_Comm_MDL = 0, MDLTotal_NetAmt_MDL = 0, MDLTotal_ShareAmt_MDL = 0, MDLTotal_Final_MDL = 0;


                        foreach (DataRow row3 in UserListDS.Tables[0].Rows)
                        {
                            ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();

                            MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();

                            DataTable dt = new DataTable();
                            dt = PLMSPMDData.Tables[0].Clone();
                            DataRow[] result = PLMSPMDData.Tables[0].Select("DLId = '" + row3["UserId"] + "'");

                            foreach (DataRow dr in result)
                            {
                                object[] rowClient = dr.ItemArray;
                                dt.Rows.Add(rowClient);
                            }

                            if (dt.Rows.Count > 0)
                            {
                                decimal DLTotal_CasinoAmount = 0, DLTotal_ClientComm = 0, DLTotal_FinalAmt = 0,
                                    DLTotal_Comm_DL = 0, DLTotal_NetAmt_DL = 0, DLTotal_ShareAmt_DL = 0, DLTotal_Final_DL = 0,
                                    DLTotal_Comm_MDL = 0, DLTotal_NetAmt_MDL = 0, DLTotal_ShareAmt_MDL = 0, DLTotal_Final_MDL = 0;

                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();


                                    ObjMSPMDCasinoList_PL.Client = dt.Rows[i]["Name"].ToString();
                                    ObjMSPMDCasinoList_PL.CasinoAmount = dt.Rows[i]["MPF"].ToString();
                                    // PL Section
                                    ObjMSPMDCasinoList_PL.ClientComm = dt.Rows[i]["MCO"].ToString();
                                    ObjMSPMDCasinoList_PL.FinalAmt = dt.Rows[i]["TOTAL_PL"].ToString();
                                    // DL Section
                                    ObjMSPMDCasinoList_PL.Comm_DL = dt.Rows[i]["MCOP"].ToString();
                                    ObjMSPMDCasinoList_PL.NetAmt_DL = dt.Rows[i]["TOTAL_DL"].ToString();
                                    ObjMSPMDCasinoList_PL.ShareAmt_DL = dt.Rows[i]["DL"].ToString();
                                    ObjMSPMDCasinoList_PL.Final_DL = dt.Rows[i]["MDL"].ToString();
                                    // MDL Section
                                    ObjMSPMDCasinoList_PL.Comm_MDL = dt.Rows[i]["MCOSA"].ToString();
                                    ObjMSPMDCasinoList_PL.NetAmt_MDL = dt.Rows[i]["TOTAL_MDL"].ToString();
                                    ObjMSPMDCasinoList_PL.ShareAmt_MDL = dt.Rows[i]["DL_SA"].ToString();
                                    ObjMSPMDCasinoList_PL.Final_MDL = dt.Rows[i]["MDL_SA"].ToString();


                                    DLTotal_CasinoAmount += Convert.ToDecimal(dt.Rows[i]["MPF"].ToString());
                                    // PL Section
                                    DLTotal_ClientComm += Convert.ToDecimal(dt.Rows[i]["MCO"].ToString());
                                    DLTotal_FinalAmt += Convert.ToDecimal(dt.Rows[i]["TOTAL_PL"].ToString());
                                    // DL Section
                                    DLTotal_Comm_DL += Convert.ToDecimal(dt.Rows[i]["MCOP"].ToString());
                                    DLTotal_NetAmt_DL += Convert.ToDecimal(dt.Rows[i]["TOTAL_DL"].ToString());
                                    DLTotal_ShareAmt_DL += Convert.ToDecimal(dt.Rows[i]["DL"].ToString());
                                    DLTotal_Final_DL += Convert.ToDecimal(dt.Rows[i]["MDL"].ToString());
                                    // MDL Section
                                    DLTotal_Comm_MDL += Convert.ToDecimal(dt.Rows[i]["MCOSA"].ToString());
                                    DLTotal_NetAmt_MDL += Convert.ToDecimal(dt.Rows[i]["TOTAL_MDL"].ToString());
                                    DLTotal_ShareAmt_MDL += Convert.ToDecimal(dt.Rows[i]["DL_SA"].ToString());
                                    DLTotal_Final_MDL += Convert.ToDecimal(dt.Rows[i]["MDL_SA"].ToString());


                                    MSPMDCasinoList_PL.Add(ObjMSPMDCasinoList_PL);
                                }

                                if (MSPMDCasinoList_PL.Count > 0)
                                {
                                    ObjMSPMDCasinoList_DL.AgentCode = row3["UserName"].ToString();
                                    ObjMSPMDCasinoList_DL.AgentName = row3["Name"].ToString();

                                    ObjMSPMDCasinoList_DL.Total_CasinoAmount = DLTotal_CasinoAmount.ToString();
                                    ObjMSPMDCasinoList_DL.Total_ClientComm = DLTotal_ClientComm.ToString();
                                    ObjMSPMDCasinoList_DL.Total_FinalAmt = DLTotal_FinalAmt.ToString();

                                    ObjMSPMDCasinoList_DL.Total_Comm_DL = DLTotal_Comm_DL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_NetAmt_DL = DLTotal_NetAmt_DL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_ShareAmt_DL = DLTotal_ShareAmt_DL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_Final_DL = DLTotal_Final_DL.ToString();

                                    ObjMSPMDCasinoList_DL.Total_Comm_MDL = DLTotal_Comm_MDL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_NetAmt_MDL = DLTotal_NetAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_ShareAmt_MDL = DLTotal_ShareAmt_MDL.ToString();
                                    ObjMSPMDCasinoList_DL.Total_Final_MDL = DLTotal_Final_MDL.ToString();

                                    ObjMSPMDCasinoList_DL.MSPMDCasino_PL = MSPMDCasinoList_PL;
                                    MSPMDCasinoList_DL.Add(ObjMSPMDCasinoList_DL);
                                }

                                MDLTotal_CasinoAmount += DLTotal_CasinoAmount;
                                MDLTotal_ClientComm += DLTotal_ClientComm;
                                MDLTotal_FinalAmt += DLTotal_FinalAmt;

                                MDLTotal_Comm_DL += DLTotal_Comm_DL;
                                MDLTotal_NetAmt_DL += DLTotal_NetAmt_DL;
                                MDLTotal_ShareAmt_DL += DLTotal_ShareAmt_DL;
                                MDLTotal_Final_DL += DLTotal_Final_DL;

                                MDLTotal_Comm_MDL += DLTotal_Comm_MDL;
                                MDLTotal_NetAmt_MDL += DLTotal_NetAmt_MDL;
                                MDLTotal_ShareAmt_MDL += DLTotal_ShareAmt_MDL;
                                MDLTotal_Final_MDL += DLTotal_Final_MDL;
                            }

                        }
                        if (MSPMDCasinoList_DL.Count > 0)
                        {
                            ObjMSPMDCasinoList_MDL.SAgentCode = "";
                            ObjMSPMDCasinoList_MDL.SAgentName = "";

                            ObjMSPMDCasinoList_MDL.Total_CasinoAmount = MDLTotal_CasinoAmount.ToString();
                            ObjMSPMDCasinoList_MDL.Total_ClientComm = MDLTotal_ClientComm.ToString();
                            ObjMSPMDCasinoList_MDL.Total_FinalAmt = MDLTotal_FinalAmt.ToString();

                            ObjMSPMDCasinoList_MDL.Total_Comm_DL = MDLTotal_Comm_DL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_NetAmt_DL = MDLTotal_NetAmt_DL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_ShareAmt_DL = MDLTotal_ShareAmt_DL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_Final_DL = MDLTotal_Final_DL.ToString();

                            ObjMSPMDCasinoList_MDL.Total_Comm_MDL = MDLTotal_Comm_MDL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_NetAmt_MDL = MDLTotal_NetAmt_MDL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_ShareAmt_MDL = MDLTotal_ShareAmt_MDL.ToString();
                            ObjMSPMDCasinoList_MDL.Total_Final_MDL = MDLTotal_Final_MDL.ToString();


                            ObjMSPMDCasinoList_MDL.MSPMDCasino_DL = MSPMDCasinoList_DL;
                        }
                        response = Ok(new { Data = ObjMSPMDCasinoList_MDL, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetMSPMDCasino_DL")]
        public async Task<IActionResult> GetMSPMDCasino_DL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCasinoMSPMDReqModel model = new GetCasinoMSPMDReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCasinoMSPMDReqModel>(data);

                    if (!string.IsNullOrEmpty(model.CDate))
                    {
                        var PLMSPMDData = _casinoService.GetMSPMDCasinoData(User.GetUserTypeOfLoginUser().ToUpper(), User.GetUserIdOfLoginUser(), model.CDate, model.CompetetionList, model.UserList);

                        var UserListDS = _casinoService.GetUserListDS(Convert.ToInt32(User.GetUserIdOfLoginUser()));

                        //var PLMSPMDData = _casinoService.GetMSPMDCasinoData("DL", "1861", "2024 - 03 - 05", "", "");

                        MSPMDCasinoList_PL ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();
                        MSPMDCasinoList_DL ObjMSPMDCasinoList_DL = new MSPMDCasinoList_DL();

                        List<MSPMDCasinoList_PL> MSPMDCasinoList_PL = new List<MSPMDCasinoList_PL>();
                        List<MSPMDCasinoList_DL> MSPMDCasinoList_DL = new List<MSPMDCasinoList_DL>();

                        DataTable dt = new DataTable();
                        dt = PLMSPMDData.Tables[0];

                        if (dt.Rows.Count > 0)
                        {
                            decimal DLTotal_CasinoAmount = 0, DLTotal_ClientComm = 0, DLTotal_FinalAmt = 0,
                                DLTotal_Comm_DL = 0, DLTotal_NetAmt_DL = 0, DLTotal_ShareAmt_DL = 0, DLTotal_Final_DL = 0;

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                ObjMSPMDCasinoList_PL = new MSPMDCasinoList_PL();


                                ObjMSPMDCasinoList_PL.Client = dt.Rows[i]["Name"].ToString();
                                ObjMSPMDCasinoList_PL.CasinoAmount = dt.Rows[i]["MPF"].ToString();
                                // PL Section
                                ObjMSPMDCasinoList_PL.ClientComm = dt.Rows[i]["MCO"].ToString();
                                ObjMSPMDCasinoList_PL.FinalAmt = dt.Rows[i]["TOTAL1"].ToString();
                                // DL Section
                                ObjMSPMDCasinoList_PL.Comm_DL = dt.Rows[i]["MCOP"].ToString();
                                ObjMSPMDCasinoList_PL.NetAmt_DL = dt.Rows[i]["TOTAL"].ToString();
                                ObjMSPMDCasinoList_PL.ShareAmt_DL = dt.Rows[i]["DL"].ToString();
                                ObjMSPMDCasinoList_PL.Final_DL = dt.Rows[i]["MDL"].ToString();


                                DLTotal_CasinoAmount += Convert.ToDecimal(dt.Rows[i]["MPF"].ToString());
                                // PL Section
                                DLTotal_ClientComm += Convert.ToDecimal(dt.Rows[i]["MCO"].ToString());
                                DLTotal_FinalAmt += Convert.ToDecimal(dt.Rows[i]["TOTAL1"].ToString());
                                // DL Section
                                DLTotal_Comm_DL += Convert.ToDecimal(dt.Rows[i]["MCOP"].ToString());
                                DLTotal_NetAmt_DL += Convert.ToDecimal(dt.Rows[i]["TOTAL"].ToString());
                                DLTotal_ShareAmt_DL += Convert.ToDecimal(dt.Rows[i]["DL"].ToString());
                                DLTotal_Final_DL += Convert.ToDecimal(dt.Rows[i]["MDL"].ToString());

                                MSPMDCasinoList_PL.Add(ObjMSPMDCasinoList_PL);
                            }

                            if (MSPMDCasinoList_PL.Count > 0)
                            {
                                ObjMSPMDCasinoList_DL.AgentCode = "";
                                ObjMSPMDCasinoList_DL.AgentName = "";

                                ObjMSPMDCasinoList_DL.Total_CasinoAmount = DLTotal_CasinoAmount.ToString();
                                ObjMSPMDCasinoList_DL.Total_ClientComm = DLTotal_ClientComm.ToString();
                                ObjMSPMDCasinoList_DL.Total_FinalAmt = DLTotal_FinalAmt.ToString();

                                ObjMSPMDCasinoList_DL.Total_Comm_DL = DLTotal_Comm_DL.ToString();
                                ObjMSPMDCasinoList_DL.Total_NetAmt_DL = DLTotal_NetAmt_DL.ToString();
                                ObjMSPMDCasinoList_DL.Total_ShareAmt_DL = DLTotal_ShareAmt_DL.ToString();
                                ObjMSPMDCasinoList_DL.Total_Final_DL = DLTotal_Final_DL.ToString();

                                ObjMSPMDCasinoList_DL.MSPMDCasino_PL = MSPMDCasinoList_PL;
                                MSPMDCasinoList_DL.Add(ObjMSPMDCasinoList_DL);
                            }
                        }

                        response = Ok(new { Data = ObjMSPMDCasinoList_DL, Status = ResponseStatus.Success });

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetUserListByBetCasino")]
        public async Task<IActionResult> GetUserListByBetCasino([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByMatchDateRequestModel model = new GetRecByMatchDateRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchDateRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchDate))
                    {
                        var CasinoUserListData = _casinoService.GetUserListByBetCasino(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchDate);

                        CasinoUserList ObjCasinoUserList = new CasinoUserList();
                        CasinoUserListDetails ObjCasinoUserListDetails = new CasinoUserListDetails();

                        if (CasinoUserListData != null)
                        {
                            if (CasinoUserListData.Tables.Count > 0)
                            {
                                if (CasinoUserListData.Tables[0] != null)
                                {
                                    if (CasinoUserListData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < CasinoUserListData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjCasinoUserListDetails = new CasinoUserListDetails();
                                            ObjCasinoUserListDetails.UserId = CasinoUserListData.Tables[0].Rows[i]["UserId"].ToString();
                                            ObjCasinoUserListDetails.UserName = CasinoUserListData.Tables[0].Rows[i]["UserName"].ToString();
                                            ObjCasinoUserListDetails.Name = CasinoUserListData.Tables[0].Rows[i]["Name"].ToString();

                                            ObjCasinoUserList.casinoUserListDetails.Add(ObjCasinoUserListDetails);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjCasinoUserList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCompetitionListByCasino")]
        public async Task<IActionResult> GetCompetitionListByCasino([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByMatchDateRequestModel model = new GetRecByMatchDateRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByMatchDateRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.MatchDate))
                    {
                        var CasinoCompetitionListData = _casinoService.GetCompetitionListByCasino(Convert.ToInt32(User.GetUserIdOfLoginUser()), model.MatchDate);

                        CasinoCompetitionList ObjCasinoCompetitionList = new CasinoCompetitionList();
                        CasinoCompetitionListDetails ObjCasinoCompetitionListDetails = new CasinoCompetitionListDetails();

                        if (CasinoCompetitionListData != null)
                        {
                            if (CasinoCompetitionListData.Tables.Count > 0)
                            {
                                if (CasinoCompetitionListData.Tables[0] != null)
                                {
                                    if (CasinoCompetitionListData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < CasinoCompetitionListData.Tables[0].Rows.Count; i++)
                                        {
                                            ObjCasinoCompetitionListDetails = new CasinoCompetitionListDetails();
                                            ObjCasinoCompetitionListDetails.Competition = CasinoCompetitionListData.Tables[0].Rows[i]["CasinoCompetition"].ToString();

                                            ObjCasinoCompetitionList.casinoCompetitionListDetails.Add(ObjCasinoCompetitionListDetails);
                                        }
                                    }
                                }
                            }
                        }
                        response = Ok(new { Data = ObjCasinoCompetitionList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }


        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoBetsNBook")]
        public async Task<IActionResult> GetCasinoBetsNBook([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByRoundIDRequestModel model = new GetRecByRoundIDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByRoundIDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.RoundID))
                    {
                        var BetHistoryData = _casinoService.GetCasinoBetsNBook(User.GetUserIdOfLoginUser(), model.RoundID);

                        CasinoBetList objCasinoBetList = new CasinoBetList();
                        CasinoBetsDetail objCasinoBetsDetail = new CasinoBetsDetail();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objCasinoBetsDetail = new CasinoBetsDetail();
                                            objCasinoBetsDetail.Date = BetHistoryData.Tables[0].Rows[i]["Date"].ToString();
                                            objCasinoBetsDetail.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            objCasinoBetsDetail.EventId = BetHistoryData.Tables[0].Rows[i]["EventId"].ToString();
                                            objCasinoBetsDetail.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            objCasinoBetsDetail.Team = BetHistoryData.Tables[0].Rows[i]["Player"].ToString();
                                            objCasinoBetsDetail.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            objCasinoBetList.casinoBetsDetail.Add(objCasinoBetsDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        objCasinoBetList.Runner1 = BetHistoryData.Tables[1].Rows[0]["Runner1"].ToString();
                                        objCasinoBetList.Runner2 = BetHistoryData.Tables[1].Rows[0]["Runner2"].ToString();
                                        objCasinoBetList.Runner3 = BetHistoryData.Tables[1].Rows[0]["Runner3"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objCasinoBetList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoBetsNBookForClient")]
        public async Task<IActionResult> GetCasinoBetsNBookForClient([FromBody] GetRecByRoundIDRequestModel model)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "PL")
                {
                    if (!string.IsNullOrEmpty(model.RoundID))
                    {
                        var BetHistoryData = _casinoService.GetCasinoBetsNBook(User.GetUserIdOfLoginUser(), model.RoundID);

                        CasinoBetList objCasinoBetList = new CasinoBetList();
                        CasinoBetsDetail objCasinoBetsDetail = new CasinoBetsDetail();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objCasinoBetsDetail = new CasinoBetsDetail();
                                            objCasinoBetsDetail.Date = BetHistoryData.Tables[0].Rows[i]["Date"].ToString();
                                            objCasinoBetsDetail.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            objCasinoBetsDetail.EventId = BetHistoryData.Tables[0].Rows[i]["EventId"].ToString();
                                            objCasinoBetsDetail.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                            objCasinoBetsDetail.Team = BetHistoryData.Tables[0].Rows[i]["Player"].ToString();
                                            objCasinoBetsDetail.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                            objCasinoBetList.casinoBetsDetail.Add(objCasinoBetsDetail);
                                        }
                                    }
                                }

                                if (BetHistoryData.Tables[1] != null)
                                {
                                    if (BetHistoryData.Tables[1].Rows.Count > 0)
                                    {
                                        objCasinoBetList.Runner1 = BetHistoryData.Tables[1].Rows[0]["Runner1"].ToString();
                                        objCasinoBetList.Runner2 = BetHistoryData.Tables[1].Rows[0]["Runner2"].ToString();
                                        objCasinoBetList.Runner3 = BetHistoryData.Tables[1].Rows[0]["Runner3"].ToString();
                                    }
                                }
                            }

                            response = Ok(new { Data = objCasinoBetList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }

                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoList")]
        public async Task<IActionResult> GetCasinoList()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var casinoData = _casinoService.GetCasinoList(User.GetUserIdOfLoginUser());

                    CasinoGameList objCasinoGameList = new CasinoGameList();
                    CasinoGames objCasinoGames = new CasinoGames();

                    if (casinoData != null)
                    {
                        if (casinoData.Tables.Count > 0)
                        {
                            if (casinoData.Tables[0] != null)
                            {
                                if (casinoData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < casinoData.Tables[0].Rows.Count; i++)
                                    {
                                        objCasinoGames = new CasinoGames();

                                        objCasinoGames.CompetitionID = casinoData.Tables[0].Rows[i]["Competition"].ToString();
                                        objCasinoGames.CompetitionName = "Live Teenpatti " + casinoData.Tables[0].Rows[i]["Competition"].ToString().ToUpper();
                                        objCasinoGameList.casinoGames.Add(objCasinoGames);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objCasinoGameList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoMasterList")]
        public async Task<IActionResult> GetCasinoMasterList()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var casinoData = _casinoService.GetCasinoMasterList();

                    CasinoGameList objCasinoGameList = new CasinoGameList();
                    CasinoGames objCasinoGames = new CasinoGames();

                    if (casinoData != null)
                    {
                        if (casinoData.Tables.Count > 0)
                        {
                            if (casinoData.Tables[0] != null)
                            {
                                if (casinoData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < casinoData.Tables[0].Rows.Count; i++)
                                    {
                                        objCasinoGames = new CasinoGames();

                                        objCasinoGames.CompetitionID = casinoData.Tables[0].Rows[i]["CompetitionId"].ToString();
                                        objCasinoGames.CompetitionName = casinoData.Tables[0].Rows[i]["CompetitionName"].ToString().ToUpper();
                                        objCasinoGameList.casinoGames.Add(objCasinoGames);
                                    }
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objCasinoGameList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoBetsByRoundId")]
        public async Task<IActionResult> GetCasinoBetsByRoundId([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByRoundIDRequestModel model = new GetRecByRoundIDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByRoundIDRequestModel>(data);


                    if (!string.IsNullOrEmpty(model.RoundID))
                    {
                        var BetHistoryData = _casinoService.GetCasinoBetsByRoundId(User.GetUserIdOfLoginUser(), model.RoundID);

                        CasinoBetListForMaster objCasinoBetList = new CasinoBetListForMaster();
                        CasinoBetsDetailForMaster objCasinoBetsDetail = new CasinoBetsDetailForMaster();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objCasinoBetsDetail = new CasinoBetsDetailForMaster();
                                            objCasinoBetsDetail.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            objCasinoBetsDetail.RunnerName = BetHistoryData.Tables[0].Rows[i]["RunnerName"].ToString();
                                            objCasinoBetsDetail.BetPrice = BetHistoryData.Tables[0].Rows[i]["BetPrice"].ToString();
                                            objCasinoBetsDetail.BetValue = BetHistoryData.Tables[0].Rows[i]["BetValue"].ToString();
                                            objCasinoBetsDetail.BetAmount = BetHistoryData.Tables[0].Rows[i]["BetAmount"].ToString();
                                            objCasinoBetsDetail.PlaceTime = BetHistoryData.Tables[0].Rows[i]["PlaceTime"].ToString();
                                            objCasinoBetList.casinoBetsDetail.Add(objCasinoBetsDetail);
                                        }
                                    }
                                }
                            }
                            response = Ok(new { Data = objCasinoBetList, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetInplayCasinoDisplayGamesDetails")]
        public async Task<IActionResult> GetInplayCasinoDisplayGamesDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByCompetitionNameRequestModel model = new GetRecByCompetitionNameRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByCompetitionNameRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.CompetitionName))
                    {
                        var BetHistoryData = _casinoService.GetInplayCasinoDisplayGamesDetails(User.GetUserIdOfLoginUser(), model.CompetitionName);

                        InplayCasinoDisplayGamesData objInplayCasinoDisplayGamesData = new InplayCasinoDisplayGamesData();
                        InplayCasinoDisplayGamesDetails objInplayCasinoDisplayGamesDetails = new InplayCasinoDisplayGamesDetails();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        decimal TotalPL = 0;
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objInplayCasinoDisplayGamesDetails = new InplayCasinoDisplayGamesDetails();
                                            objInplayCasinoDisplayGamesDetails.SNo = BetHistoryData.Tables[0].Rows[i]["SNo"].ToString();
                                            objInplayCasinoDisplayGamesDetails.EventId = BetHistoryData.Tables[0].Rows[i]["EventId"].ToString();
                                            objInplayCasinoDisplayGamesDetails.OpenDate = BetHistoryData.Tables[0].Rows[i]["OpenDate"].ToString();
                                            objInplayCasinoDisplayGamesDetails.Winner = BetHistoryData.Tables[0].Rows[i]["Winner"].ToString();
                                            objInplayCasinoDisplayGamesDetails.PL = BetHistoryData.Tables[0].Rows[i]["PL"].ToString();
                                            objInplayCasinoDisplayGamesData.inplayCasinoDisplayGamesDetails.Add(objInplayCasinoDisplayGamesDetails);

                                            TotalPL += Convert.ToDecimal(BetHistoryData.Tables[0].Rows[i]["PL"].ToString());
                                        }
                                        objInplayCasinoDisplayGamesData.TotalPL = TotalPL.ToString();
                                    }
                                }
                            }
                            response = Ok(new { Data = objInplayCasinoDisplayGamesData, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoShowBetsDetails")]
        public async Task<IActionResult> GetCasinoShowBetsDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByRoundIDRequestModel model = new GetRecByRoundIDRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByRoundIDRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.RoundID))
                    {
                        var BetHistoryData = _casinoService.GetCasinoShowBetsDetails(User.GetUserIdOfLoginUser(), model.RoundID);

                        InplayCasinoShowBetsData objInplayCasinoShowBetsData = new InplayCasinoShowBetsData();
                        InplayCasinoShowBetsDetails objInplayCasinoShowBetsDetails = new InplayCasinoShowBetsDetails();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objInplayCasinoShowBetsDetails = new InplayCasinoShowBetsDetails();
                                            objInplayCasinoShowBetsDetails.Name = BetHistoryData.Tables[0].Rows[i]["Name"].ToString();
                                            objInplayCasinoShowBetsDetails.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            objInplayCasinoShowBetsDetails.RunnerName = BetHistoryData.Tables[0].Rows[i]["RunnerName"].ToString();
                                            objInplayCasinoShowBetsDetails.BetPrice = BetHistoryData.Tables[0].Rows[i]["BetPrice"].ToString();
                                            objInplayCasinoShowBetsDetails.BetValue = BetHistoryData.Tables[0].Rows[i]["BetValue"].ToString();
                                            objInplayCasinoShowBetsDetails.BetAmount = BetHistoryData.Tables[0].Rows[i]["BetAmount"].ToString();
                                            objInplayCasinoShowBetsDetails.Status = BetHistoryData.Tables[0].Rows[i]["Status"].ToString();
                                            objInplayCasinoShowBetsDetails.PlaceTime = BetHistoryData.Tables[0].Rows[i]["PlaceTime"].ToString();
                                            objInplayCasinoShowBetsDetails.Profit = BetHistoryData.Tables[0].Rows[i]["Profit"].ToString();
                                            objInplayCasinoShowBetsDetails.Loss = BetHistoryData.Tables[0].Rows[i]["Loss"].ToString();
                                            objInplayCasinoShowBetsData.inplayCasinoShowBetsDetails.Add(objInplayCasinoShowBetsDetails);
                                        }
                                        objInplayCasinoShowBetsData.RoundId = model.RoundID;
                                    }
                                }
                            }
                            response = Ok(new { Data = objInplayCasinoShowBetsData, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCompletedCasinoList")]
        public async Task<IActionResult> GetCompletedCasinoList()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var casinoData = _casinoService.GetCompletedCasinoList(User.GetUserIdOfLoginUser());

                    CompletedCasinoList objCompletedCasinoList = new CompletedCasinoList();
                    CompletedCasinoDetails objCompletedCasinoDetails = new CompletedCasinoDetails();

                    if (casinoData != null)
                    {
                        if (casinoData.Tables.Count > 0)
                        {
                            if (casinoData.Tables[0] != null)
                            {
                                if (casinoData.Tables[0].Rows.Count > 0)
                                {
                                    decimal TotalPL = 0;
                                    for (int i = 0; i < casinoData.Tables[0].Rows.Count; i++)
                                    {
                                        objCompletedCasinoDetails = new CompletedCasinoDetails();

                                        objCompletedCasinoDetails.Date = casinoData.Tables[0].Rows[i]["Date"].ToString();
                                        objCompletedCasinoDetails.CompetitionName = casinoData.Tables[0].Rows[i]["CompetitionName"].ToString().ToUpper();
                                        objCompletedCasinoDetails.PL = casinoData.Tables[0].Rows[i]["PL"].ToString().ToUpper();
                                        objCompletedCasinoList.completedCasinoDetails.Add(objCompletedCasinoDetails);

                                        TotalPL += Convert.ToDecimal(casinoData.Tables[0].Rows[i]["PL"].ToString());
                                    }
                                    objCompletedCasinoList.TotalPL = TotalPL.ToString();
                                }
                            }
                        }
                    }
                    response = Ok(new { Data = objCompletedCasinoList, Status = ResponseStatus.Success });
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCompletedCasinoShowGamesDetails")]
        public async Task<IActionResult> GetCompletedCasinoShowGamesDetails([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByDateAndCompetitionNameRequestModel model = new GetRecByDateAndCompetitionNameRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByDateAndCompetitionNameRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.CompetitionName))
                    {
                        var BetHistoryData = _casinoService.GetCompletedCasinoShowGamesDetails(User.GetUserIdOfLoginUser(), model.Date, model.CompetitionName);

                        CompletedCasinoShowGamesData objCompletedCasinoShowGamesData = new CompletedCasinoShowGamesData();
                        CompletedCasinoShowGamesDetails objCompletedCasinoShowGamesDetails = new CompletedCasinoShowGamesDetails();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        decimal TotalPL = 0;
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objCompletedCasinoShowGamesDetails = new CompletedCasinoShowGamesDetails();
                                            objCompletedCasinoShowGamesDetails.SNo = BetHistoryData.Tables[0].Rows[i]["SNo"].ToString();
                                            objCompletedCasinoShowGamesDetails.EventId = BetHistoryData.Tables[0].Rows[i]["EventId"].ToString();
                                            objCompletedCasinoShowGamesDetails.OpenDate = BetHistoryData.Tables[0].Rows[i]["OpenDate"].ToString();
                                            objCompletedCasinoShowGamesDetails.Winner = BetHistoryData.Tables[0].Rows[i]["Winner"].ToString();
                                            objCompletedCasinoShowGamesDetails.PL = BetHistoryData.Tables[0].Rows[i]["PL"].ToString();
                                            objCompletedCasinoShowGamesData.completedCasinoShowGamesDetails.Add(objCompletedCasinoShowGamesDetails);

                                            TotalPL += Convert.ToDecimal(BetHistoryData.Tables[0].Rows[i]["PL"].ToString());
                                        }
                                        objCompletedCasinoShowGamesData.TotalPL = TotalPL.ToString();
                                    }
                                }
                            }
                            response = Ok(new { Data = objCompletedCasinoShowGamesData, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCompletedCasinoPL")]
        public async Task<IActionResult> GetCompletedCasinoPL([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetRecByDateAndCompAndUserWiseRequestModel model = new GetRecByDateAndCompAndUserWiseRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetRecByDateAndCompAndUserWiseRequestModel>(data);

                    if (!string.IsNullOrEmpty(model.CompetitionName))
                    {
                        var BetHistoryData = _casinoService.GetCompletedCasinoPL(User.GetUserIdOfLoginUser(), model.Date, model.CompetitionName, model.UserId);

                        CompletedCasinoPLData objCompletedCasinoPLData = new CompletedCasinoPLData();
                        CompletedCasinoPLDetails objCompletedCasinoPLDetails = new CompletedCasinoPLDetails();

                        if (BetHistoryData != null)
                        {
                            if (BetHistoryData.Tables.Count > 0)
                            {
                                if (BetHistoryData.Tables[0] != null)
                                {
                                    if (BetHistoryData.Tables[0].Rows.Count > 0)
                                    {
                                        for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                        {
                                            objCompletedCasinoPLDetails = new CompletedCasinoPLDetails();
                                            objCompletedCasinoPLDetails.UserId = BetHistoryData.Tables[0].Rows[i]["UserId"].ToString();
                                            objCompletedCasinoPLDetails.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                            objCompletedCasinoPLDetails.UserType = BetHistoryData.Tables[0].Rows[i]["UserType"].ToString();
                                            objCompletedCasinoPLDetails.CasinoAmount = BetHistoryData.Tables[0].Rows[i]["CasinoAmount"].ToString();
                                            objCompletedCasinoPLDetails.Total = BetHistoryData.Tables[0].Rows[i]["Total"].ToString();
                                            objCompletedCasinoPLDetails.CasinoComm = BetHistoryData.Tables[0].Rows[i]["CasinoComm"].ToString();
                                            objCompletedCasinoPLDetails.TotalComm = BetHistoryData.Tables[0].Rows[i]["TotalComm"].ToString();
                                            objCompletedCasinoPLDetails.TotalAmount = BetHistoryData.Tables[0].Rows[i]["TotalAmount"].ToString();
                                            objCompletedCasinoPLDetails.MyShare = BetHistoryData.Tables[0].Rows[i]["MyShare"].ToString();
                                            objCompletedCasinoPLDetails.NetPL = BetHistoryData.Tables[0].Rows[i]["NetPL"].ToString();
                                            objCompletedCasinoPLData.completedCasinoPLDetails.Add(objCompletedCasinoPLDetails);
                                        }
                                    }
                                }
                            }
                            response = Ok(new { Data = objCompletedCasinoPLData, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "Parameters Should not be blank....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetAllCurrentBets")]
        public async Task<IActionResult> GetAllCurrentBets([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetCurrentBetsRequestModel model = new GetCurrentBetsRequestModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetCurrentBetsRequestModel>(data);


                    var BetHistoryData = _casinoService.GetAllCurrentBets(User.GetUserIdOfLoginUser(), model.SportType, model.EventId, model.PageIndex, model.PageSize, model.SearchText);

                    AllCurrentBetsList objAllCurrentBetsList = new AllCurrentBetsList();
                    AllCurrentBetsDetails objAllCurrentBetsDetails = new AllCurrentBetsDetails();

                    if (BetHistoryData != null)
                    {
                        if (BetHistoryData.Tables.Count > 0)
                        {
                            if (BetHistoryData.Tables[0] != null)
                            {
                                if (BetHistoryData.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < BetHistoryData.Tables[0].Rows.Count; i++)
                                    {
                                        objAllCurrentBetsDetails = new AllCurrentBetsDetails();
                                        objAllCurrentBetsDetails.EventType = BetHistoryData.Tables[0].Rows[i]["EventType"].ToString();
                                        objAllCurrentBetsDetails.EventId = BetHistoryData.Tables[0].Rows[i]["EventId"].ToString();
                                        objAllCurrentBetsDetails.EventName = BetHistoryData.Tables[0].Rows[i]["EventName"].ToString();
                                        objAllCurrentBetsDetails.UserName = BetHistoryData.Tables[0].Rows[i]["UserName"].ToString();
                                        objAllCurrentBetsDetails.RunnerName = BetHistoryData.Tables[0].Rows[i]["RunnerName"].ToString();
                                        objAllCurrentBetsDetails.BetType = BetHistoryData.Tables[0].Rows[i]["BetType"].ToString();
                                        objAllCurrentBetsDetails.Rate = BetHistoryData.Tables[0].Rows[i]["Rate"].ToString();
                                        objAllCurrentBetsDetails.Amount = BetHistoryData.Tables[0].Rows[i]["Amount"].ToString();
                                        objAllCurrentBetsDetails.PlaceTime = BetHistoryData.Tables[0].Rows[i]["PlaceTime"].ToString();
                                        objAllCurrentBetsList.allCurrentBetsDetails.Add(objAllCurrentBetsDetails);
                                    }
                                }
                            }

                            if (BetHistoryData.Tables[1] != null)
                            {
                                if (BetHistoryData.Tables[1].Rows.Count > 0)
                                {
                                    objAllCurrentBetsList.TotalRecord = BetHistoryData.Tables[1].Rows[0]["TotalRecord"].ToString();
                                }
                            }
                        }
                        response = Ok(new { Data = objAllCurrentBetsList, Status = ResponseStatus.Success });
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found", Status = ResponseStatus.Success });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetLedgerProfitLoss")]
        public async Task<IActionResult> GetLedgerProfitLoss([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetLedgerProfitLossReqModel model = new GetLedgerProfitLossReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetLedgerProfitLossReqModel>(data);


                    var UserStatement = _casinoService.GetLedgerProfitLoss(User.GetUserIdOfLoginUser(), model.FromDate, model.ToDate);

                    GetLedgerProfitLossResponseModel objGetLedgerProfitLossResponseModel = new GetLedgerProfitLossResponseModel();
                    LedgerProfitLossDataDetails objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();

                    if (UserStatement != null)
                    {
                        if (UserStatement.Tables.Count > 0)
                        {
                            if (UserStatement.Tables[0] != null)
                            {
                                if (UserStatement.Tables[0].Rows.Count > 0)
                                {
                                    decimal Total = 0;
                                    for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                    {
                                        objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();
                                        objLedgerProfitLossDataDetails.Date = UserStatement.Tables[0].Rows[i]["Date"].ToString();
                                        objLedgerProfitLossDataDetails.EventName = UserStatement.Tables[0].Rows[i]["EventName"].ToString();
                                        objLedgerProfitLossDataDetails.Winner = UserStatement.Tables[0].Rows[i]["Winner"].ToString();
                                        objLedgerProfitLossDataDetails.CR = UserStatement.Tables[0].Rows[i]["CR"].ToString();
                                        objLedgerProfitLossDataDetails.DR = UserStatement.Tables[0].Rows[i]["DR"].ToString();

                                        objGetLedgerProfitLossResponseModel.ledgerProfitLossDataDetails.Add(objLedgerProfitLossDataDetails);

                                        Total += Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["CR"].ToString());
                                        Total += Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["DR"].ToString());
                                    }
                                    objGetLedgerProfitLossResponseModel.Total = Total.ToString();
                                }
                            }

                            response = Ok(new { Data = objGetLedgerProfitLossResponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCricketProfitLoss")]
        public async Task<IActionResult> GetCricketProfitLoss()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var UserStatement = _casinoService.GetCricketProfitLoss(User.GetUserIdOfLoginUser());

                    GetLedgerProfitLossResponseModel objGetLedgerProfitLossResponseModel = new GetLedgerProfitLossResponseModel();
                    LedgerProfitLossDataDetails objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();

                    if (UserStatement != null)
                    {
                        if (UserStatement.Tables.Count > 0)
                        {
                            if (UserStatement.Tables[0] != null)
                            {
                                if (UserStatement.Tables[0].Rows.Count > 0)
                                {
                                    decimal Total = 0;
                                    for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                    {
                                        objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();
                                        objLedgerProfitLossDataDetails.Date = UserStatement.Tables[0].Rows[i]["Date"].ToString();
                                        objLedgerProfitLossDataDetails.EventName = UserStatement.Tables[0].Rows[i]["EventName"].ToString();
                                        objLedgerProfitLossDataDetails.Winner = UserStatement.Tables[0].Rows[i]["Winner"].ToString();
                                        objLedgerProfitLossDataDetails.CR = UserStatement.Tables[0].Rows[i]["CR"].ToString();
                                        objLedgerProfitLossDataDetails.DR = UserStatement.Tables[0].Rows[i]["DR"].ToString();

                                        objGetLedgerProfitLossResponseModel.ledgerProfitLossDataDetails.Add(objLedgerProfitLossDataDetails);

                                        Total += Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["CR"].ToString());
                                        Total -= Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["DR"].ToString());
                                    }
                                    objGetLedgerProfitLossResponseModel.Total = Total.ToString();
                                }
                            }

                            response = Ok(new { Data = objGetLedgerProfitLossResponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpGet]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("GetCasinoProfitLoss")]
        public async Task<IActionResult> GetCasinoProfitLoss()
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    var UserStatement = _casinoService.GetCasinoProfitLoss(User.GetUserIdOfLoginUser());

                    GetLedgerProfitLossResponseModel objGetLedgerProfitLossResponseModel = new GetLedgerProfitLossResponseModel();
                    LedgerProfitLossDataDetails objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();

                    if (UserStatement != null)
                    {
                        if (UserStatement.Tables.Count > 0)
                        {
                            if (UserStatement.Tables[0] != null)
                            {
                                if (UserStatement.Tables[0].Rows.Count > 0)
                                {
                                    decimal Total = 0;
                                    for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                    {
                                        objLedgerProfitLossDataDetails = new LedgerProfitLossDataDetails();
                                        objLedgerProfitLossDataDetails.Date = UserStatement.Tables[0].Rows[i]["Date"].ToString();
                                        objLedgerProfitLossDataDetails.EventName = UserStatement.Tables[0].Rows[i]["EventName"].ToString();
                                        objLedgerProfitLossDataDetails.Winner = UserStatement.Tables[0].Rows[i]["Winner"].ToString();
                                        objLedgerProfitLossDataDetails.CR = UserStatement.Tables[0].Rows[i]["CR"].ToString();
                                        objLedgerProfitLossDataDetails.DR = UserStatement.Tables[0].Rows[i]["DR"].ToString();

                                        objGetLedgerProfitLossResponseModel.ledgerProfitLossDataDetails.Add(objLedgerProfitLossDataDetails);

                                        Total += Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["CR"].ToString());
                                        Total -= Convert.ToDecimal(UserStatement.Tables[0].Rows[i]["DR"].ToString());
                                    }
                                    objGetLedgerProfitLossResponseModel.Total = Total.ToString();
                                }
                            }

                            response = Ok(new { Data = objGetLedgerProfitLossResponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

        
        [HttpPost]
        [Authorize(AuthenticationSchemes = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)]
        [Route("SearchClient")]
        public async Task<IActionResult> SearchClient([FromBody] RequestModel requestModel)
        {
            IActionResult response = Unauthorized();
            try
            {
                if (User.GetUserTypeOfLoginUser().ToUpper() == "DL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "MDL" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADMIN" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "SBA" ||
                    User.GetUserTypeOfLoginUser().ToUpper() == "ADM" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "OWNER" ||
                   User.GetUserTypeOfLoginUser().ToUpper() == "SOWNER")
                {
                    GetSearchClientReqModel model = new GetSearchClientReqModel();
                    var data = ClsCrypto.Decrypt(requestModel.data);
                    model = JsonSerializer.Deserialize<GetSearchClientReqModel>(data);

                    var UserStatement = _casinoService.SearchClient(User.GetUserIdOfLoginUser(), model.UserName);

                    SearchClientResponseModel objSearchClientResponseModel = new SearchClientResponseModel();
                    SearchClientDataDetails objSearchClientDataDetails = new SearchClientDataDetails();

                    if (UserStatement != null)
                    {
                        if (UserStatement.Tables.Count > 0)
                        {
                            if (UserStatement.Tables[0] != null)
                            {
                                if (UserStatement.Tables[0].Rows.Count > 0)
                                {
                                    for (int i = 0; i < UserStatement.Tables[0].Rows.Count; i++)
                                    {
                                        objSearchClientDataDetails = new SearchClientDataDetails();
                                        objSearchClientDataDetails.UserName = UserStatement.Tables[0].Rows[i]["UserName"].ToString();
                                        objSearchClientDataDetails.Name = UserStatement.Tables[0].Rows[i]["Name"].ToString();
                                        objSearchClientDataDetails.UserType = UserStatement.Tables[0].Rows[i]["UserType"].ToString();
                                        objSearchClientResponseModel.searchClientDataDetails.Add(objSearchClientDataDetails);

                                    }
                                }
                            }

                            response = Ok(new { Data = objSearchClientResponseModel, Status = ResponseStatus.Success });
                        }
                        else
                        {
                            response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                        }
                    }
                    else
                    {
                        response = Ok(new { Message = "No Record Found....", Status = ResponseStatus.Failed });
                    }
                }
                else
                {
                    response = Ok(new { Message = "You are not authorized user for this.", Status = ResponseStatus.Failed });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                response = Ok(new { Message = ex.Message.ToString(), Status = ResponseStatus.Failed });
            }
            return response;
        }

    }
}
