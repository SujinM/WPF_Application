using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeedCodeProgram
{
    class Add_Two_Numbers
    {
        public class Node
        {
            public int data;
            public Node next;

            public Node(int data)
            {
                this.data = data;
            }
        }

        static Node l1, l2 ;
        public Node result;

        //push new node to first linked list 

        public void push1(int new_data)
        {
            // Allocate Node
            Node new_node = new Node(0);

            // put in the data
            new_node.data = new_data;

            //Link the old list of the new Node
            new_node.next = l1;

            // Move the head to point to the new node
            l1 = new_node;
        }

        //push new node to second linked list

        public void push2(int new_data)
        {
            Node new_node = new Node(0);
            new_node.data = new_data;
            new_node.next = l2;
            l2 = new_node;
        }

        //To add two numbers
        public Node addTwoNumbers()
        {
            Stack stack1 = new Stack();
            Stack stack2 = new Stack();

            while(l1 != null)
            {
                stack1.Push(l1.data);
                l1 = l1.next;
            }
            while(l2 != null)
            {
                stack2.Push(l2.data);
                l2 = l2.next;
            }

            int carry = 0;
            Node result = null;

            while (stack1.Count != 0 || stack2.Count != 0)
            {
                int a = 0, b = 0;
                if (stack1.Count != 0)
                {
                    a = (int)stack1.Pop();
                }
                if (stack2.Count != 0)
                {
                    b = (int)stack2.Pop();
                }
                int total = a + b + carry;
                Node temp = new Node(total % 10);
                carry = total / 10;

                if (result == null)
                {
                    result = temp;
                }
                else
                {
                    temp.next = result;
                    result = temp;
                }
            }
            if (carry != 0)
            {
                Node temp = new Node(carry);
                temp.next = result;
                result = temp;
            }
            return result;
        }

        public void printList()
        {
            while (result != null)
            {
                Console.Write(result.data + " ");
                result = result.next;
            }
            Console.WriteLine();
        }
    }
}

/* 
 
 You are given two non-empty linked lists representing two non-negative integers. 
The digits are stored in reverse order, and each of their nodes contains a single digit. 
Add the two numbers and return the sum as a linked list.

You may assume the two numbers do not contain any leading zero, except the number 0 itself.
 
 
 https://assets.leetcode.com/uploads/2020/10/02/addtwonumber1.jpg
 
 
 Input: l1 = [2,4,3], l2 = [5,6,4]
Output: [7,0,8]
Explanation: 342 + 465 = 807.
Example 2:

Input: l1 = [0], l2 = [0]
Output: [0]
Example 3:

Input: l1 = [9,9,9,9,9,9,9], l2 = [9,9,9,9]
Output: [8,9,9,9,0,0,0,1]
 

Constraints:

The number of nodes in each linked list is in the range [1, 100].
0 <= Node.val <= 9
It is guaranteed that the list represents a number that does not have leading zeros.
 

 
 */