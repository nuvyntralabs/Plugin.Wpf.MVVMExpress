# Known limitations — Plugin.Wpf.MVVMExpress 1.0

- No Shell host. Use a `Frame` named `NavigationHost`.
- Toasts require an `AdornerDecorator` around window content. The presenter never replaces `Window.Content`.
- Host / Navigation / Dialogs target `net10.0-windows10.0.17763.0` and pack on Windows CI.
- Source generators, Reactive, CommunityToolkit compatibility, `UseDeepLinks`, and `UseSecureSessionAuth` are out of 1.0.
- This family is not a Windows TFM of `Plugin.Maui.MVVMExpress`.
