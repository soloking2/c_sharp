using System.Collections;

namespace StackExercise 
{
    public class Stack
    {
        private readonly ArrayList stack = new ArrayList();

        public void Push(object item)
        {
            if(item == null) throw new InvalidOperationException("Cannot add null to the stack");
            stack.Add(item);
        }

        public object? Pop()
        {
            if(stack.Count == 0) throw new InvalidOperationException("Stack is empty, cannot pop content");
            var index = stack.Count - 1;
            var listItem = stack[index];
            stack.RemoveAt(index);

             return listItem;
            
        }

        public void Clear()
        {
            if(this.stack.Count == 0) throw new InvalidOperationException("Stack is empty, cannot clear content");
            this.stack.Clear();
        }
    }
}
