using System;
using System.Linq;

namespace SQLExtended.ResultsGrid.Find
{
    internal interface IGridFindHost
    {
        void ReportStatus(GridFindStatus status);
    }
}
