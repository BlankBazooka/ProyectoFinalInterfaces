using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Wiki.ViewModels;

namespace Wiki.Views
{
    public partial class DatosSujetoView : UserControl
    {
        public DatosSujetoView()
        {
            InitializeComponent();
            this.DataContext = new ViewModels.DatosSujetoView();
        }
    }
}
