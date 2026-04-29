using System.Windows;
using System.Windows.Controls;

namespace Lab2
{
    /// <summary>
    /// Interaction logic for WorkSpace.xaml
    /// </summary>
    public partial class WorkSpace : UserControl
    {
        private string text { get; set; }
        public WorkSpace(string text)
        {
            InitializeComponent();
            this.text = text;
            LoadText();
        }

        public void LoadText()
        {
            TextField.Text = text ?? "";
        }
    }
}
