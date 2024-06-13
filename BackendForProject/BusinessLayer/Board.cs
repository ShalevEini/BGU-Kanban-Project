using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class Board
    {
        internal string name;
        internal int backlogLimit;
        internal int inprogressLimit;
        internal int doneLimit;

        internal Board(string name)
        {
            this.name = name;
            this.backlogLimit = int.MaxValue;
            this.inprogressLimit = int.MaxValue;
            this.doneLimit = int.MaxValue;
        }

        internal Board(string name, int backlogLimit, int inprogressLimit, int doneLimit)
        {
            this.name = name;
            this.backlogLimit = backlogLimit;
            this.inprogressLimit = inprogressLimit;
            this.doneLimit = doneLimit;
        }


    }
}
