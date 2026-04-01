using System.ComponentModel;

namespace EmployeeLog;
#region class Employee ----------------------------------------------------------------------------
internal class Employee : INotifyPropertyChanged {
   #region Constructor ----------------------------------------------
   public Employee () { mName = mEmail = mRole = mTeam = string.Empty; }
   #endregion

   #region Properties -----------------------------------------------
   public int Id {
      get { return id; }
      set {
         if (id != value) {
            id = value;
            OnpropertyChanged (nameof (Id));
         }
      }
   }
   int id;
   public string Name {
      get { return mName; }
      set {
         if (mName != value) {
            mName = value;
            OnpropertyChanged (nameof (Name));
         }
      }
   }
   string mName;
   public string Email {
      get { return mEmail; }
      set {
         if (mEmail != value) {
            mEmail = value;
            OnpropertyChanged (nameof (Email));
         }
      }
   }
   string mEmail;
   public string Team {
      get { return mTeam; }
      set {
         if (mTeam != value) {
            mTeam = value;
            OnpropertyChanged (nameof (Team));
         }
      }
   }
   string mTeam;
   public string Role {
      get { return mRole; }
      set {
         if (mRole != value) {
            mRole = value;
            OnpropertyChanged (nameof (Role));
         }
      }
   }
   string mRole;
   public event PropertyChangedEventHandler? PropertyChanged;
   #endregion

   #region Methods --------------------------------------------------
   protected void OnpropertyChanged (string property) {
      PropertyChanged?.Invoke (this, new PropertyChangedEventArgs (property));
   }
   #endregion
}
#endregion