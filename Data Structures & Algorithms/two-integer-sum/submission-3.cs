public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        for (int i = 0; i <= nums.Length; i++){
            int targetNum = target - nums[i];
            for (int j = i + 1; j <= nums.Length - 1; j++){
                if (nums[j] == targetNum) {
                    return [i,j];
                }
            }
        }
        return null;
    }
}
