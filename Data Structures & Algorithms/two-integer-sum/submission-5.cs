public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var hash = new Dictionary<int, int>(nums.Length);
        for (int j = 0; j <= nums.Length - 1; j++) {
            int targetNum = target - nums[j];
            if (hash.TryGetValue(targetNum, out int i)) {
                return [i,j];
            }
            hash.Add(nums[j], j);
        }
        return null;
    }
}
