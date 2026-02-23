using Microsoft.Data.SqlClient;
using Models;
using RoleBasedJwt3TierMVC.DAL;
using RoleBasedJwt3TierMVC.Helpers;
using RoleBasedJwt3TierMVC.Models;
using static RoleBasedJwt3TierMVC.DAL.AccountDAL;

namespace RoleBasedJwt3TierMVC.BAL
{
    public class AccountBAL
    {
        AccountDAL dal = new AccountDAL();

        public int Register(RegisterVM model) => dal.Register(model);
        public UserModel Login(LoginVM model) => dal.Login(model);
        public List<RoleModel> GetRoles() => dal.GetRoles();

        public int ApplyForSkill(int userId, string skillName, string resumePath)
        {
            AccountDAL dal = new AccountDAL();
            return dal.ApplyForSkill(userId, skillName, resumePath);
        }
        public UserModel GetUserByEmail(string email)
        {
            AccountDAL dal = new AccountDAL();
            return dal.GetUserByEmail(email);
        }
        public ApplicationVM GetUserApplication(int userId, string skillName)
        {
            return dal.GetUserApplication(userId, skillName);
        }
        public List<PositionCountVM> GetPositionWiseCount()
        {
            return dal.GetPositionWiseCount();
        }
        public int ApplyLeave(LeaveRequest model)
        {
            AccountDAL dal = new AccountDAL();

            return dal.ApplyLeave(model);
        }

        public List<LeaveRequest> GetLeaveHistory(int userId)
        {
            AccountDAL dal = new AccountDAL();
            return dal.GetLeaveHistory(userId);
        }

        public class UserBAL
        {
            private UserDAL _dal;

            public UserBAL()
            {
                _dal = new UserDAL();
            }

            //public UserModel? AuthenticateManager(string email, string password)
            //{
            //    Non -static call using _dal or AccountBAL's GetUserByEmail
            //    var accountBAL = new AccountBAL();
            //    var user = accountBAL.GetUserByEmail(email);

            //    if (user != null)
            //    {
            //        Replace 'Password' with actual DB column from your DAL if exists
            //        if (password == "12345") // Temporary: hardcoded password for demo
            //            {
            //                Check role
            //            if (user.RoleName == "Manager")
            //                    return user;
            //            }
            //    }
            //    return null;
            //}

            public List<LeaveRequestVM> GetAllLeaveRequests()
            {
                return _dal.GetAllLeaveRequests();
            }

            public void UpdateLeaveStatus(int leaveId, string status)
            {
                _dal.UpdateLeaveStatus(leaveId, status);
            }

        }

    }
}