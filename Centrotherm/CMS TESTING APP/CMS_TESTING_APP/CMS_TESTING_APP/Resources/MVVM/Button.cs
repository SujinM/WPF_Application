using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CMS_TESTING_APP.Resources.MVVM
{
    public class UCButton : RadioButton
    {
        static UCButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(UCButton), new FrameworkPropertyMetadata(typeof(UCButton)));
        }
    }
}
