using RoleBasedJwt3TierMVC.DAL;
using RoleBasedJwt3TierMVC.Models;
using System.Collections.Generic;

namespace RoleBasedJwt3TierMVC.BAL
{
    public class ApplicationBAL
    {
         
        private readonly ApplicationDAL _dal;
        //private readonly ApplicationDAL _applicationDAL;

        public ApplicationBAL(ApplicationDAL dal)
        {
            _dal = dal;
        }

        public List<ApplicationVM> GetApplications()
        {
            return _dal.GetApplications();
        }

        public void UpdateStatus(int applicationId, string status)
        {
            _dal.UpdateStatus(applicationId, status);
        }

        public List<PositionCountVM> GetPositionWiseCount()
        {
            return _dal.GetPositionWiseCount();
        }
        public List<ApplicationVM> GetApplications(string skill)
        {
            return _dal.GetApplications(skill);
        }
        public void ApproveApplication(int applicationId, string remark)
        {
            _dal.ApproveApplication(applicationId, remark);
        }
        public void RejectApplication(int applicationId, string remark)
        {
            _dal.RejectApplication(applicationId, remark);
        }
        public void CreateEmployeeFromApplication(ApplicationVM app)
        {
            _dal.CreateEmployee(app.FullName, app.Email, app.SkillName);
        }
        public ApplicationVM GetApplicationById(int id)
        {
            return _dal.GetApplicationById(id);
        }

    }
}