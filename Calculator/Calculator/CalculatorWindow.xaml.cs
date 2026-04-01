using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ExpEval;

namespace Calculator;

#region class Calculator --------------------------------------------------------------------------
public partial class CalculatorWindow : Window {
   #region Constructor ----------------------------------------------
   public CalculatorWindow () {
      InitializeComponent ();
      inputs = new StringBuilder ();
      eval = new Evaluator ();
      AddHandler (Keyboard.PreviewKeyDownEvent, new RoutedEventHandler (OnAnyKeyPress));
      AddHandler (TextInputEvent, new RoutedEventHandler (OnAnyKeyPress));
      AddHandler (Button.ClickEvent, new RoutedEventHandler (OnAnyButtonClick));
   }
   #endregion

   #region Implementation -------------------------------------------
   void OnAnyKeyPress (object sender, RoutedEventArgs e) {
      if (e is TextCompositionEventArgs tArgs) {
         var c = tArgs.Text;
         inputs.Append (c);
         if (c == "=") {
            BackSpace ();
            Process (inputs);
         }
         tArgs.Handled = true;
      } else if (e is KeyEventArgs kArgs) {
         switch (kArgs.Key) {
            case Key.Enter:
               Process (inputs);
               kArgs.Handled = true;
               break;
            case Key.Back:
               BackSpace ();
               kArgs.Handled = true;
               break;
            default: break;
         }
      }
      display_Box.Text = inputs.ToString ();
   }

   void OnAnyButtonClick (object sender, RoutedEventArgs e) {
      if (e.OriginalSource is Button btn) {
         var c = btn.Content.ToString ();
         inputs.Append (c);
         switch (c) {
            case "=":
               BackSpace ();
               Process (inputs);
               break;
            case "⬅":
               BackSpace (2);
               break;
            case "CE" or "C":
               inputs.Clear ();
               break;
            default: break;
         }
         display_Box.Text = inputs.ToString ();
         e.Handled = true;
      }
   }

   void BackSpace (int n = 1) {
      if (inputs.Length > 0)
         inputs = inputs.Remove (inputs.Length - n, n);
   }

   void Process (StringBuilder inpExp) {
      if (inpExp.Length == 0) return;
      try {
         double res = eval.Evaluate (inpExp.ToString ());
         inputs.Clear ();
         inputs.Append (res);
      } catch (Exception ex) { MessageBox.Show (ex.Message); }
   }
   #endregion

   #region Private data ---------------------------------------------
   StringBuilder inputs;
   readonly Evaluator eval;
   #endregion
}
#endregion