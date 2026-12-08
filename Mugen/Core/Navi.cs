using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mugen.Core
{
    public class Navi
    {
        public bool _onMouseOver = false;  // trigger :Mouse over the Node
        public bool _isMouseOver = false;  // status : Mouse over the Node

        public bool _onMouseOut = false;   // trigger : Mouse out of Node
        public bool _isMouseOut = false;   // statuc : Mouse out of Node

        public bool _isClickable = false; // status : Node is Clickable 
        public bool _onClick = false; // trigger : Node is Clicked
        public bool _isClick = false; // status : Node is Clicked

        public bool _onPress = false; // trigger : on pressed navi
        public bool _isPress = false; // status : is pressed navi

        public bool _onRelease = false; // trigger : on pressed navi
        public bool _isRelease = false; // status : is pressed navi

        public bool _isFocusable = true; // focusable by default !
        public bool _onFocus = false; // trigger : is focused navi
        public bool _isFocus = false; // status : is focused navi
    }
}
