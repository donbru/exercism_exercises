using System.Collections;

public static class MatchingBrackets
{
    private static readonly Dictionary<char, char> brackets = new Dictionary<char, char> 
    { 
        {'(', ')'},
        {'[', ']'},
        {'{', '}'}

    };

    public static bool IsPaired(string input)
    {
        Stack charStack = new Stack(); 

        foreach (char c in input)
        {
            //KVP keys are opening brackets, if it's a key, then it's an opener to be pushed
            if (brackets.ContainsKey(c))            
                charStack.Push(c); 

            //KVP values are closing brackets - if it's a value, it's a closer
            //and we want to pop the stack to check whether the topmost char
            //on the stack is the corresponding opener
            if (brackets.ContainsValue(c))
            {
                if (charStack.Count == 0)
                    return false; 

                //pop a character from the stack. (It is always an opening bracket.)
                //look up the opening bracket in the dictionary and get the 
                //corresponding value
                char poppedChar = (char)charStack.Pop(); 
                char associatedClosingBracket = brackets[poppedChar];                 

                //if the associated closing bracket for the popped character
                //is NOT the current character in the input, then there is a mismatch,
                //so return false
                if (c != associatedClosingBracket)
                    return false; 
            }
        }
        
        //either no characters were pushed, or all were popped successfully in order,
        //operation successful. If something still left on the stack, then 
        //the input string was invalid. 
        return charStack.Count == 0; 
    }
}