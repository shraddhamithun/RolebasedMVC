using Microsoft.Data.SqlClient;
using RoleBasedJwt3TierMVC.Helpers;
using RoleBasedJwt3TierMVC.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace RoleBasedJwt3TierMVC.DAL
{
    public class SkillDAL
    {
        public List<SkillModel> GetSkills()
        {
            List<SkillModel> list = new List<SkillModel>();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT SkillId, SkillName FROM Skills", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new SkillModel
                    {
                        SkillId = Convert.ToInt32(dr["SkillId"]),
                        SkillName = dr["SkillName"].ToString()
                    });
                }
            }

            return list;
        }
    }
}
