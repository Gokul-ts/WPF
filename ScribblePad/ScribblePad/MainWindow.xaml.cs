using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Ink;

namespace ScribblePad;

public partial class MainWindow : Window {
   public MainWindow () {
      InitializeComponent ();
      Open.Click += OpenClick;
      Save.Click += SaveClick;
      Clear.Click += ClearClick;
   }

   void SaveClick (object sender, RoutedEventArgs e) {
      var dialog = new SaveFileDialog { Filter = "Ink Files (*.ink)|*.ink" };
      if (dialog.ShowDialog () == true) {
         using var fs = File.Create (dialog.FileName);
         InkCanvas.Strokes.Save (fs);
      }
   }

   void OpenClick (object sender, RoutedEventArgs e) {
      var dialog = new OpenFileDialog { Filter = "Ink Files (*.ink)|*.ink" };
      if (dialog.ShowDialog () == true) {
         using var fs = File.OpenRead (dialog.FileName);
         InkCanvas.Strokes = new StrokeCollection (fs);
      }
   }

   void ClearClick (object sender, RoutedEventArgs e) {
      InkCanvas.Strokes.Clear ();
   }
}