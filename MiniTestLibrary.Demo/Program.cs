
using MiniTestLibrary;
using System.Reflection;

Assembly assembly = Assembly.GetExecutingAssembly();//working
                                                    //working
TestRunner testRunner = new TestRunner();           //working
testRunner.RunAllTests(assembly);                   //working

Assert.IsNotNull<string>("text");  //true
Assert.IsNull<string>(null!);      //true
Assert.AreEqual<int>(5, 5);        //true
Assert.IsTrue(true);               //true

Assert.Throws<InvalidOperationException>(() => throw new InvalidOperationException()); // true
Assert.Throws<ArgumentException>(() => throw new ArgumentNullException());//true
Assert.Throws<ArgumentNullException>(() => throw new ArgumentException());//false