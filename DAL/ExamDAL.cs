using Microsoft.Data.SqlClient;
using RoleBasedJwt3TierMVC.Helpers;
using System.Data;

public class ExamDAL
{
    public string GetActiveExamLink()
    {
        using SqlConnection con = DbHelper.GetConnection();
        using SqlCommand cmd = new SqlCommand("SELECT TOP 1 GoogleFormLink FROM Exams ORDER BY StartDate DESC", con);
        con.Open();
        return cmd.ExecuteScalar()?.ToString();
    }
}
