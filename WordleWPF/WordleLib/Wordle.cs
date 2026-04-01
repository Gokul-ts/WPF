using static WordleLib.EState;
namespace WordleLib;

#region class Wordle ------------------------------------------------------------------------------
class Wordle {
   #region Properties -----------------------------------------------
   public bool Found { get; private set; }
   public bool GameOver { get; private set; }
   public string Seed = string.Empty;
   #endregion

   #region Methods --------------------------------------------------
   public void Init () {
      var (seedWords, valWords) = (LoadStrings ("puzzle.txt"), LoadStrings ("dict.txt"));
      (Seed, mValidWords) = (seedWords[new Random ().Next (0, seedWords.Length - 1)], valWords);

      string[] LoadStrings (string file) {
         using var stream = typeof (Wordle).Assembly.GetManifestResourceStream ($"WordleLib.Data.{file}");
         using var reader = new StreamReader (stream!);
         return reader.ReadToEnd ().Split ("\r\n");
      }
   }

   public bool IsValidWord (string word) => mValidWords.Contains (word);

   public List<(char, EState)> ComputeColor (string word) {
      mTries++;
      foreach (var ch in word) mInputs.Add ((ch, Hold));
      var rem = new Dictionary<char, int> ();
      var result = new EState[LEN];
      for (int i = 0; i < LEN; i++) {
         var s = Seed[i];
         if (word[i] == s) result[i] = Exact;
         else rem[s] = rem.GetValueOrDefault (s) + 1;
      }
      for (int i = 0; i < LEN; i++) {
         var w = word[i];
         ref var r = ref result[i];
         if (r == None)
            if (rem.GetValueOrDefault (w) > 0) {
               r = Misplaced;
               rem[w]--;
            } else r = Absent;
      }
      mInputs.RemoveRange (mInputs.Count - LEN, LEN);
      mInputs.AddRange (word.Select ((c, i) => (c, result[i])));
      if (word == Seed) Found = true;
      if (mTries == 6) GameOver = true;
      return mInputs;
   }
   #endregion

   #region Private data ---------------------------------------------
   const int LEN = 5;
   int mTries;
   string[] mValidWords = [];
   List<(char, EState)> mInputs = [];
   #endregion
}
#endregion

#region enum EState -------------------------------------------------
public enum EState {
   None,       // Default state
   Exact,      // Same index
   Misplaced,  // Diff index
   Absent,     // Not present
   Hold        // Yet to be decided
}
#endregion