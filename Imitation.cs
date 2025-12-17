using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserInterfaceWatchSulemanov
{
    internal class Imitation
    {
        static private Imitation imitation;
        private Imitation() { }
        static public Imitation Instance()
        {
            if (imitation == null)
            {
                imitation = new Imitation();
            }
            return imitation;
        }
        static public string GetTimeArduino()
        {
            if (Model.handInputTime)
                return Model.newHandTimeStamp.ToString("HH:mm");
            else
                return DateTime.Now.ToString("HH:mm");
        }
        static public string GetDateArduino()
        {
            if (Model.handInputTime)
                return Model.newHandTimeStamp.ToString("d");
            else
                return DateTime.Now.ToString("d");
        }
    }
}
