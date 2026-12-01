namespace MyFinalApp;
using Views;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(ConnectAccountsPage), typeof(ConnectAccountsPage));
		Routing.RegisterRoute(nameof(PlaylistTransferPage), typeof(PlaylistTransferPage));
		Routing.RegisterRoute(nameof(MyPlaylistsPage), typeof(MyPlaylistsPage));
		Routing.RegisterRoute(nameof(AIRecommendationsPage), typeof(AIRecommendationsPage));
		Routing.RegisterRoute(nameof(ListeningStatisticsPage), typeof(ListeningStatisticsPage));
		Routing.RegisterRoute(nameof(TransferHistoryPage), typeof(TransferHistoryPage));
	}
}
