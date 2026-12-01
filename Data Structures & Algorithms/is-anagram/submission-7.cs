public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) {
            return false;
        }

        int[] counts = new int[26];

        foreach (char letter in s) {
            int index = letter - 'a';
            counts[index] += 1;
        }
        
        foreach (char letter in t) {
            int index = letter - 'a';
            counts[index] -= 1;
            
            if (counts[index] < 0) {
                return false;
            }
        }
        return true;
    }
}
