using System.Collections.Generic;

namespace BigBossClone.ViewModels
{
    public class UserMaster
    {
        public long ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string UserType { get; set; }
        public decimal Wallet { get; set; }
        public bool Status { get; set; }
        public string SessionId { get; set; }
        public long MasterId { get; set; }
        public long SMasterId { get; set; }
        public long AdminId { get; set; }
        public decimal Commision { get; set; }
        public decimal Exposure { get; set; }
        public float MCO { get; set; }
        public float SCO { get; set; }
        public bool isBettable { get; set; }
        public string IPAddress { get; set; }
        public bool isDeleted { get; set; }
        public string Date { get; set; }
        public string device_id { get; set; }
        public string PhoneNo { get; set; }
        public long Sbaid { get; set; }
        public decimal PCommision { get; set; }
        public bool ShareStaus { get; set; }
        public bool AppChargeStatus { get; set; }
        public decimal AppCharge { get; set; }
        public bool PassReset { get; set; }
        public long AdmId { get; set; }

        // Additional fields 
        public decimal UserLimit { get; set; }
    }

    public class UserMatchCommission
    {
        public long ID { get; set; }
        public long UserId { get; set; }
        public long FromMatchId { get; set; }
        public long ToMatchId { get; set; }
        public decimal Commision { get; set; }
        public decimal PCommision { get; set; }
        public decimal MCO { get; set; }
        public decimal SCO { get; set; }
        public decimal AppCharge { get; set; }
    }

    // API - GetUserDetails
    public class UserDetailsDataList
    {
        public UserDetailsDataList()
        {
            UserDetailsDataLists = new List<UserDetailsData>();
        }
        public List<UserDetailsData> UserDetailsDataLists { get; set; }
    }

    public class UserDetailsDataListFilter
    {
        public UserDetailsDataListFilter()
        {
            UserDetailsDataLists = new List<UserDetailsData>();
        }
        public List<UserDetailsData> UserDetailsDataLists { get; set; }
        public string RecCount { get; set; }
    }

    public class UserDetailsData
    {
        public long ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public decimal Limit { get; set; }
        public decimal MCO { get; set; }
        public decimal SCO { get; set; }
        public string CasinoShare { get; set; }
        public string CasinoCommission { get; set; }
        public bool Status { get; set; }
        public string ParentName { get; set; }
        public string ParentShare { get; set; }
        public string MasterId { get; set; }
        public string LoginLink { get; set; }
        public string DOJ { get; set; }
        public string CommType { get; set; }
        public string Expo { get; set; }
        public string UserType { get; set; }
        public string ShareStatus { get; set; }
        public string CasinoPlayStatus { get; set; }
    }

    // API - GetUserDetailsById
    public class UserDetailsDataById
    {
        public long UserID { get; set; }
        public string UserCode { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public bool CasinoPlayStatus { get; set; }
        public decimal AgentShareOnClient { get; set; }
        public decimal AgentShare { get; set; }
        public decimal AgentCasinoShareOnClient { get; set; }
        public decimal AgentCasinoShare { get; set; }
        public decimal MCO { get; set; }
        public decimal ParentMCO { get; set; }
        public decimal SCO { get; set; }
        public decimal ParentSCO { get; set; }
        public decimal CasinoMCO { get; set; }
        public decimal ParentCasinoMCO { get; set; }
        public bool AgentShareStatus { get; set; }
        public bool Status { get; set; }
        public string Reference { get; set; }
        public string MasterId { get; set; }
        public string ShareStatus { get; set; }
        public string ParentUserName { get; set; }
        public string DOJ { get; set; }
        public string CommType { get; set; }

    }


    // API - InsertUserData
    public class CreateUserRequestModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string UserType { get; set; }
        public string Wallet { get; set; }
        public string Auth { get; set; }
        public string MasterId { get; set; }
        public string Commission { get; set; }
        public string Exposure { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string PCommission { get; set; }
        public string ShareStatus { get; set; }
        public string Casino_Comm { get; set; }
        public string Casino_PComm { get; set; }
        public string Casino_MCO { get; set; }
        public string Reference { get; set; }
        public string CommType { get; set; }
        public string CasinoPlayStatus { get; set; }
    }

    // API - UpdateUserData
    public class UpdateUserRequestModal
    {
        public string Name { get; set; }
        public string Commission { get; set; }
        public string MCO { get; set; }
        public string SCO { get; set; }
        public string Status { get; set; }
        public string PCommission { get; set; }
        public string ShareStatus { get; set; }
        public string Casino_Comm { get; set; }
        public string Casino_PComm { get; set; }
        public string Casino_MCO { get; set; }
        public string UserId { get; set; }
        public string CasinoPlayStatus { get; set; }
        public string Reference { get; set; }
        public string CommType { get; set; }

    }

    // API - SetUserStatus
    public class UserStatus
    {
        public UserStatus()
        {
            UserId = new List<string>();
        }
        public List<string> UserId { get; set; }
        public string Status { get; set; }
    }


    // API - GetUserLimit
    public class UserLimitDataList
    {
        public UserLimitDataList()
        {
            UserLimitDataLists = new List<UserLimitData>();
        }
        public List<UserLimitData> UserLimitDataLists { get; set; }
        public decimal MasterLimit { get; set; }
        public decimal UsedLimit { get; set; }
    }

    public class UserLimitData
    {
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string UserType { get; set; }
        public string Name { get; set; }
        public decimal Limit { get; set; }
    }

    // API - SetUserLimit

    public class SetUserLimitReqModal
    {
        public string UserId { get; set; }
        public string MasterId { get; set; }
        public decimal LimitAmount { get; set; }
        public string LimitType { get; set; }
        public string LimitMode { get; set; }
    }



    // API GetCollectionDetails
    public class CollectionDetailsList
    {
        public CollectionDetailsList()
        {
            collectionDetails = new List<CollectionDetails>();
        }
        public List<CollectionDetails> collectionDetails { get; set; }
    }

    public class CollectionDetails
    {
        public string CollectionId { get; set; }
        public string MasterId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Reference { get; set; }
        public string ContactNo { get; set; }
        public string AccountNo { get; set; }
        public string CollectionType { get; set; }
        public string Status { get; set; }

    }

    public class CollectionInsert
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Reference { get; set; }
        public string ContactNo { get; set; }
        public string AccountNo { get; set; }
        public string CollectionType { get; set; }

    }

    public class CollectionUpdate
    {
        public string CollectionId { get; set; }
        public string Reference { get; set; }
        public string ContactNo { get; set; }
        public string AccountNo { get; set; }
        public string CollectionType { get; set; }

    }

    public class CollectionStatusUpdate
    {
        public string CollectionId { get; set; }
        public string Status { get; set; }

    }


    public class GetDataByCollectionId
    {
        public string CollectionId { get; set; }
    }


    // API GetUserPartnershipDetails

    public class PartnershipDetailsList
    {
        public PartnershipDetailsList()
        {
            partnershipDetails = new List<PartnershipDetails>();
        }
        public List<PartnershipDetails> partnershipDetails { get; set; }
    }

    public class PartnershipDetails
    {
        public string Type { get; set; }
        public decimal PL { get; set; }
        public decimal DL { get; set; }
        public decimal MDL { get; set; }
        public decimal ADMIN { get; set; }
        public decimal SBA { get; set; }
        public decimal ADM { get; set; }
        public decimal OWNER { get; set; }
        public decimal SOWNER { get; set; }
        public decimal SUPER { get; set; }


    }


    // API API_GetUserUpdationHistory

    public class UserUpdationHistoryDetailsList
    {
        public UserUpdationHistoryDetailsList()
        {
            userUpdationHistoryDetails = new List<UserUpdationHistoryDetails>();
        }

        public List<UserUpdationHistoryDetails> userUpdationHistoryDetails { get; set; }
    }

    public class UserUpdationHistoryDetails
    {
        public string Date { get; set; }
        public string Operation { get; set; }
        public string Description { get; set; }
    }

    // API GETBlockUnblockSport
    public class BlockUnblockSportsDetailsList
    {
        public BlockUnblockSportsDetailsList()
        {
            blockUnblockSportsDetails = new List<BlockUnblockSportsDetails>();
        }

        public List<BlockUnblockSportsDetails> blockUnblockSportsDetails { get; set; }
    }

    public class BlockUnblockSportsDetails
    {
        public string SportId { get; set; }
        public string Sport { get; set; }
        public string Status { get; set; }
    }

    // API GETBlockUnblockMatch
    public class BlockUnblockMatchDetailsList
    {
        public BlockUnblockMatchDetailsList()
        {
            blockUnblockMatchDetails = new List<BlockUnblockMatchDetails>();
        }

        public List<BlockUnblockMatchDetails> blockUnblockMatchDetails { get; set; }
    }

    public class BlockUnblockMatchDetails
    {
        public string MatchId { get; set; }
        public string Match { get; set; }
        public string Status { get; set; }
    }



    // API Master/GetUserStatement

    public class UserStatementDetailsList
    {
        public UserStatementDetailsList()
        {
            userStatementDetails = new List<UserStatementDetails>();
        }

        public List<UserStatementDetails> userStatementDetails { get; set; }

        public string Total_CR { get; set; }
        public string Total_DR { get; set; }
    }

    public class UserStatementDetails
    {
        public string Date { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string PrevBalance { get; set; }
        public string CR { get; set; }
        public string DR { get; set; }
        public string Comm_CR { get; set; }
        public string Comm_DR { get; set; }
        public string Balance { get; set; }
    }


    public class UserExposureList
    {
        public UserExposureList()
        {
            userCricketBet = new List<UserCricketBet>();
            userCasinoBets = new List<UserCasinoBets>();
        }

        public List<UserCricketBet> userCricketBet { get; set; }
        public List<UserCasinoBets> userCasinoBets { get; set; }

    }

    public class UserCricketBet
    {
        public string Client { get; set; }
        public string Description { get; set; }
        public string Selection { get; set; }
        public string Type { get; set; }
        public string Rate { get; set; }
        public string Stack { get; set; }
        public string DateCreation { get; set; }
        public string BetType { get; set; }
        public string Liability { get; set; }
    }

    public class UserCasinoBets
    {
        public string Date { get; set; }
        public string UserName { get; set; }
        public string Competition { get; set; }
        public string RoundId { get; set; }
        public string Rate { get; set; }
        public string Mode { get; set; }
        public string Player { get; set; }
        public string Stake { get; set; }
    }

    public class GetLedgerProfitLossResponseModel
    {
        public GetLedgerProfitLossResponseModel()
        {
            ledgerProfitLossDataDetails = new List<LedgerProfitLossDataDetails>();
        }

        public List<LedgerProfitLossDataDetails> ledgerProfitLossDataDetails { get; set; }
        public string Total { get; set; }
    }

    public class LedgerProfitLossDataDetails
    {
        public string Date { get; set; }
        public string EventName { get; set; }
        public string Winner { get; set; }
        public string CR { get; set; }
        public string DR { get; set; }
    }

    public class SearchClientResponseModel
    {
        public SearchClientResponseModel()
        {
            searchClientDataDetails = new List<SearchClientDataDetails>();
        }

        public List<SearchClientDataDetails> searchClientDataDetails { get; set; }
    }

    public class SearchClientDataDetails
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string UserType { get; set; }
    }
}

