using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_10.Services { 
    public class KeyEventArgs : EventArgs
{
    public ConsoleKeyInfo KeyInfo { get; set; }
    }
public delegate void KeyPressDelegate(object sender, KeyEventArgs args);
    internal class KeyClass
    {
        public event KeyPressDelegate keyPressEvent;
        public void KeyPress(KeyEventArgs args)
        {
            keyPressEvent?.Invoke(this, args);
        }
    }
}
