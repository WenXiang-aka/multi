using Mars.SP.HardWare;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardwareView
{
    public class SecsMessageCollectionViewModel
    {
        readonly SecsMessageList _msgList;

        public SecsMessageCollectionViewModel(SecsMessageList secsMsgList)
        {
            _msgList = secsMsgList;
        }

        public IEnumerable<SecsMessageViewModel> SecsMessages
        {
            get
            {
                if (_msgList != null)
                {
                    foreach (SecsMessage msg in _msgList)
                        yield return new SecsMessageViewModel(msg);
                }
            }
        }
    }
}
