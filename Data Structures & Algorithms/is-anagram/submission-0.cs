public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) {
            return false;
        }

        var sCounts = new Dictionary<char, int>(26);
        for (int i = 0; i < s.Length; i++) {
            sCounts[s[i]] = sCounts.GetValueOrDefault(s[i]) + 1;
        }

        var tCounts = new Dictionary<char, int>(26);
        for (int i = 0; i < t.Length; i++) {
            tCounts[t[i]] = tCounts.GetValueOrDefault(t[i]) + 1;
        }

        foreach (var entry in sCounts)
        {
            if (!tCounts.TryGetValue(entry.Key, out int count) || entry.Value != count) {
                return false;
            }
        }
        return true;
    }
}
