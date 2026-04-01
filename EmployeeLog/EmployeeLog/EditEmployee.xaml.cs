using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace EmployeeLog;
#region class EditEmployee ------------------------------------------------------------------------
public partial class EditEmployee : Window {
   #region Constructor ----------------------------------------------
   public EditEmployee () {
      InitializeComponent ();
      _TeamCbBox.ItemsSource = teams;
      _RoleCbBox.ItemsSource = roles;
      AddValidation (_NameTBox, new NotEmptyRule ());
      AddValidation (_EmailTBox, new EmailRule ());
   }
   #endregion

   #region Implementation -------------------------------------------
   void AddValidation (TextBox textBox, ValidationRule rule) {
      Binding binding = BindingOperations.GetBinding (textBox, TextBox.TextProperty);
      binding ??= new Binding {
         Path = new PropertyPath (textBox.Name.Replace ("_", "").Replace ("TBox", "")),
         UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
         ValidatesOnDataErrors = true,
         ValidatesOnExceptions = true,
         NotifyOnValidationError = true
      };
      binding.ValidationRules.Add (rule);
      BindingOperations.SetBinding (textBox, TextBox.TextProperty, binding);
      textBox.SetBinding (
          Validation.ValidationAdornerSiteProperty,
          new Binding { RelativeSource = new RelativeSource (RelativeSourceMode.Self) }
      );
      textBox.SetBinding (
          ToolTipProperty,
          new Binding ("(Validation.Errors)[0].ErrorContent") {
             RelativeSource = new RelativeSource (RelativeSourceMode.Self)
          }
      );
      textBox.GetBindingExpression (TextBox.TextProperty)?.UpdateSource ();
   }
   #endregion

   #region Private data ---------------------------------------------
   string[] teams = ["Cut", "Fold", "Bend"];
   string[] roles = ["Q.A", "Developer", "Support"];
   #endregion
}
#endregion