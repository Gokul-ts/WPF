using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace EmployeeLog;
#region class MainWindow --------------------------------------------------------------------------
public partial class MainWindow : Window {
   #region Constructor ----------------------------------------------
   public MainWindow () {
      InitializeComponent ();
      CreateButtonEvents ();
      EmployeeList.ItemsSource = Employees;
   }
   #endregion

   #region Implementation -------------------------------------------
   void CreateButtonEvents () {
      _AddBtn.Command = AddCommand;
      CommandBinding add = new (AddCommand, AddExecuted);
      this.CommandBindings.Add (add);
      _EditBtn.Command = EditCommand;
      CommandBinding edit = new (EditCommand, EditExecuted, EditCanExecute);
      this.CommandBindings.Add (edit);
      _DeleteBtn.Command = DeleteCommand;
      CommandBinding del = new (DeleteCommand, DeleteExecuted, DeleteCanExecute);
      this.CommandBindings.Add (del);
   }

   void AddExecuted (object sender, ExecutedRoutedEventArgs e) {
      EditEmployee editWindow = new ();
      int nextId = Employees.Count == 0 ? 1 : Employees.Max (emp => emp.Id) + 1;
      var emp = new Employee () { Id = nextId, Role = "Q.A", Team = "Cut" };
      editWindow.DataContext = emp;
      AddEdit (editWindow, emp);
   }

   void EditCanExecute (object sender, CanExecuteRoutedEventArgs e) {
      e.CanExecute = EmployeeList.SelectedItem != null;
   }

   void EditExecuted (object sender, ExecutedRoutedEventArgs e) {
      if (EmployeeList.SelectedItem is not Employee emp)
         return;
      var editWindow = new EditEmployee () { DataContext = emp };
      AddEdit (editWindow);
   }

   void DeleteExecuted (object sender, ExecutedRoutedEventArgs e) {
      if (EmployeeList.SelectedItem is not Employee emp)
         return;
      Employees.Remove (emp);
      SaveEmployees ();
   }

   void DeleteCanExecute (object sender, CanExecuteRoutedEventArgs e) {
      e.CanExecute = EmployeeList.SelectedItem != null;
   }

   void AddEdit (EditEmployee win, Employee? emp = null) {
      win._SaveBtn.Click += (s, ev) => {
         if (win._NameTBox.Text == "" || win._EmailTBox.Text == "") {
            MessageBox.Show ("Please fill all fields.",
                            "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
         }
         if (HasValidationError (win)) {
            MessageBox.Show ("Please fix validation errors before saving.",
                            "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
         }
         if (emp != null) Employees.Add (emp);
         SaveEmployees ();
         win.Close ();
      };
      win._CancelBtn.Click += (s, ev) => { win.Close (); };
      win.ShowDialog ();
   }

   bool HasValidationError (DependencyObject obj) {
      if (Validation.GetHasError (obj))
         return true;
      for (int i = 0; i < VisualTreeHelper.GetChildrenCount (obj); i++) {
         DependencyObject child = VisualTreeHelper.GetChild (obj, i);
         if (HasValidationError (child))
            return true;
      }
      return false;
   }

   static ObservableCollection<Employee> LoadEmployees () {
      if (!File.Exists (path))
         return [];
      var json = File.ReadAllText (path);
      if (string.IsNullOrWhiteSpace (json))
         return [];
      var data = JsonSerializer.Deserialize<ObservableCollection<Employee>> (json);
      return data ?? [];
   }

   void SaveEmployees () {
      var json = JsonSerializer.Serialize (Employees, JsonOptions);
      File.WriteAllText (path, json);
   }
   #endregion

   #region Private data ---------------------------------------------
   static ObservableCollection<Employee> Employees => mEmployees ??= LoadEmployees ();
   static ObservableCollection<Employee>? mEmployees;
   static readonly JsonSerializerOptions JsonOptions = new () { WriteIndented = true };
   static string path = "../../../Data/EmployeeDetails.json";
   static readonly RoutedUICommand EditCommand = new ("Edit Employee", "EditCommand", typeof (MainWindow));
   static readonly RoutedUICommand AddCommand = new ("Add Employee", "AddCommand", typeof (MainWindow));
   static readonly RoutedUICommand DeleteCommand = new ("Delete Employee", "DeleteCommand", typeof (MainWindow));
   #endregion
}
#endregion