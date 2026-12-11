using System.Numerics;

namespace Session08Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q1 Overloading, Overriding, and Binding

            // a) What is the difference between Method Overloading and Method Overriding?
            // Answer:
            // Overloading: Same method name with different parameters in the same class.
            // Overriding: A derived(Child) class redefines a method inherited from the base class.

            //=========================================================================

            // b) What is the difference between Static Binding and Dynamic Binding?
            // Answer:
            // Static Binding: Method call is resolved at compile time based on reference(variable) type.
            // Dynamic Binding: Method call is resolved at runtime based on the actual object type.

            #endregion
            #region Q2 Sealed Classes and Methods

            // a) What is the purpose of the sealed keyword when applied to a class?
            //Prevents a class from being inherited by another class.

            //=========================================================================

            // b) What is the difference between a sealed class and a sealed method?
            // Answer:
            // Sealed class: Cannot be inherited.
            // Sealed method: Cannot be overridden by derived classes.

            //=========================================================================

            // c) Can a sealed method be overridden? Why?
            //No because a sealed method prevents overriding in derived classes.

            #endregion
            #endregion

        }
    }
}
