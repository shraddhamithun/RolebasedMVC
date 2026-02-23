using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoleBasedJwt3TierMVC.Models
{
    public class ApplicationVM
    {

         
            public int ApplicationId { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Mobile { get; set; }         
            public string SkillName { get; set; }
            public string ResumePath { get; set; }
            public DateTime AppliedDate { get; set; }
            public string Status { get; set; }
            public int AssessmentScore { get; set; }
        public string Remark { get; set; }
        public string Score { get; set; }
        
        // NEW PROPERTY (Add this)
        public int NumericScore
        {
            get
            {
                if (string.IsNullOrEmpty(Score))
                    return 0;

                var parts = Score.Split('/');

                if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int result))
                    return result;

                return 0;
            }
        }
        public int? ExamScore { get; set; }

    }


}
    




