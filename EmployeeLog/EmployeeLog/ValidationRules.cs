using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace EmployeeLog;
#region class NotEmptyRule ------------------------------------------------------------------------
class NotEmptyRule : ValidationRule {
   public override ValidationResult Validate (object value, CultureInfo cultureInfo) {
      string input = value?.ToString () ?? "";
      if (string.IsNullOrWhiteSpace (input))
         return new ValidationResult (false, "This field cannot be empty.");
      return ValidationResult.ValidResult;
   }
}
#endregion

#region class EmailRule ---------------------------------------------------------------------------
class EmailRule : ValidationRule {
   public override ValidationResult Validate (object value, CultureInfo cultureInfo) {
      string input = value?.ToString () ?? "";
      if (string.IsNullOrWhiteSpace (input))
         return new ValidationResult (false, "Email cannot be empty.");
      string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
      if (!Regex.IsMatch (input, pattern))
         return new ValidationResult (false, "Invalid email format.");
      return ValidationResult.ValidResult;
   }
}
#endregion