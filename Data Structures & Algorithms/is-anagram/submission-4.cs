public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) {
            return false;
        }

        var counts = new Dictionary<char, int>(26);
        for (int i = 0; i < s.Length; i++) {
            counts[s[i]] = counts.GetValueOrDefault(s[i]) + 1;
        }

        for (int i = 0; i < s.Length; i++) {
            if (!counts.TryGetValue(t[i], out int count) || count <= 0) {
                return false;
            }
            else {
                counts[t[i]] -= 1;
            }
        }
        return true;
    }
}
