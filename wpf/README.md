# WPF

This sample shows how a WPF application can be built on top of `Microsoft.Extensions.Hosting`.
It consists of three small libraries and a [sample application](src/Wpf.Sample) using them.

## Dependency Injection (`Wpf.Hosting`)

This library integrates a `Microsoft.Extensions.Hosting` service provider into a WPF application.
It uses a [derived `Application`](src/Wpf.Hosting/HostingApplication.cs) to manage the `IHost`.
A [`WpfLifetime`](src/Wpf.Hosting/WpfLifetime.cs) is used to synchronise the host lifecycle with the WPF lifecycle:

* The host starts once the WPF dispatcher is idle, so the main window exists when hosted services start.
* Stopping the host (e.g. via `IHostApplicationLifetime.StopApplication`) shuts the WPF application down.

## Commands (`Wpf.Interaction`)

This library provides asynchronous commands for view models.

* [`IAsyncCommand`](src/Wpf.Interaction/IAsyncCommand.cs) is an `ICommand` whose execution returns a `ValueTask`.
* [`Command.Create`](src/Wpf.Interaction/Command.cs) creates commands from synchronous or asynchronous delegates.
* An [`ICommandContext`](src/Wpf.Interaction/ICommandContext.cs) groups commands such that only one of them runs at a time.
While a command runs, all other commands in the same context cannot execute, which prevents e.g. double clicks or concurrent actions.
The sample registers a single [`CommandContext`](src/Wpf.Interaction/CommandContext.cs) for the whole application.

See [`HomePageViewModel`](src/Wpf.Sample/HomePageViewModel.cs) for usage (the "Slow" button disables all buttons while it runs).

## Navigation (`Wpf.Navigation`)

This library connects WPF page navigation with dependency injection.

* Each page gets its own DI scope for the duration it is displayed.
The [`NavigationScopeService`](src/Wpf.Navigation/NavigationScopeService.cs) creates a scope when a page is navigated to and disposes it when the page is navigated away from.
* The view model of a page is resolved from that scope and assigned as `DataContext`.
Pages are mapped to view models through `ViewModelProviderOptions` (see [`ApplicationServiceCollectionExtensions`](src/Wpf.Sample/ApplicationServiceCollectionExtensions.cs)).
* [`Navigation.Create`](src/Wpf.Navigation/Navigation.cs) creates navigation commands which take the page's `NavigationService` as command parameter.
These commands participate in a command context like any other command.
