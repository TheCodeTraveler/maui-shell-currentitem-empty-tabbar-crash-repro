// Plain .NET MAUI in a console app: the code at fault is cross-platform, so no device is needed.
using System.Reflection;

DispatcherProvider.SetCurrent(new InlineDispatcherProvider());

var repro = args is [var first, ..] ? first : "bug";
Console.WriteLine($".NET MAUI {typeof(Shell).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");

var isAsExpected = repro switch
{
	"bug" => Throws<NullReferenceException>("CurrentItem = a TabBar whose tabs are all hidden", () =>
		{
			var (shell, tabBar, tab) = CreateShellWithHiddenTab();
			shell.CurrentItem = tabBar;
			tab.IsVisible = true;
		})
		& Throws<NullReferenceException>("CurrentItem = a TabBar with no tabs yet", () =>
		{
			var shell = new Shell();
			var tabBar = new TabBar();
			shell.Items.Add(tabBar);
			shell.CurrentItem = tabBar;
			tabBar.Items.Add(new ShellContent { Content = new ContentPage() });
		}),
	"control" => OpensTheTab("the same hidden tab, CurrentItem not set", () =>
		{
			var (shell, _, tab) = CreateShellWithHiddenTab();
			tab.IsVisible = true;
			return shell;
		}),
	"fix" => OpensTheTab("the tab shown first, then CurrentItem", () =>
		{
			var (shell, tabBar, tab) = CreateShellWithHiddenTab();
			tab.IsVisible = true;
			shell.CurrentItem = tabBar;
			return shell;
		}),
	_ => throw new ArgumentException("Use bug, control or fix.")
};

Console.WriteLine($"{repro}: {(isAsExpected ? "as expected" : "NOT as expected")}");
return isAsExpected ? 0 : 1;

static (Shell Shell, TabBar TabBar, ShellContent Tab) CreateShellWithHiddenTab()
{
	var tab = new ShellContent { Content = new ContentPage(), IsVisible = false };
	var tabBar = new TabBar { Items = { tab } };
	return (new Shell { Items = { tabBar } }, tabBar, tab);
}

static bool Throws<TException>(string name, Action run) where TException : Exception
{
	try
	{
		run();
	}
	catch (Exception exception)
	{
		Console.WriteLine($"{name}: {exception}");
		return exception.GetType() == typeof(TException);
	}

	Console.WriteLine($"{name}: no exception");
	return false;
}

static bool OpensTheTab(string name, Func<Shell> createShell)
{
	var currentPage = createShell().CurrentPage;
	Console.WriteLine($"{name}: no exception, current page {currentPage?.GetType().Name ?? "none"}");
	return currentPage is ContentPage;
}
