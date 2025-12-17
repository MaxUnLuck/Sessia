using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceWatchSulemanov
{
    internal class FrameSwapClass
    {
        static private FrameSwapClass frameSwap;
        private FrameSwapClass() { }
        static public FrameSwapClass GetInstance() 
        {
            if (frameSwap == null)
            {
                frameSwap = new FrameSwapClass();
            }
            return frameSwap; 
        }
        static public bool isSave = true;
        public void Swap()
        {
            isSave = !isSave;
        }
    }
}
