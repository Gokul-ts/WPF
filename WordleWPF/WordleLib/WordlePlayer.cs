namespace WordleLib;

#region class WordlePlayer ------------------------------------------------------------------------
public class WordlePlayer {
   #region Properties -----------------------------------------------
   public List<(char, EState)> Inputs => mInputs;
   List<(char, EState)> mInputs = [];
   public bool IsFound => mWordle.Found;
   public bool IsGameOver => mWordle.GameOver;
   public string Guess => mWordle.Seed;
   #endregion

   #region Methods --------------------------------------------------
   public bool Enter () {
      if (mWord.Length != 5 || !mWordle.IsValidWord (mWord)) return false;
      mInputs = mWordle.ComputeColor (mWord);
      mWord = string.Empty;
      return true;
   }

   public void Backspace () {
      if (mWord.Length == 0) return;
      mWord = mWord[..^1];
   }

   public void Letter (char ch) {
      mWord += ch;
   }

   public void StartGame () {
      mWordle.Init ();
   }
   #endregion

   #region Private data ---------------------------------------------
   readonly Wordle mWordle = new ();
   string mWord = string.Empty;
   #endregion
}
#endregion