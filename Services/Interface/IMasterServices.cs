using System.Data;
using BigBossClone.ViewModels;

namespace BigBossClone.Services
{
    public interface IMasterServices
    {
        DataSet GetUsersDetails(string MasterId, string UserType);

        DataSet GetUsersDetailsFilterOpt(string MasterId, string UserType, string itemsPerPage, string currentPage, string searchString, string SortColumn, string SortDirection, string ParentId);

        DataSet GetUsersDetailsById(string UserId);

        CreateUserResponseModel CreateUser(CreateUserRequestModel model);

        string UpdateUser(string MasterId, UpdateUserRequestModal model);

        DataSet GetUserLimit(string MasterId, string UserType);

        int UpdateUserStatus(string MasterId, string Userid, string Status);

        int SetUserLimit(SetUserLimitReqModal model);

        bool checkShareCondition(string userId, string commission);

        string CheckFlatShare(string userId);

        decimal GetUserLimitByID(string userId);

        string GetCollectionCode();

        DataSet GetCollectionDetails(string MasterId);

        string SetCollectionDetails(string MasterId, CollectionInsert CRmodel);

        string ModifyCollectionDetails(string MasterId, CollectionUpdate UPmodel);

        string ModifyCollectionStatus(string MasterId, CollectionStatusUpdate UPmodel);

        DataSet GetCollectionDetailsById(string UserId);
        bool ValidMasterId(int MasterId, string UserType);

        DataSet GetUserPartnershipDetails(string UserId);

        DataSet GetUserAccountOperation(string UserId);

        DataSet GetBlockUnblockSportsStatus(string UserId);

        string SetBlockUnblockSportsStatus(string MasterId, SetBlockUnblockSportsReqModel CRmodel);

        DataSet GetBlockUnblockMatchStatus(string UserId);

        string SetBlockUnblockMatchStatus(string MasterId, SetBlockUnblockMatchReqModel CRmodel);

        int SetUserPass(string MasterId, string userid, string EncPass);

        DataSet GetUserStatement(string UserId, string StatementType);

        DataSet GetUserExposure(string UserId);

        string GetUserCode(int result);

        string GetUserType(int UserId);

        string GetTypeOfUser(string userType);

        string GetCollectionCode(string CollectionId);
    }
}
