
using MiniTestLibrary;
using MiniTestLibrary.Demo;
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

Assert.All<int>(new int[] { 2, 4, 6, 8 }, x => Assert.IsTrue(x % 2 == 0));

Assert.Collection(
    new[] { 2, 5, 8 },
    new Action<int>[]
    {
        x => Assert.IsTrue(x > 0),
        x => Assert.IsTrue(x > 0),
        x => Assert.IsTrue(x > 0)
    });

AssertCollectionTests assertCollectionTests = new AssertCollectionTests();