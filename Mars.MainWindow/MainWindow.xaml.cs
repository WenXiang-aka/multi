using MaterialDesignColors;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.MainWindow
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
           
        }

        private void SetTheme()
        {
            var paletteHelper = new PaletteHelper();
            //Retrieve the app's existing theme
            Theme theme = paletteHelper.GetTheme();
            //Change the base theme to Dark
            //or theme.SetBaseTheme(Theme.Light);
            //Change all of the primary colors to Red
            theme.SetPrimaryColor(Colors.DeepSkyBlue);
            //Change all of the secondary colors to Blue
            theme.SetSecondaryColor(Colors.Lime);
            //You can also change a single color on the theme, and optionally set the corresponding foreground color
            theme.PrimaryMid = new ColorPair(Colors.Brown, Colors.White);
            //Change the app's current theme
            paletteHelper.SetTheme(theme);
        }
    }
}
