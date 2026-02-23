using Microsoft.Data.SqlClient;
using RoleBasedJwt3TierMVC.Models;
using RoleBasedJwt3TierMVC.Helpers;
using System.Collections.Generic;
using System.Data;

namespace RoleBasedJwt3TierMVC.DAL
{
    public class ApplicationDAL
    {
        // 🔹 HR : Get all applications
        public List<ApplicationVM> GetApplications()
        {
            List<ApplicationVM> list = new();

            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", "GET_APPLICATIONS");

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new ApplicationVM
                {
                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                    FullName = dr["FullName"].ToString(),
                    Email = dr["Email"].ToString(),
                    SkillName = dr["SkillName"].ToString(),
                    ResumePath = dr["ResumePath"] == DBNull.Value ? "" : dr["ResumePath"].ToString(),
                    AppliedDate = Convert.ToDateTime(dr["AppliedDate"]),
                    Status = dr["Status"].ToString(),
                    ExamScore = dr["ExamScore"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(dr["ExamScore"]),

                });
            }
            return list;
        }

        // 🔹 HR : Update application status
        public void UpdateStatus(int applicationId, string status)
        {
            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "UPDATE_STATUS");
            cmd.Parameters.AddWithValue("@ApplicationId", applicationId);
            cmd.Parameters.AddWithValue("@Status", status);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // 🔹 HR Dashboard : Position wise count
        public List<PositionCountVM> GetPositionWiseCount()
        {
            List<PositionCountVM> list = new();

            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", "GET_POSITION_WISE_COUNT");

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new PositionCountVM
                {
                    SkillName = dr["SkillName"].ToString(),
                    TotalCount = Convert.ToInt32(dr["TotalCount"])
                });
            }
            return list;
        }
        public List<ApplicationVM> GetApplications(string skill)
        {
            List<ApplicationVM> list = new();

            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "GET_APPLICATIONS");
            cmd.Parameters.AddWithValue("@SkillName",
                string.IsNullOrEmpty(skill) ? DBNull.Value : skill);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ApplicationVM
                {
                    ApplicationId = Convert.ToInt32(dr["ApplicationId"]),
                    FullName = dr["FullName"].ToString(),
                    Email = dr["Email"].ToString(),
                    SkillName = dr["SkillName"].ToString(),
                    ResumePath = dr["ResumePath"].ToString(),
                    AppliedDate = Convert.ToDateTime(dr["AppliedDate"]),
                    Status = dr["Status"].ToString()
                });
            }

            return list;
        }
        public void ApproveApplication(int applicationId, string remark)
        {
            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "APPROVE_APPLICATION");
            cmd.Parameters.AddWithValue("@ApplicationId", applicationId);
            cmd.Parameters.AddWithValue("@Status", remark);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void RejectApplication(int applicationId, string remark)
        {
            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "REJECT_APPLICATION");
            cmd.Parameters.AddWithValue("@ApplicationId", applicationId);
            cmd.Parameters.AddWithValue("@Remark", remark);

            con.Open();
            cmd.ExecuteNonQuery();
        }
        public string GetActiveExamLink()
        {
            using SqlConnection con = DbHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand("SELECT TOP 1 GoogleFormLink FROM Exams ORDER BY StartDate DESC", con);
            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }
        public void CreateEmployee(string fullName, string email, string education)
        {
            using SqlConnection con = DbHelper.GetConnection();
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "CREATE_EMPLOYEE");
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@SkillName", education); // reuse parameter

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public ApplicationVM GetApplicationById(int applicationId)
        {
            ApplicationVM app = null;

            using SqlConnection con = DbHelper.GetConnection();
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "GET_APPLICATION_BY_ID");
                cmd.Parameters.AddWithValue("@ApplicationId", applicationId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    app = new ApplicationVM
                    {
                        ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Status = reader["Status"].ToString()
                    };
                }
            }

            return app;
        }


    }
}