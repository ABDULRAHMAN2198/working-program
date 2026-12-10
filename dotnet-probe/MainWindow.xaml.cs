using System;
using System.Windows;

namespace Probe
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Info.Text = ".NET " + Environment.Version + " on " + Environment.OSVersion + " (" + Environment.MachineName + ")";
        }
    }
}
