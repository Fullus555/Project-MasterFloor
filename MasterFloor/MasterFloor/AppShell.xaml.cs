using MasterFloor.Views;
namespace MasterFloor
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(PartnerPage),
                typeof(PartnerPage));

            Routing.RegisterRoute(
                nameof(PartnerHistoryPage),
                typeof(PartnerHistoryPage));
        }
    }
}
