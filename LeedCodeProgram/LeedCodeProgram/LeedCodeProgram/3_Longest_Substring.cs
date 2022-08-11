using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeedCodeProgram
{
    internal class Longest_Substring
    {
        //Time Complexity: O(n^3) since we are processing n^2 substrings with maximum length n.Auxiliary Space: O(1)
        public int longsetUniqueSubstr(string s)
        {
            int n = s.Length;
            int res = 0;

            for(int i = 0; i < n; i++)
            {
                for(int j=i; j < n; j++)
                {
                    if (arrDistinct(s, i, j))
                    {
                        res = Math.Max(res, j - i + 1);
                    }
                }
            }

            return res;
        }

        private bool arrDistinct(string s, int i, int j)
        {
            bool[] visited = new bool[26];

            for(int k=i; k <= j; k++)
            {
                if(visited[s[k] - 'a'] == true)
                {
                    return false;
                }
                else
                {
                    visited[s[k] - 'a'] = true;
                }
            }
            return true;
        }

        // O(n^2) since we are traversing each window to remove all repetitions. Auxiliary Space: O(1)
        public int longsetUniqueSubstr1(string s)
        {
            int n = s.Length;
            int res = 0;

            for (int i = 0; i < n; i++)
            {
                bool[] visited = new bool[256];

                for(int j = i; j < n; j++)
                {
                    if (visited[s[j]] == true) break;
                    else
                    {
                        res = Math.Max(res, j - i + 1);
                        visited[s[j]] = true;
                    }
                }
                visited[s[i]] = false;
            }

            return res;
        }

        public int longsetUniqueSubstr2(string s)
        {
            Dictionary<char, int> seen = new Dictionary<char, int>();
            int maximum_len = 0;
            int start = 0;

            for(int end = 0; end < s.Length; end++)
            {
                if (seen.ContainsKey(s[end]))
                {
                    start = Math.Max(start, seen[s[end]] + 1);
                }
                seen[s[end]] = end;
                maximum_len = Math.Max(maximum_len, end - start + 1);
            }
            return maximum_len;
        }
    }
}

/*
 
3. Longest Substring Without Repeating Characters
Medium

27296

1176

Add to List

Share
Given a string s, find the length of the longest substring without repeating characters.

 

Example 1:

Input: s = "abcabcbb"
Output: 3
Explanation: The answer is "abc", with the length of 3.
Example 2:

Input: s = "bbbbb"
Output: 1
Explanation: The answer is "b", with the length of 1.
Example 3:

Input: s = "pwwkew"
Output: 3
Explanation: The answer is "wke", with the length of 3.
Notice that the answer must be a substring, "pwke" is a subsequence and not a substring.
 

Constraints:

0 <= s.length <= 5 * 104
s consists of English letters, digits, symbols and spaces.


 */