using Microsoft.Data.SqlClient;
using Models;
using RoleBasedJwt3TierMVC.Helpers;
using RoleBasedJwt3TierMVC.Models;
using System.Data;
using System.Data.Common;

namespace RoleBasedJwt3TierMVC.DAL
{
    public class AccountDAL
    {
        public int Register(RegisterVM model)
        {
            using var con = DbHelper.GetConnection();
            using var cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "REGISTER");
            cmd.Parameters.AddWithValue("@FullName", model.FullName);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", PasswordHelper.HashPassword(model.Password));
            cmd.Parameters.AddWithValue("@RoleId", 1);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public UserModel Login(LoginVM model)
        {
            using var con = DbHelper.GetConnection();
            using var cmd = new SqlCommand("sp_UserAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Flag", "LOGIN");
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", PasswordHelper.HashPassword(model.Password));

            con.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                return new UserModel
                {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    FullName = dr["FullName"].ToString(),
                    Email = dr["Email"].ToString(),
                    RoleName = dr["RoleName"].ToString()
                };
            }
            return null;
        }

        public List<RoleModel> GetRoles()
        {
            var list = new List<RoleModel>();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_UserAccount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Flag", SqlDbType.VarChar).Value = "GETROLES";

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new RoleModel
                            {
                                RoleId = Convert.ToInt32(dr["RoleId"]),
                                RoleName = dr["RoleName"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        public int ApplyForSkill(int userId, string skillName, string resumePath)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "APPLY");
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@SkillName", skillName);
                cmd.Parameters.AddWithValue("@ResumePath", resumePath);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public UserModel GetUserByEmail(string email)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT UserId, FullName, Email, RoleId FROM Users WHERE Email=@Email", con);
                cmd.Parameters.AddWithValue("@Email", email);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new UserModel
                    {
                        UserId = Convert.ToInt32(dr["UserId"]),
                        FullName = dr["FullName"].ToString(),
                        Email = dr["Email"].ToString(),
                        RoleId = Convert.ToInt32(dr["RoleId"])
                    };
                }
                return null;
            }

        }
        public ApplicationVM GetUserApplication(int userId, string skillName)
        {
            ApplicationVM model = null;

            using (SqlConnection con = DbHelper.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("sp_UserAccount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Flag", SqlDbType.NVarChar).Value = "GETAPPLICATION";
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@SkillName", SqlDbType.VarChar).Value = skillName.Trim();

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.HasRows && dr.Read())
                        {
                            model = new ApplicationVM
                            {
                                SkillName = dr["SkillName"].ToString(),
                                ResumePath = dr["ResumePath"] == DBNull.Value ? null : dr["ResumePath"].ToString(),
                                AppliedDate = Convert.ToDateTime(dr["AppliedDate"])
                            };
                        }
                    }
                }
            }

            return model;
        }

        public List<PositionCountVM> GetPositionWiseCount()
        {
            List<PositionCountVM> list = new List<PositionCountVM>();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "GET_POSITION_WISE_COUNT");

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new PositionCountVM
                    {
                        SkillName = dr["SkillName"].ToString(),
                        TotalCount = Convert.ToInt32(dr["TotalCount"])
                    });
                }
            }

            return list;
        }
        public int ApplyLeave(LeaveRequest model)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "APPLY_LEAVE");
                cmd.Parameters.AddWithValue("@UserId", model.UserId);
                cmd.Parameters.AddWithValue("@LeaveType", model.LeaveType);
                cmd.Parameters.AddWithValue("@FromDate", model.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", model.ToDate);
                cmd.Parameters.AddWithValue("@Reason", model.Reason);
                cmd.Parameters.AddWithValue("@Status", model.Status);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public List<LeaveRequest> GetLeaveHistory(int userId)
        {
            List<LeaveRequest> list = new List<LeaveRequest>();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Flag", "GET_LEAVE_HISTORY");
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new LeaveRequest
                    {
                        LeaveId = Convert.ToInt32(dr["LeaveId"]),
                        LeaveType = dr["LeaveType"].ToString(),
                        FromDate = Convert.ToDateTime(dr["FromDate"]),
                        ToDate = Convert.ToDateTime(dr["ToDate"]),
                        Reason = dr["Reason"].ToString(),
                        Status = dr["Status"].ToString()
                    });
                }
            }

            return list;
        }

        public class UserDAL
        {


            // Manager  leave requests fetch 
            public List<LeaveRequestVM> GetAllLeaveRequests()
            {
                var list = new List<LeaveRequestVM>();

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_UserAccount", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Flag", "GET_ALL_LEAVES");
                    cmd.Parameters.AddWithValue("@UserId", DBNull.Value); // NULL = all users

                    con.Open();
                    var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        list.Add(new LeaveRequestVM
                        {
                            LeaveId = Convert.ToInt32(reader["LeaveId"]),
                            EmployeeName = reader["FullName"].ToString(), // Users table join करून FullName घ्या
                            LeaveType = reader["LeaveType"].ToString(),
                            FromDate = Convert.ToDateTime(reader["FromDate"]),
                            ToDate = Convert.ToDateTime(reader["ToDate"]),
                            Reason = reader["Reason"].ToString(),
                            Status = reader["Status"].ToString(),
                            AppliedDate = Convert.ToDateTime(reader["AppliedDate"])
                        });
                    }
                }

                return list;
            }

            // Leave approve / reject
            public void UpdateLeaveStatus(int leaveId, string status)
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UserAccount", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Flag", "UPDATE_LEAVE_STATUS");
                        cmd.Parameters.AddWithValue("@LeaveId", leaveId);
                        cmd.Parameters.AddWithValue("@Status", status);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }


        }

    }
}
