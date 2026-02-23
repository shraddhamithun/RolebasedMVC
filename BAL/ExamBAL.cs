using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ExamBAL
{
    private readonly ExamDAL _dal;

    public ExamBAL(ExamDAL dal)
    {
        _dal = dal;
    }

    public string GetActiveExamLink()
    {
        return _dal.GetActiveExamLink();
    }
}
