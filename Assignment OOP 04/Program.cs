namespace Assignment_OOP_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region Question 1 Abstraction
            //a) What is Abstraction in Object-Oriented Programming?
            //-------------Answer------------
            /*
             * Abstraction is consept of the oop , it is the process of hiding the implementation details and showing only the essential features of an object to the user.
             */
            //b) Why is abstraction considered one of the four pillars of OOP?
            //---------------Answer----------
            /*
             * b)  abstraction considered one of the four pillars of OOP because it reduces complexity by hiding unnecessary details and improves code maintainbility ,and Enhances security and promotes reusability.
             */
            #endregion
            #region Question 2 Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //--------------------Answer-----------------
            /*
             * Abstract : can have abstract and concerte method , can have fields and property and inheritance and have constructor and that cannot be instantiated directly.
             * interface : can have abstract method and default method cannot have fields and constructor and class can implement multiple interfaces, and used to specify common capabilities that can be implemented by different classes .
             */

            //b) When would you choose an Interface instead of an Abstract Class?
            //-------------------Answer-------------------
            /*
             * An Interface is preferred when different or unrelated classes need to implement the same functionality without sharing a common base class andwhen you are buliding a plugin based or scalable system and you want toachieve loose coupling.
             */

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //-------------------Answer--------------------
            /*
             * No, it does not support multiple class inheritance A class can inherit from only one abstract or concrete class,  and a class can implement multiple interfaces at the same time.
             */


            #endregion

            #endregion
        }
    }
}
