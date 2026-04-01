using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using WordleLib;

namespace WordleWPF;

#region class MainWindow --------------------------------------------------------------------------
public partial class MainWindow : Window {
   #region Constructor ----------------------------------------------
   public MainWindow () {
      InitializeComponent ();
      BuildUi ();
      mPlayer.StartGame ();
   }
   #endregion

   #region Implementation -------------------------------------------
   void BuildUi () {
      Title = "Wordle";
      Width = 620;
      Height = 720;
      Background = BoardBackground;
      var root = new Grid ();
      root.RowDefinitions.Add (new RowDefinition { Height = new GridLength (80) });
      root.RowDefinitions.Add (new RowDefinition { Height = GridLength.Auto }); // board
      root.RowDefinitions.Add (new RowDefinition { Height = new GridLength (1, GridUnitType.Star) });
      root.RowDefinitions.Add (new RowDefinition { Height = GridLength.Auto }); // keyboard
      root.RowDefinitions.Add (new RowDefinition { Height = new GridLength (40) });
      var board = BuildBoard ();
      Grid.SetRow (board, 1);
      root.Children.Add (board);
      var keyboard = BuildKeyboard ();
      Grid.SetRow (keyboard, 3);
      root.Children.Add (keyboard);
      root.Children.Add (CreateMsgBox ());
      Content = root;
   }

   TextBlock CreateMsgBox () {
      var msgBox = new TextBlock {
         Height = 30,
         Width = 400,
         TextAlignment = TextAlignment.Center,
         FontSize = 20,
      };
      msg = msgBox;
      return msgBox;
   }

   UIElement BuildBoard () {
      var uniform = new UniformGrid {
         Rows = Rows,
         Columns = Cols,
         HorizontalAlignment = HorizontalAlignment.Center,
         VerticalAlignment = VerticalAlignment.Top
      };
      for (int r = 0; r < Rows; r++)
         for (int c = 0; c < Cols; c++)
            uniform.Children.Add (CreateTile (r, c));
      return uniform;
   }

   Border CreateTile (int row, int col) {
      var txt = new TextBlock {
         Text = string.Empty,
         FontSize = 20,
         FontWeight = FontWeights.Bold,
         Foreground = TileTextBrush,
         HorizontalAlignment = HorizontalAlignment.Center,
         VerticalAlignment = VerticalAlignment.Center
      };
      mTileText[row, col] = txt;
      var border = new Border {
         Width = TileSize,
         Height = TileSize,
         CornerRadius = new CornerRadius (4),
         BorderThickness = new Thickness (1.5),
         BorderBrush = TileBorderBrush,
         Background = Brushes.White,
         Margin = TileMargin,
         Child = txt,
         SnapsToDevicePixels = true
      };
      mTileBorder[row, col] = border;
      return border;
   }

   UIElement BuildKeyboard () {
      var container = new StackPanel {
         Orientation = Orientation.Vertical,
         HorizontalAlignment = HorizontalAlignment.Center,
         VerticalAlignment = VerticalAlignment.Center
      };
      container.Children.Add (CreateKeyRow ("QWERTYUIOP"));
      container.Children.Add (CreateKeyRow ("ASDFGHJKL"));
      var row3 = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
      row3.Children.Add (CreateKey ("ENTER", isWide: true));
      AddLetters (row3, "ZXCVBNM");
      row3.Children.Add (CreateKey ("⌫", tag: "BACKSPACE", isWide: true));
      container.Children.Add (row3);
      return container;
   }

   StackPanel CreateKeyRow (string letters) {
      var row = new StackPanel {
         Orientation = Orientation.Horizontal,
         HorizontalAlignment = HorizontalAlignment.Center
      };
      AddLetters (row, letters);
      return row;
   }

   void AddLetters (Panel host, string letters) {
      foreach (char ch in letters)
         host.Children.Add (CreateKey (ch.ToString ()));
   }

   Button CreateKey (string content, string? tag = null, bool isWide = false) {
      var btn = new Button {
         Content = content,
         Tag = tag ?? content,
         Height = KeyHeight,
         MinWidth = isWide ? KeyMinWidthWide : KeyMinWidth,
         Margin = KeyMargin,
         Padding = new Thickness (0),
         FontWeight = FontWeights.Bold,
         FontSize = 14,
         Foreground = KeyTextBrush,
         Background = KeyBg,
         BorderBrush = KeyBorder,
         BorderThickness = new Thickness (1),
         Cursor = System.Windows.Input.Cursors.Hand,
         Template = Templates.RoundedButtonTemplate
      };
      mkeys[count++] = btn;
      btn.Click += OnKeyClick;
      return btn;
   }

   void OnKeyClick (object sender, RoutedEventArgs e) {
      if (mIsGameOver) { return; }
      msg.Text = string.Empty;
      if (sender is not Button b) return;
      string key = b.Tag?.ToString () ?? string.Empty;
      if (key.Equals ("ENTER", StringComparison.OrdinalIgnoreCase)) {
         bool isValid = mPlayer.Enter ();
         if (!isValid) {
            msg.Text = "Enter a valid word!";
            return;
         }
         CommitRow ();
         return;
      }
      if (key.Equals ("BACKSPACE", StringComparison.OrdinalIgnoreCase)) {
         Backspace ();
         mPlayer.Backspace ();
         return;
      }
      if (key.Length == 1 && char.IsLetter (key[0])) {
         mPlayer.Letter (key[0]);
      }
      TypeLetter (char.ToUpperInvariant (key[0]));
   }

   /// <summary>Types one letter into the current row if there is space.</summary>
   void TypeLetter (char letter) {
      if (mCurrentRow >= Rows) return;
      if (mCurrentCol >= Cols) return;
      mTileText[mCurrentRow, mCurrentCol].Text = letter.ToString ();
      mCurrentCol++;
      UpdateTitleDebug ();
   }

   /// <summary>Removes the last letter from the current row.</summary>
   void Backspace () {
      if (mCurrentRow >= Rows) return;
      if (mCurrentCol > 0) {
         mCurrentCol--;
         mTileText[mCurrentRow, mCurrentCol].Text = string.Empty;
      }
      UpdateTitleDebug ();
   }

   /// <summary>"Enter" behavior: proceed to the next row only if the row is full.
   /// Replace this with real validation if needed.</summary>
   void CommitRow () {
      if (mCurrentRow >= Rows) return;
      if (mCurrentCol == Cols) {
         mCurrentRow++;
         mCurrentCol = 0;
      }
      UpdateTitleDebug ();
      AddColor ();
      mPlayer.Inputs.Clear ();
      if (mPlayer.IsFound || mPlayer.IsGameOver) {
         mIsGameOver = true;
         msg.Text = mPlayer.IsFound ? "Congrats, You found the word!" : $"Out of tries! The word is {mPlayer.Guess}";
      }
   }

   /// <summary>Helper to see state changes (optional).</summary>
   void UpdateTitleDebug () {
      Title = $"Row: {mCurrentRow + 1}/{Rows}  Col: {mCurrentCol}/{Cols}";
   }

   void AddColor () {
      foreach (var inp in mPlayer.Inputs) {
         Brush color = GetBrush (inp.Item2);
         mTileBorder[row, col].Background = color;
         col++;
         if (col % 5 == 0) { row++; col = 0; }
         foreach (var key in mkeys)
            if (key.Content.ToString () == inp.Item1.ToString () && key.Background == KeyBg)
               key.Background = color;
      }

      Brush GetBrush (EState state) =>
         state switch {
            EState.Exact => Brushes.Green,
            EState.Misplaced => Brushes.Yellow,
            EState.Absent => Brushes.Gray,
            _ => KeyBg
         };

      UpdateTitleDebug ();
   }
   #endregion

   #region Private data ---------------------------------------------
   const int Rows = 6;
   const int Cols = 5;
   const double TileSize = 56;
   static readonly Thickness TileMargin = new Thickness (6);
   const double KeyHeight = 44;
   const double KeyMinWidth = 44;
   const double KeyMinWidthWide = 72;
   static readonly Thickness KeyMargin = new Thickness (6);
   static readonly Brush BoardBackground = Brushes.White;
   static readonly Brush TileBorderBrush = (Brush)new BrushConverter ().ConvertFrom ("#D7DBDF")!;
   static readonly Brush TileTextBrush = (Brush)new BrushConverter ().ConvertFrom ("#111827")!;
   static readonly Brush KeyBg = (Brush)new BrushConverter ().ConvertFrom ("#E5E7EB")!;
   static readonly Brush KeyBorder = (Brush)new BrushConverter ().ConvertFrom ("#D1D5DB")!;
   static readonly Brush KeyTextBrush = (Brush)new BrushConverter ().ConvertFrom ("#111827")!;
   readonly TextBlock[,] mTileText = new TextBlock[Rows, Cols];
   readonly Border[,] mTileBorder = new Border[Rows, Cols];
   readonly Button[] mkeys = new Button[28];
   TextBlock msg = new () { };
   bool mIsGameOver;
   int mCurrentRow = 0;
   int mCurrentCol = 0;
   int count = 0;
   int row = 0, col = 0;
   readonly WordlePlayer mPlayer = new ();
   #endregion
}
#endregion

#region class Templates ---------------------------------------------------------------------------
internal static class Templates {
   public static ControlTemplate RoundedButtonTemplate {
      get {
         var template = new ControlTemplate (typeof (Button));
         var border = new FrameworkElementFactory (typeof (Border));
         border.SetValue (Border.CornerRadiusProperty, new CornerRadius (6));
         border.SetBinding (Border.BackgroundProperty, new System.Windows.Data.Binding ("Background") { RelativeSource = RelativeSource.TemplatedParent });
         border.SetBinding (Border.BorderBrushProperty, new System.Windows.Data.Binding ("BorderBrush") { RelativeSource = RelativeSource.TemplatedParent });
         border.SetBinding (Border.BorderThicknessProperty, new System.Windows.Data.Binding ("BorderThickness") { RelativeSource = RelativeSource.TemplatedParent });
         var cp = new FrameworkElementFactory (typeof (ContentPresenter));
         cp.SetValue (ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
         cp.SetValue (ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
         cp.SetBinding (ContentPresenter.ContentProperty, new System.Windows.Data.Binding ("Content") { RelativeSource = RelativeSource.TemplatedParent });
         border.AppendChild (cp);
         template.VisualTree = border;
         // Simple state triggers
         var mouseOver = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
         mouseOver.Setters.Add (new Setter (Control.BackgroundProperty, (Brush)new BrushConverter ().ConvertFrom ("#E9EDF2")!));
         var pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
         pressed.Setters.Add (new Setter (Control.BackgroundProperty, (Brush)new BrushConverter ().ConvertFrom ("#D8DEE6")!));
         var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
         disabled.Setters.Add (new Setter (UIElement.OpacityProperty, 0.55));
         template.Triggers.Add (mouseOver);
         template.Triggers.Add (pressed);
         template.Triggers.Add (disabled);
         return template;
      }
   }
}
#endregion