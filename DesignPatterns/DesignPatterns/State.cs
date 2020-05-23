using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadState()
        {
            // Looks very much like a bridge to me
            // Used when a state is an object with methods, and not just a set of variables
            Close();
        }
    }

}