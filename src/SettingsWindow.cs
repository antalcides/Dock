using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;

namespace XerifeDock
{
    /// <summary>Ventana de configuración de Xerife Dock, completamente en español.</summary>
    public partial class SettingsWindow : Window
    {
        public const string Version = "1.4.2";
        readonly DockController dock;
        readonly Settings st;
        readonly StackPanel content = new StackPanel { Margin = new Thickness(28, 18, 28, 28) };
        readonly StackPanel nav = new StackPanel { Margin = new Thickness(10, 0, 10, 10) };
        readonly ScrollViewer scroll;
        Brush fg, sub, card, line, accent;
        string page = "Dock";
        string wallTarget = "todas";   // Papéis de Parede: aplicar em todas, nesta Mesa ou numa tela
        bool light;

        readonly bool welcome;

        public SettingsWindow(DockController d, bool welcomeMode = false)
        {
            dock = d; st = d.St; welcome = welcomeMode;
            accent = Theme.AccentBrush;
            if (welcome) page = "Bem-vindo";
            if (Program.TestMode) try { string f = Path.Combine(Settings.Dir, "pagina_teste.txt"); if (File.Exists(f)) page = File.ReadAllText(f, System.Text.Encoding.UTF8).Trim(); } catch { }
            Title = welcome ? "Te damos la bienvenida a Xerife Dock" : "Ajustes del sistema";
            Width = 920; Height = 660; MinWidth = 760; MinHeight = 480;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = Theme.UiFont; FontSize = 13;
            light = Theme.Light;
            Background = Native.IsWin11 ? Brushes.Transparent : new SolidColorBrush(light ? Color.FromRgb(243, 243, 246) : Color.FromRgb(32, 32, 36));
            var logoImg = Installer.Logo(); if (logoImg != null) Icon = logoImg;
            WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 38, GlassFrameThickness = Native.IsWin11 ? new Thickness(-1) : new Thickness(0), ResizeBorderThickness = new Thickness(6), UseAeroCaptionButtons = true });
            SourceInitialized += delegate
            {
                var h = new WindowInteropHelper(this).Handle;
                var src = HwndSource.FromHwnd(h);
                if (src != null && Native.IsWin11) src.CompositionTarget.BackgroundColor = Colors.Transparent;
                int dark = light ? 0 : 1; Native.DwmSetWindowAttribute(h, 20, ref dark, 4);
                int mica = 2; Native.DwmSetWindowAttribute(h, 38, ref mica, 4);   // Mica (vidro do Windows 11)
            };

            fg = new SolidColorBrush(light ? Color.FromArgb(235, 0, 0, 0) : Color.FromArgb(245, 255, 255, 255));
            sub = new SolidColorBrush(light ? Color.FromArgb(140, 0, 0, 0) : Color.FromArgb(150, 255, 255, 255));
            card = new SolidColorBrush(light ? Color.FromArgb(170, 255, 255, 255) : Color.FromArgb(60, 255, 255, 255));
            line = new SolidColorBrush(light ? Color.FromArgb(25, 0, 0, 0) : Color.FromArgb(28, 255, 255, 255));
            Foreground = fg;

            var root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(236) });
            root.ColumnDefinitions.Add(new ColumnDefinition());
            var sideGrid = new DockPanel();
            var top = SidebarTop(); DockPanel.SetDock(top, System.Windows.Controls.Dock.Top); sideGrid.Children.Add(top);
            sideGrid.Children.Add(new ScrollViewer { Content = nav, VerticalScrollBarVisibility = ScrollBarVisibility.Hidden });
            var side = new Border { Background = new SolidColorBrush(light ? Color.FromArgb(40, 255, 255, 255) : Color.FromArgb(40, 0, 0, 0)), Child = sideGrid };
            root.Children.Add(side);
            scroll = new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 30, 0, 0) };
            var right = new DockPanel();
            right.Children.Add(scroll);
            Grid.SetColumn(right, 1);
            root.Children.Add(right);
            Content = root;
            BuildNav();
            Show(page);
            if (Environment.GetEnvironmentVariable("XDOCK_DEBUG") == "1")
            {
                PreviewMouseDown += (s, e) => Program.Log("config: apertou em " + e.GetPosition(this) + " alvo=" + e.OriginalSource + " captura=" + Mouse.Captured);
                PreviewMouseUp += (s, e) => Program.Log("config: soltou em " + e.GetPosition(this) + " alvo=" + e.OriginalSource);
                PreviewMouseMove += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) Program.Log("config: arrastando " + e.GetPosition(this)); };
                LostMouseCapture += (s, e) => Program.Log("config: perdeu captura");
                Deactivated += (s, e) => Program.Log("config: desativada");
            }
        }


        /// <summary>Vai direto para uma página (ex.: aberta pelo menu da Área de Trabalho ou pela Central de Controle).</summary>
        public void GoTo(string p)
        {
            if (Array.IndexOf(Pages, p) < 0) return;
            page = p; BuildNav(); Show(p);
        }

        /// <summary>Lista para ligar/desligar itens e mudar a ordem (Central de Controle, itens da barra).</summary>
        FrameworkElement[] OrderList(string csv, string[] ids, string[] names, Action<string> set)
        {
            var on = (csv ?? "").Split(',').Select(x => x.Trim()).Where(x => Array.IndexOf(ids, x) >= 0).Distinct().ToList();
            var all = on.Concat(ids.Where(x => !on.Contains(x))).ToList();
            var rows = new List<FrameworkElement>();
            Action save = () => { set(string.Join(",", on.ToArray())); Show(page); };
            foreach (var id in all)
            {
                string cur = id;
                bool enabled = on.Contains(id);
                int idx = on.IndexOf(id);
                var sp = new StackPanel { Orientation = Orientation.Horizontal };
                Func<string, bool, Action, Border> btn = (txt, ok, a) =>
                {
                    var b = new Border { Width = 30, Height = 26, CornerRadius = new CornerRadius(7), Margin = new Thickness(0, 0, 6, 0), Cursor = ok ? Cursors.Hand : null, Opacity = ok ? 1 : 0.3,
                        Background = new SolidColorBrush(light ? Color.FromArgb(230, 255, 255, 255) : Color.FromArgb(60, 255, 255, 255)), BorderBrush = line, BorderThickness = new Thickness(1),
                        Child = new TextBlock { Text = txt, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } };
                    if (ok) b.MouseLeftButtonUp += delegate { a(); };
                    return b;
                };
                sp.Children.Add(btn("↑", enabled && idx > 0, () => { on.RemoveAt(idx); on.Insert(idx - 1, cur); save(); }));
                sp.Children.Add(btn("↓", enabled && idx < on.Count - 1, () => { on.RemoveAt(idx); on.Insert(idx + 1, cur); save(); }));
                sp.Children.Add(Switch(enabled, v => { if (v) on.Add(cur); else on.Remove(cur); save(); }));
                rows.Add(Row(names[Array.IndexOf(ids, id)], null, sp));
            }
            return rows.ToArray();
        }

        bool HasWidget(string id) { return ("," + (st.Widgets ?? "") + ",").Contains("," + id + ","); }

        void SetWidget(string id, bool on)
        {
            var list = (st.Widgets ?? "").Split(',').Where(x => x.Trim().Length > 0 && x != id).ToList();
            if (on) list.Add(id);
            st.Widgets = string.Join(",", list.ToArray());
            dock.Apply("widgets");
        }

        /// <summary>Bolinhas de cor (cor de destaque), como em Ajustes › Aparência do macOS.</summary>
        Grid AccentRow()
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var n in Theme.AccentNames)
            {
                string name = n;
                bool sel = st.Accent == name;
                var dot = new System.Windows.Shapes.Ellipse { Width = 18, Height = 18, Fill = new SolidColorBrush(Theme.AccentOf(name)) };
                var ring = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), BorderThickness = new Thickness(2), BorderBrush = sel ? fg : Brushes.Transparent, Child = dot,
                    Margin = new Thickness(2, 0, 2, 0), Cursor = Cursors.Hand, Background = Brushes.Transparent, ToolTip = AccentLabel(name) };
                ring.MouseLeftButtonUp += delegate { st.Accent = name; dock.Apply("vidro"); accent = Theme.AccentBrush; BuildNav(); Show(page); };
                sp.Children.Add(ring);
            }
            return Row("Color de acento", "Se usa en menús, selecciones, interruptores y controles.", sp);
        }

        static string AccentLabel(string name)
        {
            switch (name)
            {
                case "azul": return "Azul";
                case "roxo": return "Morado";
                case "rosa": return "Rosa";
                case "vermelho": return "Rojo";
                case "laranja": return "Naranja";
                case "amarelo": return "Amarillo";
                case "verde": return "Verde";
                case "grafite": return "Grafito";
                case "padrão": return "Predeterminado";
                default: return name;
            }
        }

        /// <summary>Cor de destaque própria para alguns programas (vale enquanto o programa está em primeiro plano).</summary>
        Grid AppAccentRow()
        {
            var map = Theme.AppAccentMap();
            string resumo = map.Count == 0 ? "Ninguna aplicación tiene un color propio." : string.Join(", ", map.Select(kv => kv.Key + " (" + AccentLabel(kv.Value) + ")"));
            return ButtonRow("Color de acento por aplicación", "Los menús y las selecciones cambian de color cuando la aplicación está en primer plano. " + resumo, map.Count == 0 ? "Elegir…" : "Cambiar…", () =>
            {
                var menu = Theme.NewMenu();
                var apps = Process.GetProcesses().Where(pr => { try { return pr.MainWindowHandle != IntPtr.Zero && pr.Id != Process.GetCurrentProcess().Id; } catch { return false; } })
                    .Select(pr => pr.ProcessName.ToLowerInvariant()).Distinct().OrderBy(n => n).ToList();
                foreach (var a in apps)
                {
                    string app = a;
                    var item = new MenuItem { Header = app + (map.ContainsKey(app) ? "  •  " + AccentLabel(map[app]) : "") };
                    foreach (var cname in new[] { "padrão" }.Concat(Theme.AccentNames))
                    {
                        string cn = cname;
                        var sub = new MenuItem { Header = AccentLabel(cn), IsChecked = map.ContainsKey(app) ? map[app] == cn : cn == "padrão" };
                        if (cn != "padrão") sub.Icon = new System.Windows.Shapes.Ellipse { Width = 12, Height = 12, Fill = new SolidColorBrush(Theme.AccentOf(cn)) };
                        sub.Click += delegate
                        {
                            if (cn == "padrão") map.Remove(app); else map[app] = cn;
                            st.AppAccents = string.Join("|", map.Select(kv => kv.Key + "=" + kv.Value)); st.Save(); Show(page);
                        };
                        item.Items.Add(sub);
                    }
                    menu.Items.Add(item);
                }
                if (apps.Count == 0) menu.Items.Add(new MenuItem { Header = "Abre primero la aplicación", IsEnabled = false });
                menu.IsOpen = true;
            });
        }

        /// <summary>Atalho de teclado: clique e aperte a combinação nova. Backspace desativa, Esc cancela.</summary>
        Grid HotkeyRow(string label, string current, Action<string> set)
        {
            Func<string> text = () => string.IsNullOrEmpty(current) ? "Desactivado" : Hotkeys.DisplayCombo(current);
            var t = new TextBlock { Text = text(), HorizontalAlignment = HorizontalAlignment.Center };
            var b = new Border
            {
                CornerRadius = new CornerRadius(7), Padding = new Thickness(12, 5, 12, 5), Cursor = Cursors.Hand, MinWidth = 170, Focusable = true, FocusVisualStyle = null,
                Background = new SolidColorBrush(light ? Color.FromArgb(230, 255, 255, 255) : Color.FromArgb(70, 255, 255, 255)), BorderBrush = line, BorderThickness = new Thickness(1), Child = t
            };
            bool capturing = false;
            Action<bool> finish = changed =>
            {
                capturing = false; t.Text = text(); b.BorderBrush = line;
                if (changed) set(current);
                dock.Apply("atalhos");   // religa os atalhos
                if (changed) Dispatcher.BeginInvoke(new Action(() => Show(page)));   // atualiza a lista "em uso por outro programa"
            };
            b.MouseLeftButtonUp += delegate
            {
                if (capturing) return;
                capturing = true; t.Text = "Pulsa el atajo…"; b.BorderBrush = accent;
                dock.SuspendHotkeys();
                Keyboard.Focus(b);
            };
            b.PreviewKeyDown += (s, e) =>
            {
                if (!capturing) return;
                e.Handled = true;
                var key = e.Key == Key.System ? e.SystemKey : e.Key;
                if (key == Key.Escape) { finish(false); return; }
                if (key == Key.Back || key == Key.Delete) { current = ""; finish(true); return; }
                string combo = Hotkeys.FromKey(key, Keyboard.Modifiers);
                if (combo == null) return;   // ainda só modificadores, ou tecla sem Ctrl/Alt/Shift/Win
                current = combo; finish(true);
            };
            b.LostKeyboardFocus += delegate { if (capturing) finish(false); };
            return Row(label, null, b);
        }

        static readonly string[] CornerOpts = { "nenhum|Ninguna", "launchpad|Launchpad", "mission|Mission Control", "desktop|Escritorio", "spotlight|Spotlight", "notificacoes|Centro de notificaciones", "bloquear|Bloquear pantalla", "protetor|Salvapantallas" };

        void Show(string p)
        {
            content.Children.Clear();
            content.Children.Add(new TextBlock { Text = PageLabel(p), FontSize = 24, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 16) });
            switch (p)
            {
                case "Bem-vindo":
                    content.Children.Add(new TextBlock { Text = "Elige cómo quieres empezar. Después podrás cambiarlo todo aquí, en Ajustes (clic derecho en el Dock).", Foreground = sub, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 14) });
                    Card(
                        Toggle("Iniciar con Windows", Settings.Portable ? "Versión portátil: Windows abrirá Xerife Dock desde esta carpeta." : null, DockController.IsAutostart(), v => DockController.SetAutostart(v)),
                        Toggle("Ocultar la barra de tareas de Windows", "Permanecerá oculta mientras el Dock esté abierto. Los iconos de la bandeja seguirán disponibles en el botón ⌃ de la barra superior.", st.HideTaskbar, v => { st.HideTaskbar = v; dock.Apply("barra_tarefas"); }),
                        Toggle("Barra superior al estilo de macOS", null, st.ShowMenuBar, v => { st.ShowMenuBar = v; dock.Apply("barra"); }),
                        Segmented("Posición del Dock", new[] { "baixo|Abajo", "esquerda|Izquierda", "direita|Derecha" }, st.Position, v => { st.Position = v; dock.Apply("posicao"); }),
                        Segmented("Tema", new[] { "auto|Automático", "claro|Claro", "escuro|Oscuro" }, st.Theme, v => { st.Theme = v; dock.Apply("tema"); }));
                    Card(ButtonRow("¡Todo listo!", "Atajos: Alt+Espacio (Spotlight), Alt+F1 (Launchpad), Alt+F3 (Mission Control).", "Empezar", () => { st.Save(); Close(); }));
                    break;
                case "Dock":
                    Card(
                        Segmented("Posición en pantalla", new[] { "baixo|Abajo", "esquerda|Izquierda", "direita|Derecha" }, st.Position, v => { st.Position = v; dock.Apply("posicao"); }),
                        Toggle("Ocultar y mostrar el Dock automáticamente", "El Dock se oculta cuando una ventana cubre su zona y vuelve al acercar el cursor al borde.", st.AutoHide, v => { st.AutoHide = v; dock.Apply("posicao"); }),
                        Toggle("Ampliar al pasar el cursor", null, st.Magnify, v => { st.Magnify = v; dock.Apply("tamanho"); }),
                        Toggle("Usar Finder en lugar del Explorador", "El icono del Explorador de archivos en el Dock abrirá el Finder de Xerife Dock (iconos, lista, columnas, galería y etiquetas). También está en el menú del logotipo de la barra superior.", st.OwnFinder, v => { st.OwnFinder = v; st.Save(); }),
                        SliderRow("Tamaño de ampliación", 100, 240, st.MagnifyPct, v => v.ToString("0") + "%", v => { if ((int)v != st.MagnifyPct) { st.MagnifyPct = (int)v; dock.Apply("tamanho"); } }));
                    Card(Toggle("Mostrar aplicaciones recientes en el Dock", "Las últimas aplicaciones que cerraste (y que no están fijadas) aparecerán junto a las abiertas.", st.RecentApps, v => { st.RecentApps = v; dock.Apply("recentes"); }));
                    var mons = Native.Monitors();
                    if (mons.Count > 1)
                        Card(
                            Segmented("Monitor del Dock", mons.Select((m, i) => i + "|" + (i == 0 ? "Principal" : "Monitor " + (i + 1))).ToArray(), Math.Min(st.Monitor, mons.Count - 1).ToString(),
                                v => { st.Monitor = int.Parse(v); dock.Apply("posicao"); }),
                            Toggle("El Dock sigue el cursor entre monitores", "Acerca el cursor al borde de la otra pantalla y mantenlo un instante para que el Dock se mueva allí, como en macOS.", st.DockFollowsMouse, v => { st.DockFollowsMouse = v; st.Save(); }));
                    else
                        Hint("Con más de un monitor, el Dock se mueve a la pantalla cuyo borde toques con el cursor y la barra superior aparece en todas.");
                    Hint("Consejo: arrastra aplicaciones y carpetas al Dock para fijarlas. Suelta un archivo sobre una aplicación para abrirlo con ella o sobre la Papelera para eliminarlo. Arrastra un icono hacia fuera para quitarlo. Mantén pulsada una aplicación para ver sus ventanas.");
                    break;
                case "Tamanho e escala":
                    var mon0 = Native.Monitors().First().rcMonitor;
                    int pw = mon0.Right - mon0.Left, ph = mon0.Bottom - mon0.Top;
                    Card(
                        Toggle("Ajustar automáticamente a la pantalla", "Detectado: " + pw + "×" + ph + " (" + Aspect(pw, ph) + "), escala automática " + Settings.AutoFactor(ph / ((double)pw / SystemParameters.PrimaryScreenWidth)).ToString("0.00") + "×. Compatible con 1080p, 1440p, 4K, 8K, 21:9 y 32:9.", st.AutoScale, v => { st.AutoScale = v; dock.Apply("escala"); }),
                        SliderRow("Escala general", 50, 250, st.UiScale, v => v.ToString("0") + "%", v => { if ((int)v != st.UiScale) { st.UiScale = (int)v; dock.Apply("escala"); } }));
                    Card(
                        SliderRow("Tamaño de los iconos", 24, 128, st.IconSize, v => v.ToString("0") + " px", v => { if ((int)v != st.IconSize) { st.IconSize = (int)v; dock.Apply("tamanho"); } }),
                        SliderRow("Espaciado entre iconos", 0, 300, st.GapPct, v => v.ToString("0") + "%", v => { if ((int)v != st.GapPct) { st.GapPct = (int)v; dock.Apply("tamanho"); } }),
                        SliderRow("Altura del fondo (grosor)", 40, 220, st.PadPct, v => v.ToString("0") + "%", v => { if ((int)v != st.PadPct) { st.PadPct = (int)v; dock.Apply("tamanho"); } }),
                        SliderRow("Ancho máximo del Dock", 30, 100, st.MaxLengthPct, v => v.ToString("0") + "% de la pantalla", v => { if ((int)v != st.MaxLengthPct) { st.MaxLengthPct = (int)v; dock.Apply("tamanho"); } }),
                        SliderRow("Distancia al borde de la pantalla", 0, 60, st.EdgeMargin, v => v.ToString("0") + " px", v => { if ((int)v != st.EdgeMargin) { st.EdgeMargin = (int)v; dock.Apply("tamanho"); } }),
                        SliderRow("Redondez del fondo", 0, 150, st.CornerPct, v => v.ToString("0") + "%", v => { if ((int)v != st.CornerPct) { st.CornerPct = (int)v; dock.Apply("visual"); } }),
                        SliderRow("Opacidad del fondo", 0, 200, st.BgOpacityPct, v => v.ToString("0") + "%", v => { if ((int)v != st.BgOpacityPct) { st.BgOpacityPct = (int)v; dock.Apply("visual"); } }));
                    Card(ButtonRow("Restaurar tamaños predeterminados", null, "Restaurar", () =>
                    {
                        st.AutoScale = true; st.UiScale = 100; st.IconSize = 52; st.GapPct = 100; st.PadPct = 100; st.MaxLengthPct = 100; st.EdgeMargin = 6; st.CornerPct = 100; st.BgOpacityPct = 100; st.MagnifyPct = 165;
                        st.MenuBarHeight = 30; st.MenuBarFont = 13; st.LaunchIconPct = 100; st.LaunchWidthPct = 84; st.LaunchHeightPct = 80;
                        dock.Apply("escala"); Show(page);
                    }));
                    break;
                case "Aparência":
                    Card(
                        Segmented("Tema", new[] { "auto|Automático", "claro|Claro", "escuro|Escuro" }, st.Theme, v => { st.Theme = v; dock.Apply("tema"); }),
                        Segmented("Estilo del cristal", new[] { "liquido|Líquido (macOS reciente)", "classico|Clásico" }, st.GlassStyle, v => { st.GlassStyle = v; dock.Apply("vidro"); }),
                        SliderRow("Translucidez del cristal", 0, 100, st.GlassTint, v => v < 15 ? "Transparente" : v > 85 ? "Tintado" : v.ToString("0") + "%", v => { if ((int)v != st.GlassTint) { st.GlassTint = (int)v; dock.Apply("vidro"); } }),
                        AccentRow(),
                        AppAccentRow(),
                        Toggle("Aumentar contraste", "Bordes nítidos y cristal más opaco en el Dock, la barra superior, los menús y los paneles.", st.HighContrast, v => { st.HighContrast = v; dock.Apply("vidro"); }),
                        Toggle("Reducir transparencia", "Sigue la configuración de Windows: sustituye el cristal por colores sólidos en Windows y en el Dock.", !Native.TransparencyOn(), v => { SysInfo.SetTransparency(!v); }),
                        Segmented("Fuente", new[] { "segoe|Segoe UI (Windows)", "inter|Inter (estilo Mac)" }, st.UiFontName, v =>
                        {
                            if (v == st.UiFontName) return;
                            if (v == "inter" && !Theme.InterAvailable) { MessageBox.Show("Esta copia de Xerife Dock no incluye la fuente Inter.", "Xerife Dock"); Show(page); return; }
                            st.UiFontName = v; st.Save();
                            if (MessageBox.Show("La nueva fuente aparecerá después de reiniciar Xerife Dock. ¿Reiniciar ahora?", "Xerife Dock", MessageBoxButton.YesNo) == MessageBoxResult.Yes) Backup.Restart();
                        }),
                        Toggle("Efectos de sonido", "Avisos cortos al vaciar la Papelera, enviarle un archivo, fijar o quitar una aplicación del Dock.", st.Sounds, v => { st.Sounds = v; st.Save(); if (v) Sounds.Play("pop"); }),
                        Toggle("Sonidos del sistema al estilo Xerife", "Sustituye los sonidos de Windows (aviso, error, notificación, conexión de dispositivos y Papelera) por suaves sonidos de cristal creados por el Dock. Al desactivarlo, se restauran los sonidos anteriores.", st.MacSounds, v => { st.MacSounds = v; st.Save(); SystemSounds2.Apply(v); if (v) Sounds.Play("vidro"); }),
                        Segmented("Tamaño de los iconos laterales", new[] { "0|Pequeños", "1|Medianos", "2|Grandes" }, st.SidebarIcons.ToString(), v => { st.SidebarIcons = int.Parse(v); st.Save(); }));
                    Card(
                        Toggle("Iconos dibujados al estilo Mac", "Archivos, Ajustes, Calculadora, Notas, Terminal, Fotos, Mapas, Música, Paint, Calendario (muestra el día), Reloj (muestra la hora)…", st.DrawnIcons, v => { st.DrawnIcons = v; dock.Apply("icones"); }),
                        Toggle("Cursor negro al estilo Mac", "Flecha negra con borde blanco, mano, texto, redimensionar y carga al estilo de macOS. Nítido con cualquier resolución. Al desactivarlo, se restaura el cursor anterior.", st.MacCursor, v => { st.MacCursor = v; dock.Apply("cursor"); }),
                        Toggle("Modo ligero (para equipos modestos)", "Sin cristal difuminado ni animaciones de ventanas. Reduce el uso de la tarjeta gráfica.", st.Lite, v => { st.Lite = v; dock.Apply("leve"); }));
                    content.Children.Add(new TextBlock { Text = "Estilo de los iconos", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    var preview = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 10) };
                    foreach (var ic in new[] { DrawnIcons.Files(96), DrawnIcons.Gear(96), DrawnIcons.Notes(96), DrawnIcons.Photos(96), DrawnIcons.Music(96), DrawnIcons.Calculator(96), FolderArt.Folder(96, "down") })
                        preview.Children.Add(new Image { Source = IconLook.Apply(ic), Width = 48, Height = 48, Margin = new Thickness(4, 0, 4, 0) });
                    Card(
                        Segmented("Estilo", new[] { "padrao|Predeterminado", "escuro|Oscuro", "transparente|Transparente", "tingido|Tintado" }, st.IconLook, v => { st.IconLook = v; dock.Apply("icones_estilo"); Show(page); }),
                        preview);
                    Hint("Como en macOS Tahoe: Oscuro cambia las placas claras a grafito, Transparente las convierte en cristal esmerilado y Tintado usa el color de acento. Se aplica al Dock, Launchpad, Spotlight y las notificaciones.");
                    content.Children.Add(new TextBlock { Text = "Carpetas", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    bool allOn = WindowsIcons.AllFoldersOn();
                    Card(
                        Toggle("Iconos al estilo Mac en las carpetas de Windows", "Documentos, Descargas, Imágenes, Música, Vídeos, Escritorio, carpeta personal, Papelera y Este equipo. Al desactivarlo, se restauran los iconos anteriores.", st.MacFolderIcons, v => { st.MacFolderIcons = v; Cursor = Cursors.Wait; dock.Apply("icones_pastas"); Cursor = null; }),
                        ButtonRow("Carpetas al estilo Mac en todo Windows", allOn ? "Activado. Cambiarlo de nuevo requiere permisos de administrador." : "Cambia el icono predeterminado de todas las carpetas de Windows. Requiere permisos de administrador.", allOn ? "Restaurar…" : "Aplicar…", () => { WindowsIcons.AllFolders(!WindowsIcons.AllFoldersOn()); Show(page); }));
                    Hint("Carpetas del Dock (pilas): clic derecho › Color de la carpeta y Añadir símbolo.");
                    Card(
                        ButtonRow("Iconos personalizados", "Coloca archivos PNG con el nombre de la aplicación (por ejemplo, «Google Chrome.png»).", "Abrir carpeta", () => { Directory.CreateDirectory(IconStyle.OverrideDir); Process.Start("explorer.exe", "\"" + IconStyle.OverrideDir + "\""); }),
                        ButtonRow("Regenerar iconos", "Borra la caché y vuelve a dibujar los iconos.", "Borrar caché", () =>
                        {
                            try { Directory.Delete(Path.Combine(Settings.Dir, "cache"), true); } catch { }
                            dock.Apply("icones");
                        }));
                    break;
                case "Papéis de Parede":
                    Card(Segmented("Versión", new[] { "auto|Automática (según el tema)", "claro|Clara", "escuro|Oscura", "horario|Dinámica (según el sol)" }, st.WallpaperMode, v => { st.WallpaperMode = v; st.Save(); if (st.WallpaperIndex >= 0) dock.Apply("papel"); Show(page); }));
                    Card(Segmented("Aleatorizar", new[] { "nao|No", "hora|Cada hora", "dia|Cada día" }, st.WallpaperShuffle, v => { st.WallpaperShuffle = v; st.WallpaperShuffleKey = ""; st.Save(); if (v != "nao") { WallpaperPack.Shuffle(st); Show(page); } }));
                    Hint("Dinámica: todos los fondos pasan gradualmente de claro a oscuro, siguiendo el amanecer y el atardecer. Los de los puentes cambian durante el día: Día, Atardecer, Tarde con niebla y Noche con las luces del puente.");
                    Hint(WallpaperPack.Names.Length + " fondos originales al estilo de macOS, tabletas y teléfonos, cada uno en versión clara y oscura y generado con la resolución exacta de tu monitor. Haz clic para aplicarlo.");
                    // aplicar em: todas as Mesas e telas, só nesta Mesa ou só numa tela
                    var deskNow = VirtualDesktops.Current();
                    var screens = WallpaperPack.Screens();
                    var targets = new List<string> { "todas|Todos los escritorios y pantallas" };
                    if (deskNow.Id != Guid.Empty) targets.Add("mesa|Solo en este escritorio (" + deskNow.Name + ")");
                    if (screens.Count > 1) for (int s2 = 0; s2 < screens.Count; s2++) targets.Add("tela" + s2 + "|Solo en " + screens[s2].Name);
                    if (!targets.Any(t => t.StartsWith(wallTarget + "|"))) wallTarget = "todas";
                    var deskMap = WallpaperPack.ParseMap(st.WallpaperDesks);
                    var screenMap = WallpaperPack.ParseMap(st.WallpaperScreens);
                    string deskKey = deskNow.Id.ToString("B");
                    string screenKey = wallTarget.StartsWith("tela") ? screens[int.Parse(wallTarget.Substring(4))].Id : null;
                    int selected;
                    if (wallTarget == "mesa") selected = deskMap.ContainsKey(deskKey) ? deskMap[deskKey] : -1;
                    else if (screenKey != null) selected = screenMap.ContainsKey(screenKey) ? screenMap[screenKey] : -1;
                    else selected = st.WallpaperIndex;
                    var targetRows = new List<FrameworkElement> { Picker("Aplicar fondo a", targets.ToArray(), wallTarget, v => { wallTarget = v; Show(page); }) };
                    if (deskMap.Count + screenMap.Count > 0)
                        targetRows.Add(ButtonRow("Fondos diferentes", deskMap.Count + " escritorio(s) y " + screenMap.Count + " pantalla(s) tienen un fondo propio. Los demás usan el fondo general.", "Usar el mismo en todos", () =>
                        { st.WallpaperDesks = ""; st.WallpaperScreens = ""; st.Save(); wallTarget = "todas"; dock.Apply("papel"); Show(page); }));
                    Card(targetRows.ToArray());
                    // em movimento, fotos da pasta e cor de destaque
                    var vids = LiveWallpaper.Bundled();
                    var vopts = new List<string> { "nada|Desactivado" };
                    for (int k = 0; k < vids.Count; k++) vopts.Add("v" + k + "|" + vids[k].Key);
                    string vcur = string.IsNullOrEmpty(st.WallpaperVideo) ? "nada" : "meu";
                    for (int k = 0; k < vids.Count; k++) if (string.Equals(vids[k].Value, st.WallpaperVideo, StringComparison.OrdinalIgnoreCase)) vcur = "v" + k;
                    vopts.Add("meu|" + (vcur == "meu" ? "Mi vídeo: " + Path.GetFileName(st.WallpaperVideo) : "Un vídeo mío (MP4)…"));
                    var photosOn = !string.IsNullOrEmpty(st.WallpaperPhotos);
                    Hint("Salvapantallas animado: un vídeo relajante se reproduce en el salvapantallas y, cuando vuelves, la imagen de ese momento se convierte en tu fondo (como los salvapantallas aéreos de Mac).");
                    Card(
                        Picker("Salvapantallas animado", vopts.ToArray(), vcur, v =>
                        {
                            if (v == "nada") st.WallpaperVideo = "";
                            else if (v == "meu")
                            {
                                var dlg = new Microsoft.Win32.OpenFileDialog { Title = "Elige un vídeo relajante para el fondo", Filter = "Vídeos MP4|*.mp4;*.m4v;*.wmv|Todos los archivos|*.*" };
                                if (dlg.ShowDialog(this) != true) { Show(page); return; }
                                st.WallpaperVideo = dlg.FileName;
                            }
                            else st.WallpaperVideo = vids[int.Parse(v.Substring(1))].Value;
                            st.Save(); dock.Apply("papel"); Show(page);
                        }),
                        ButtonRow("Fotos de mi carpeta", photosOn ? st.WallpaperPhotos + " · " + WallpaperPack.PhotoFiles(st.WallpaperPhotos).Count + " fotos (cambian según «Aleatorizar»)" : "Usa tus fotos como fondo de pantalla y deja que vayan cambiando.", photosOn ? "Dejar de usar" : "Elegir carpeta…", () =>
                        {
                            if (photosOn) st.WallpaperPhotos = "";
                            else
                            {
                                var dlg = new Microsoft.Win32.OpenFileDialog { Title = "Abre cualquier foto de la carpeta que quieras usar", Filter = "Fotos|*.jpg;*.jpeg;*.png;*.bmp;*.webp" };
                                if (dlg.ShowDialog(this) != true) return;
                                st.WallpaperPhotos = Path.GetDirectoryName(dlg.FileName);
                                if (st.WallpaperShuffle == "nao") st.WallpaperShuffle = "hora";
                            }
                            st.WallpaperShuffleKey = ""; st.Save(); dock.Apply("papel"); Show(page);
                        }),
                        Toggle("El color de acento combina con el fondo", "Al cambiar el fondo, el color de los menús, las selecciones y los interruptores se adapta a su color principal.", st.WallpaperAccent, v2 => { st.WallpaperAccent = v2; st.Save(); if (v2) dock.Apply("papel"); accent = Theme.AccentBrush; Show(page); }));
                    var grid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 0, 8) };
                    bool darkV = WallpaperPack.DarkFor(st);
                    foreach (int i in WallpaperPack.DisplayOrder)
                    {
                        int idx = i;
                        var img = new Image { Source = WallpaperPack.Render(i, darkV, 320, 180), Stretch = Stretch.UniformToFill };
                        var frame = new Border { CornerRadius = new CornerRadius(10), ClipToBounds = true, Height = 108, Child = img,
                            BorderThickness = new Thickness(selected == i ? 3 : 0), BorderBrush = accent };
                        var cap = new TextBlock { Text = WallpaperPack.Names[i], HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 0), FontWeight = selected == i ? FontWeights.SemiBold : FontWeights.Normal };
                        var cell = new StackPanel { Margin = new Thickness(6), Cursor = Cursors.Hand, Background = Brushes.Transparent };
                        cell.Children.Add(frame); cell.Children.Add(cap);
                        cell.MouseLeftButtonUp += delegate
                        {
                            Cursor = Cursors.Wait;
                            if (wallTarget == "mesa") { deskMap[deskKey] = idx; st.WallpaperDesks = WallpaperPack.JoinMap(deskMap); if (st.WallpaperIndex < 0) st.WallpaperIndex = idx; }
                            else if (screenKey != null) { screenMap[screenKey] = idx; st.WallpaperScreens = WallpaperPack.JoinMap(screenMap); if (st.WallpaperIndex < 0) st.WallpaperIndex = idx; }
                            else st.WallpaperIndex = idx;
                            st.Save();
                            dock.Apply("papel");
                            Cursor = null;
                            Show(page);
                        };
                        grid.Children.Add(cell);
                    }
                    content.Children.Add(grid);
                    Card(
                        ButtonRow("Volver a mi fondo de pantalla", string.IsNullOrEmpty(st.WallpaperOriginal) ? "El fondo que usabas antes de Xerife Dock." : st.WallpaperOriginal, "Restaurar", () => { WallpaperPack.RestoreOriginal(st); Show(page); }),
                        ButtonRow("Guardar el paquete completo", "Los " + (WallpaperPack.Names.Length * 2) + " fondos (" + WallpaperPack.Names.Length + " temas, claro y oscuro) con la resolución de tu monitor, en la carpeta Imágenes.", "Guardar…", () =>
                        {
                            var mon1 = Native.Monitors().First().rcMonitor;
                            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Fondos de pantalla Xerife Dock");
                            Cursor = Cursors.Wait;
                            int n = WallpaperPack.Export(dir, mon1.Right - mon1.Left, mon1.Bottom - mon1.Top);
                            Cursor = null;
                            Process.Start("explorer.exe", "\"" + dir + "\"");
                        }));
                    break;
                case "Barra superior":
                    Card(
                        Toggle("Mostrar la barra superior", "Menú del sistema, aplicación activa, menús, bandeja (⌃), Wi-Fi, batería, sonido, Centro de control y reloj.", st.ShowMenuBar, v => { st.ShowMenuBar = v; dock.Apply("barra"); }),
                        Toggle("Menús nativos de la aplicación", "Muestra los menús Archivo, Editar… del programa (si tiene un menú clásico, como el Bloc de notas antiguo, Notepad++, Paint.NET y el Panel de control). En las demás aplicaciones se muestran los menús predeterminados.", st.RealMenus, v => { st.RealMenus = v; st.Save(); dock.Apply("barra"); }),
                        Toggle("Mostrar segundos en el reloj", null, st.ShowSeconds, v => { st.ShowSeconds = v; st.Save(); }),
                        SliderRow("Altura de la barra", 20, 60, st.MenuBarHeight, v => v.ToString("0") + " px", v => { if ((int)v != st.MenuBarHeight) { st.MenuBarHeight = (int)v; dock.Apply("barra_layout"); } }),
                        SliderRow("Tamaño del texto", 9, 22, st.MenuBarFont, v => v.ToString("0") + " pt", v => { if ((int)v != st.MenuBarFont) { st.MenuBarFont = (int)v; dock.Apply("barra_layout"); } }));
                    Card(
                        Segmented("Fondo de la barra", new[] { "reativa|Transparente", "vidro|Cristal", "solida|Sólido" }, st.MenuBarStyle, v => { st.MenuBarStyle = v; dock.Apply("barra_estilo"); }),
                        Toggle("Reproducción actual", "Muestra un icono de música cuando una aplicación está reproduciendo audio, con la portada y controles para pausar y cambiar de pista (Spotify, navegadores, reproductores…).", st.MediaControl, v => { st.MediaControl = v; dock.Apply("midia"); }),
                        Toggle("Barra en todos los monitores", "Cada pantalla tendrá su propia barra, como en macOS.", st.AllMonitors, v => { st.AllMonitors = v; dock.Apply("barras"); }));
                    Hint("Transparente (como en macOS): la barra no tiene fondo sobre el fondo de pantalla y el texto cambia a blanco o negro según la imagen. Cuando una ventana está maximizada, la barra se convierte en cristal para que el texto siga siendo legible.");
                    content.Children.Add(new TextBlock { Text = "Elementos de la barra", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(OrderList(st.MenuBarItems, MenuBar.ItemIds, MenuBar.ItemNames, v => { st.MenuBarItems = v; dock.Apply("barra_itens"); }));
                    Hint("Activa, desactiva y cambia el orden (de izquierda a derecha). El reloj siempre queda al final. Las actividades y el Enfoque solo aparecen cuando están en uso.");
                    break;
                case "Central de Controle":
                    Hint("Elige los controles y su orden en el Centro de control (icono junto al reloj). Los controles de pantalla y sonido, y «Reproducción actual», siempre se muestran.");
                    Card(OrderList(st.CCItems, ControlCenter.TileIds, ControlCenter.TileNames, v => { st.CCItems = v; st.Save(); }));
                    break;
                case "Notificações":
                    Card(
                        Toggle("Banners al estilo de macOS", "Notificaciones de cristal en la esquina superior derecha. Haz clic para abrirlas; arrástralas a la derecha o pulsa ✕ para descartarlas.", st.Banners, v => { st.Banners = v; st.Save(); }),
                        Toggle("Widgets en el centro", "Tiempo, batería y recordatorios del día debajo del calendario, como en macOS.", st.CenterWidgets, v => { st.CenterWidgets = v; st.Save(); }),
                        Toggle("Notificaciones de otras aplicaciones", "WhatsApp, correo, Discord, Windows… aparecerán en el Centro de notificaciones del Dock (haz clic en el reloj). Al borrarlas aquí, también se borran en Windows.", st.AppNotifications, v => { st.AppNotifications = v; st.Save(); }),
                        Toggle("Mostrar también los banners de otras aplicaciones", "Windows seguirá mostrando sus propias notificaciones. Para ver solo las del Dock, desactiva los banners de Windows con el botón de abajo.", st.AppBanners, v => { st.AppBanners = v; st.Save(); }),
                        SliderRow("Duración del banner", 2, 30, st.BannerSeconds, v => v.ToString("0") + " s", v => { st.BannerSeconds = (int)v; st.Save(); }));
                    Card(
                        ButtonRow("Ver un ejemplo", null, "Mostrar notificación", () => Notifications.Post("Xerife Dock", "Así se verán las notificaciones", "Haz clic para abrirla, arrástrala a la derecha o pasa el cursor y pulsa ✕ para descartarla.")),
                        ButtonRow("Notificaciones de Windows", "Desactiva los banners de Windows o elige qué aplicaciones pueden avisar.", "Abrir", () => DockController.OpenUrl("ms-settings:notifications")));
                    content.Children.Add(new TextBlock { Text = "Enfoque", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(
                        Picker("Concentración", new[] { "|Desactivada" }.Concat(FocusMode.Ids.Select((id, i) => id + "|" + FocusMode.Labels[i])).ToArray(), st.Focus, v => FocusMode.Set(v)),
                        Toggle("Silenciar también las notificaciones de Windows", "Mientras el Enfoque esté activado, Windows no mostrará notificaciones. Todo volverá a la normalidad al desactivarlo o cerrar el Dock.", st.FocusMutesWindows, v => { st.FocusMutesWindows = v; st.Save(); dock.Apply("foco"); }),
                        Toggle("Cambiar de perfil junto con el Enfoque", "Si existe un perfil con el mismo nombre que el modo de Enfoque (por ejemplo, «Trabajo» o «Juego», en Sistema › Perfiles), se cargará al activarlo.", st.FocusProfiles, v => { st.FocusProfiles = v; st.Save(); }));
                    Hint("Con el Enfoque activado, las notificaciones irán directamente al Centro de notificaciones, sin banners, y la barra superior mostrará la luna. También puedes activarlo desde el Centro de control o escribir «np» en Spotlight.");
                    break;
                case "Janelas":
                    Card(
                        Toggle("Ajustar ventanas al arrastrar (al estilo de macOS)", "Arrastra una ventana hasta el borde izquierdo o derecho (mitad), una esquina (cuarto) o la parte superior (maximizar). Una vista previa indica dónde quedará. Al activarlo, se desactiva el ajuste al arrastrar de Windows.", st.SnapDrag, v => { st.SnapDrag = v; dock.Apply("encaixe"); }),
                        Toggle("Separación entre ventanas ajustadas", null, st.SnapMargins, v => { st.SnapMargins = v; dock.Apply("encaixe"); }),
                        Toggle("Atajos de teclado", "Ctrl+Alt+← y → (mitades), ↑ (maximizar) y ↓ (centrar).", st.SnapKeys, v => { st.SnapKeys = v; dock.Apply("encaixe"); }));
                    Hint("También puedes usar el menú Ventana de la barra superior: mitades, cuartos, maximizar y centrar. El efecto al minimizar está en Animaciones.");
                    break;
                case "Área de Trabalho":
                    content.Children.Add(new TextBlock { Text = "Widgets", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 0, 0, 8) });
                    Card(
                        Toggle("Reloj", "Reloj analógico.", HasWidget("relogio"), v => SetWidget("relogio", v)),
                        Toggle("Reloj digital", "Hora grande, segundos, día de la semana y fecha.", HasWidget("relogio_digital"), v => SetWidget("relogio_digital", v)),
                        Toggle("Calendario", "Mes actual con el día de hoy resaltado.", HasWidget("calendario"), v => SetWidget("calendario", v)),
                        Toggle("Agenda", "Próximos eventos con aviso 5 minutos antes. Pulsa + para añadir uno.", HasWidget("agenda"), v => SetWidget("agenda", v)),
                        Toggle("Notas", "Una nota amarilla en el escritorio. Haz doble clic para escribir.", HasWidget("notas"), v => SetWidget("notas", v)),
                        Toggle("Sistema", "Uso del procesador, memoria y batería (o disco).", HasWidget("sistema"), v => SetWidget("sistema", v)),
                        Toggle("Tiempo", "Temperatura actual, máxima y mínima de tu ciudad.", HasWidget("clima"), v => SetWidget("clima", v)),
                        TextRow("Ciudad para el tiempo", "Por ejemplo: Madrid. El pronóstico lo ofrece el servicio gratuito Open-Meteo; solo se envía el nombre de la ciudad.", st.WeatherCity, v => { if (v.Trim() != st.WeatherCity) { st.WeatherCity = v.Trim(); dock.Apply("widgets"); } }));
                    Hint("Los widgets aparecen en el escritorio, detrás de las ventanas. Arrástralos para moverlos y haz clic derecho para quitarlos.");
                    content.Children.Add(new TextBlock { Text = "Stage Manager y escritorios", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(Toggle("Stage Manager", "Las ventanas inactivas aparecen como miniaturas en directo en el lateral de la pantalla. Haz clic en una para traerla al frente y apartar la ventana actual.", st.StageManager, v => { st.StageManager = v; dock.Apply("stage"); }));
                    content.Children.Add(new TextBlock { Text = "Salvapantallas y menú", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(
                        SliderRow("Activar salvapantallas tras", 0, 60, st.ScreenSaverMin, v => v < 1 ? "Desactivado" : v.ToString("0") + " min", v => { st.ScreenSaverMin = (int)v; st.Save(); }),
                        ButtonRow("Salvapantallas al estilo de macOS", "Fondo desenfocado con fecha y reloj grandes. No se activa mientras se reproduce audio o vídeo. Mueve el cursor o pulsa una tecla para salir.", "Ver ahora", () => { var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) }; t.Tick += delegate { t.Stop(); ScreenSaver.Show(); }; t.Start(); }),
                        Toggle("Menú contextual al estilo de macOS", "En un espacio vacío del escritorio: Nueva carpeta, Pegar, Fondo de pantalla, Ver, Terminal… Usa Mayús + clic derecho o «Mostrar más opciones» para abrir el menú original.", st.DesktopMenu, v => { st.DesktopMenu = v; st.Save(); if (v) DesktopMenu.Start(Dispatcher); else DesktopMenu.Stop(); }));
                    Card(ButtonRow("Escritorios virtuales", "En Mission Control (" + (string.IsNullOrEmpty(st.HkMission) ? "sin atajo" : st.HkMission) + "), los escritorios aparecen arriba: haz clic para cambiar, pulsa «+» para crear y haz clic derecho para cerrar.", "Abrir Mission Control", () => dock.OpenMission()));
                    break;
                case "Launchpad":
                    Card(
                        SliderRow("Tamaño de los iconos", 50, 200, st.LaunchIconPct, v => v.ToString("0") + "%", v => { st.LaunchIconPct = (int)v; st.Save(); }),
                        SliderRow("Ancho del panel", 40, 100, st.LaunchWidthPct, v => v.ToString("0") + "% de la pantalla", v => { st.LaunchWidthPct = (int)v; st.Save(); }),
                        SliderRow("Alto del panel", 40, 100, st.LaunchHeightPct, v => v.ToString("0") + "% de la pantalla", v => { st.LaunchHeightPct = (int)v; st.Save(); }),
                        Segmented("Organización", new[] { "todos|Todas las aplicaciones", "categorias|Por categoría" }, st.LaunchView, v => { st.LaunchView = v; st.Save(); }));
                    Hint("Por categoría (como «Apps» en macOS Tahoe): Internet, Comunicación, Productividad, Creatividad, Desarrollo, Juegos, Entretenimiento, Utilidades y Sistema. También puedes cambiarlo en la parte superior de Launchpad.");
                    Card(ButtonRow("Vista previa", "Las columnas y filas se adaptan automáticamente al tamaño del panel.", "Abrir Launchpad", () => dock.OpenLaunchpad()));
                    break;
                case "Animações":
                    Card(Segmented("Efecto al minimizar ventanas", new[] { "genio|Genio", "sugar|Sugar", "escala|Escala", "nenhum|Ninguno" }, st.WindowFx, v => { st.WindowFx = v; dock.Apply("fx"); }));
                    Hint("El efecto se aplica al minimizar cualquier ventana y al restaurarla desde el Dock. Al abrirlas o cerrarlas, las ventanas usan la animación nativa de Windows (fundido y zoom). Las animaciones se desactivan si «Efectos de animación» está desactivado en Windows (Accesibilidad) o si está activo el Modo ligero. Los juegos y aplicaciones protegidos (DRM) no permiten estas animaciones.");
                    break;
                case "Atalhos e cantos":
                    Card(
                        HotkeyRow("Spotlight", st.HkSpotlight, v => { st.HkSpotlight = v; st.Save(); }),
                        Segmented("Buscar o preguntar: asistente", AskAI.Ids.Select((id, i) => id + "|" + AskAI.Names[i]).ToArray(), st.AskAi, v => { st.AskAi = v; st.Save(); }),
                        HotkeyRow("Launchpad", st.HkLaunchpad, v => { st.HkLaunchpad = v; st.Save(); }),
                        HotkeyRow("Mission Control", st.HkMission, v => { st.HkMission = v; st.Save(); }),
                        HotkeyRow("Historial del portapapeles", st.HkClipboard, v => { st.HkClipboard = v; st.Save(); }));
                    Hint("Haz clic en el atajo y pulsa la nueva combinación (con Ctrl, Alt, Mayús o Win). Retroceso lo desactiva; Esc cancela. Si aparece «en uso por otra aplicación», elige otra combinación.");
                    Card(Info(dock.HotkeyStatus));
                    Card(
                        Toggle("Historial del portapapeles", "Guarda los últimos 30 textos copiados solo en la memoria (no se guarda nada en el disco y se ignoran las contraseñas de los gestores). Al elegir un elemento, se pega en la aplicación.", st.ClipboardHistory, v => { st.ClipboardHistory = v; dock.Apply("atalhos"); Show(page); }),
                        Toggle("Atajos al estilo Mac", "Ctrl+Q cierra la aplicación activa (como Cmd+Q). Está desactivado de forma predeterminada porque algunas aplicaciones usan Ctrl+Q.", st.MacShortcuts, v => { st.MacShortcuts = v; dock.Apply("atalhos"); Show(page); }),
                        Toggle("Vista rápida (Espacio)", "Con un archivo seleccionado en el Explorador, pulsa Espacio para ver la imagen, el texto o los detalles. Pulsa Espacio o Esc para cerrar.", st.QuickLook, v => { st.QuickLook = v; dock.Apply("atalhos"); Show(page); }));
                    content.Children.Add(new TextBlock { Text = "Teclado de Mac", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(
                        Toggle("Alt funciona como ⌘ Command", "El Alt izquierdo sustituye a ⌘: Alt+C/V/X copia, pega y corta; Alt+Z deshace; Alt+S guarda; Alt+W cierra; Alt+Q sale de la aplicación; Alt+H la oculta; Alt+← → va al principio o al final de la línea. AltGr (Alt derecho) sigue funcionando con normalidad.", st.AltCmd, v => { st.AltCmd = v; st.Save(); dock.Apply("atalhos"); }),
                        Toggle("Selector de aplicaciones al estilo ⌘Tab", "Alt+Tab muestra las aplicaciones abiertas con iconos grandes, como en Mac. Con el selector abierto: Q cierra la aplicación elegida, H la oculta y Esc cancela.", st.MacSwitcher, v => { st.MacSwitcher = v; st.Save(); dock.Apply("atalhos"); }),
                        Toggle("Capturas de pantalla al estilo Mac", "Alt+Mayús+3: pantalla completa · Alt+Mayús+4: selección (Espacio elige una ventana) · Alt+Mayús+5: barra de captura. Aparece una miniatura en la esquina: haz clic para abrirla o arrástrala para mover el archivo.", st.MacShots, v => { st.MacShots = v; st.Save(); dock.Apply("atalhos"); }),
                        Picker("Guardar capturas en", new[] { "mesa|Escritorio", "documentos|Documentos", "imagens|Imágenes › Capturas de pantalla", "copiar|Solo copiar (portapapeles)" }, st.ShotsDir, v => { st.ShotsDir = v; st.Save(); }));
                    content.Children.Add(new TextBlock { Text = "Esquinas activas", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(
                        Picker("Esquina superior izquierda", CornerOpts, st.HotTL, v => { st.HotTL = v; st.Save(); }),
                        Picker("Esquina superior derecha", CornerOpts, st.HotTR, v => { st.HotTR = v; st.Save(); }),
                        Picker("Esquina inferior izquierda", CornerOpts, st.HotBL, v => { st.HotBL = v; st.Save(); }),
                        Picker("Esquina inferior derecha", CornerOpts, st.HotBR, v => { st.HotBR = v; st.Save(); }));
                    Hint("Acerca el cursor a una esquina de la pantalla del Dock para ejecutar la acción.");
                    break;
                case "Sistema":
                    Card(
                        Toggle("Iniciar con Windows", Settings.Portable ? "Versión portátil: se abrirá desde esta carpeta." : null, DockController.IsAutostart(), v => DockController.SetAutostart(v)),
                        Toggle("Ocultar la barra de tareas de Windows", "Permanecerá oculta mientras el Dock esté abierto y volverá a mostrarse al salir. La bandeja está en el botón ⌃ de la barra superior.", st.HideTaskbar, v => { st.HideTaskbar = v; dock.Apply("barra_tarefas"); }));
                    Card(
                        ButtonRow("Exportar ajustes", "Aplicaciones fijadas, pilas, carpetas de Launchpad, iconos personalizados y preferencias.", "Exportar…", Backup.Export),
                        ButtonRow("Importar ajustes", "Desde otro equipo o una copia de seguridad.", "Importar…", Backup.Import),
                        ButtonRow("Buscar actualizaciones", string.IsNullOrEmpty(st.UpdateUrl) ? "No hay ningún enlace configurado." : st.UpdateUrl, "Comprobar", () => Updater.Check(st, false)),
                        TextRow("Enlace de actualización", "Archivo de texto con «versión|enlace de descarga» (por ejemplo, GitHub Releases).", st.UpdateUrl, v => { st.UpdateUrl = v.Trim(); st.Save(); }));
                    var perfis = Profiles.List();
                    var rowsP = new List<FrameworkElement>
                    {
                        ButtonRow("Guardar como perfil", "Guarda los ajustes actuales, las aplicaciones fijadas, las pilas y Launchpad (por ejemplo, «Trabajo» o «Juegos»).", "Guardar…", () =>
                        {
                            string n = InputBox.Ask(this, "Guardar perfil", "Nombre del perfil:", "Mi perfil");
                            if (string.IsNullOrWhiteSpace(n)) return;
                            st.Save(); Profiles.Save(n); Show(page);
                        })
                    };
                    if (perfis.Count > 0)
                    {
                        rowsP.Add(Picker("Cargar perfil", perfis.Select(x => x + "|" + x).Concat(new[] { "|Elegir…" }).ToArray(), "", v =>
                        {
                            if (v.Length == 0) return;
                            if (MessageBox.Show(this, "¿Cargar el perfil «" + v + "»?\n\nSe sustituirán los ajustes actuales y Xerife Dock se reiniciará.", "Xerife Dock", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) Profiles.Load(v);
                        }));
                        rowsP.Add(Picker("Eliminar perfil", perfis.Select(x => x + "|" + x).Concat(new[] { "|Elegir…" }).ToArray(), "", v =>
                        {
                            if (v.Length == 0) return;
                            if (MessageBox.Show(this, "¿Eliminar el perfil «" + v + "»?", "Xerife Dock", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) { Profiles.Delete(v); Show(page); }
                        }));
                    }
                    content.Children.Add(new TextBlock { Text = "Perfiles", FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 4, 0, 8) });
                    Card(rowsP.ToArray());
                    Card(
                        ButtonRow("Ajustes y registros", Settings.Dir + (Settings.Portable ? "  (portátil)" : ""), "Abrir carpeta", () => Process.Start("explorer.exe", "\"" + Settings.Dir + "\"")),
                        ButtonRow("Salir de Xerife Dock", "La barra de tareas y las animaciones de Windows volverán a la normalidad.", "Salir", () => dock.Quit()));
                    if (Installer.IsInstalled() && !Settings.Portable)
                        Card(ButtonRow("Desinstalar", "Quita Xerife Dock de este equipo.", "Desinstalar…", () => Installer.Uninstall()));
                    break;
                case "Sobre":
                    var logo = new Image { Width = 96, Height = 96, Source = DrawnIcons.Launchpad(192), HorizontalAlignment = HorizontalAlignment.Left };
                    var lg = Installer.Logo(); if (lg != null) logo.Source = lg;
                    content.Children.Add(logo);
                    content.Children.Add(new TextBlock { Text = "Xerife Dock " + Version + (Settings.Portable ? " (portátil)" : ""), FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 12, 0, 2) });
                    content.Children.Add(new TextBlock { Text = "Dock, barra superior, Launchpad, Spotlight, Mission Control y Vista rápida al estilo de los Mac actuales para Windows 10 y 11.", Foreground = sub, TextWrapping = TextWrapping.Wrap });
                    content.Children.Add(new TextBlock { Text = "Xerife Dock es gratuito y todas sus funciones están disponibles para todos.", Foreground = fg, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) });
                    content.Children.Add(new TextBlock { Text = "Creado por Xerife Tech", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 16, 0, 4) });
                    var link = new TextBlock { Text = "youtube.com/@xerifetech", Foreground = accent, Cursor = Cursors.Hand };
                    link.MouseLeftButtonUp += delegate { DockController.OpenUrl(DockController.Channel); };
                    content.Children.Add(link);
                    content.Children.Add(new TextBlock { Text = "No está afiliado a Apple. macOS es una marca registrada de Apple Inc. Los iconos y el diseño son creaciones originales inspiradas en el estilo de macOS.", Foreground = sub, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 18, 0, 0) });
                    break;
                default:
                    ShowSystem(p);
                    break;
            }
        }

        static string Aspect(int w, int h)
        {
            double r = (double)w / h;
            if (Math.Abs(r - 32.0 / 9) < 0.08) return "32:9";
            if (Math.Abs(r - 21.0 / 9) < 0.1 || Math.Abs(r - 43.0 / 18) < 0.05) return "21:9";
            if (Math.Abs(r - 16.0 / 10) < 0.04) return "16:10";
            if (Math.Abs(r - 16.0 / 9) < 0.04) return "16:9";
            if (Math.Abs(r - 4.0 / 3) < 0.04) return "4:3";
            if (Math.Abs(r - 3.0 / 2) < 0.04) return "3:2";
            return r.ToString("0.00") + ":1";
        }

        /// <summary>Escolha por menu (para listas longas, como os cantos ativos).</summary>
        Grid Picker(string label, string[] options, string current, Action<string> set)
        {
            Func<string, string> textOf = v => { var o = options.FirstOrDefault(x => x.StartsWith(v + "|")); return o == null ? v : o.Substring(o.IndexOf('|') + 1); };
            var t = new TextBlock { Text = textOf(current) + "  ▾" };
            var b = new Border
            {
                CornerRadius = new CornerRadius(7), Padding = new Thickness(12, 5, 12, 5), Cursor = Cursors.Hand, MinWidth = 180,
                Background = new SolidColorBrush(light ? Color.FromArgb(230, 255, 255, 255) : Color.FromArgb(70, 255, 255, 255)),
                BorderBrush = line, BorderThickness = new Thickness(1), Child = t
            };
            b.MouseLeftButtonUp += delegate
            {
                var cm = Theme.NewMenu();
                foreach (var o in options)
                {
                    string val = o.Substring(0, o.IndexOf('|')), txt = o.Substring(o.IndexOf('|') + 1);
                    var mi = new MenuItem { Header = txt, IsChecked = val == current };
                    mi.Click += delegate { current = val; t.Text = txt + "  ▾"; set(val); };
                    cm.Items.Add(mi);
                }
                cm.PlacementTarget = b; cm.Placement = PlacementMode.Bottom; cm.IsOpen = true;
            };
            return Row(label, null, b);
        }

        Grid TextRow(string label, string desc, string value, Action<string> set)
        {
            var tb = new TextBox { Text = value ?? "", Width = 260, Padding = new Thickness(6, 3, 6, 3), Foreground = fg, CaretBrush = fg,
                Background = new SolidColorBrush(light ? Color.FromArgb(230, 255, 255, 255) : Color.FromArgb(50, 255, 255, 255)), BorderBrush = line };
            tb.LostFocus += delegate { set(tb.Text); };
            return Row(label, desc, tb);
        }
        // ───────── componentes ─────────
        void Card(params FrameworkElement[] rows)
        {
            var sp = new StackPanel();
            for (int i = 0; i < rows.Length; i++)
            {
                if (i > 0) sp.Children.Add(new Border { Height = 1, Background = line, Margin = new Thickness(14, 0, 14, 0) });
                sp.Children.Add(rows[i]);
            }
            content.Children.Add(new Border { CornerRadius = new CornerRadius(12), Background = card, Child = sp, Margin = new Thickness(0, 0, 0, 14) });
        }

        void Hint(string t) { content.Children.Add(new TextBlock { Text = t, Foreground = sub, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 0, 4, 14), FontSize = 12 }); }

        FrameworkElement Info(string t) { return new TextBlock { Text = t, Margin = new Thickness(16, 12, 16, 12), TextWrapping = TextWrapping.Wrap, LineHeight = 22 }; }

        Grid Row(string label, string desc, FrameworkElement control)
        {
            var g = new Grid { Margin = new Thickness(16, 10, 16, 10), MinHeight = 30 };
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
            texts.Children.Add(new TextBlock { Text = label });
            if (!string.IsNullOrEmpty(desc)) texts.Children.Add(new TextBlock { Text = desc, Foreground = sub, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            g.Children.Add(texts);
            control.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(control, 1); g.Children.Add(control);
            return g;
        }

        /// <summary>Chave liga/desliga animada (estilo macOS).</summary>
        Grid Toggle(string label, string desc, bool value, Action<bool> set) { return Row(label, desc, Switch(value, set)); }

        Border Switch(bool value, Action<bool> set)
        {
            bool on = value;
            var knobT = new TranslateTransform(on ? 18 : 0, 0);
            var knob = new System.Windows.Shapes.Ellipse { Width = 20, Height = 20, Fill = Brushes.White, Margin = new Thickness(2), HorizontalAlignment = HorizontalAlignment.Left, RenderTransform = knobT,
                Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 3, ShadowDepth = 1, Opacity = 0.3 } };
            var off = new SolidColorBrush(light ? Color.FromArgb(60, 0, 0, 0) : Color.FromArgb(70, 255, 255, 255));
            var green = st.Accent == "azul" ? new SolidColorBrush(Color.FromRgb(52, 199, 89)) : (SolidColorBrush)accent;   // azul (padrão): chaves verdes, como no macOS
            var track = new Border { Width = 42, Height = 24, CornerRadius = new CornerRadius(12), Background = on ? green : off, Child = knob, Cursor = Cursors.Hand };
            track.MouseLeftButtonUp += delegate
            {
                on = !on;
                track.Background = on ? green : off;
                knobT.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(on ? 18 : 0, TimeSpan.FromMilliseconds(160)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
                set(on);
            };
            return track;
        }

        Grid Segmented(string label, string[] options, string current, Action<string> set)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            var bg = new Border { CornerRadius = new CornerRadius(8), Background = new SolidColorBrush(light ? Color.FromArgb(25, 0, 0, 0) : Color.FromArgb(40, 255, 255, 255)), Padding = new Thickness(2), Child = sp };
            var buttons = new List<Border>();
            foreach (var o in options)
            {
                string val = o.Substring(0, o.IndexOf('|')), text = o.Substring(o.IndexOf('|') + 1);
                var t = new TextBlock { Text = text, Margin = new Thickness(12, 4, 12, 4) };
                var b = new Border { Child = t, CornerRadius = new CornerRadius(6), Cursor = Cursors.Hand, Tag = val };
                buttons.Add(b);
                sp.Children.Add(b);
            }
            Action paint = null;
            paint = () =>
            {
                foreach (var b in buttons)
                {
                    bool sel = (string)b.Tag == current;
                    b.Background = sel ? (light ? Brushes.White : new SolidColorBrush(Color.FromArgb(90, 255, 255, 255))) : Brushes.Transparent;
                    ((TextBlock)b.Child).FontWeight = sel ? FontWeights.SemiBold : FontWeights.Normal;
                }
            };
            foreach (var b in buttons)
            {
                var bb = b;
                bb.MouseLeftButtonUp += delegate { current = (string)bb.Tag; paint(); set(current); };
            }
            paint();
            return Row(label, null, bg);
        }

        Grid SliderRow(string label, double min, double max, double value, Func<double, string> fmt, Action<double> set)
        {
            var val = new TextBlock { Text = fmt(value), Foreground = sub, Width = 96, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            var s = new Slider { Minimum = min, Maximum = max, Value = value, Width = 220, VerticalAlignment = VerticalAlignment.Center, IsSnapToTickEnabled = true, TickFrequency = 1,
                Background = new SolidColorBrush(light ? Color.FromArgb(40, 0, 0, 0) : Color.FromArgb(50, 255, 255, 255)), Foreground = accent };
            s.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(SliderXaml));
            s.ValueChanged += (o, e) => { val.Text = fmt(e.NewValue); set(e.NewValue); };
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(s); sp.Children.Add(val);
            return Row(label, null, sp);
        }

        Grid ButtonRow(string label, string desc, string button, Action click)
        {
            var b = new Border
            {
                CornerRadius = new CornerRadius(7), Padding = new Thickness(14, 5, 14, 5), Cursor = Cursors.Hand,
                Background = new SolidColorBrush(light ? Color.FromArgb(230, 255, 255, 255) : Color.FromArgb(70, 255, 255, 255)),
                BorderBrush = line, BorderThickness = new Thickness(1), Child = new TextBlock { Text = button }
            };
            b.MouseLeftButtonUp += delegate { try { click(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Xerife Dock"); } };
            return Row(label, desc, b);
        }

        const string SliderXaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <Style TargetType='Slider'>
    <Setter Property='Focusable' Value='False'/>
    <Setter Property='IsMoveToPointEnabled' Value='True'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>
      <Grid Height='20'>
        <Border Height='4' CornerRadius='2' Background='{TemplateBinding Background}'/>
        <Track x:Name='PART_Track'>
          <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'>
            <RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Height='4' CornerRadius='2' Background='{Binding Foreground, RelativeSource={RelativeSource AncestorType=Slider}}'/></ControlTemplate></RepeatButton.Template>
          </RepeatButton></Track.DecreaseRepeatButton>
          <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'>
            <RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template>
          </RepeatButton></Track.IncreaseRepeatButton>
          <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'>
            <Ellipse Width='18' Height='18' Fill='White' Stroke='#30000000' StrokeThickness='0.6'>
              <Ellipse.Effect><DropShadowEffect BlurRadius='4' ShadowDepth='1' Opacity='0.3'/></Ellipse.Effect>
            </Ellipse>
          </ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
        </Track>
      </Grid>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
</ResourceDictionary>";
    }
}
