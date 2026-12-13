using IgnatTeodoraLab7;

namespace IgnatTeodoraLab7
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ListPage), typeof(ListPage));
        }
    }
}
