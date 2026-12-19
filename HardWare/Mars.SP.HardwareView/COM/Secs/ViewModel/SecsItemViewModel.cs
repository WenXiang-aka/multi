using Secs4Net.Json;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Mars.SP.HardwareView
{
    public class SecsItemViewModel : TreeViewItemViewModel
    {
        readonly Item _secsItem;
        public SecsItemViewModel(Item item, SecsMessageViewModel secsMsg)
            : base(secsMsg, lazyLoadChildren: item.Format == SecsFormat.List && item.Count > 0)
        {
            _secsItem = item;
        }

        public SecsItemViewModel(Item item, SecsItemViewModel parentItem)
            : base(parentItem, lazyLoadChildren: item.Format == SecsFormat.List && item.Count > 0)
        {
            _secsItem = item;
        }

        protected override void LoadChildren()
        {
            foreach (Item item in _secsItem.Items)
            {
                base.Children.Add(new SecsItemViewModel(item, this));
            }
        }

        public string Name
            => _secsItem.ToString();

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions()
        {
            WriteIndented = true,
            Converters =
            {
                new ItemJsonConverter(),
            }
        };

        public override string ToString()
            => JsonSerializer.Serialize(_secsItem, JsonOptions);
    }
}
