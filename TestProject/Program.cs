using TestLibrary;

var internalClass = new InternalClass();
internalClass.PrivateMethod();
Console.WriteLine(internalClass.PrivateProperty);
internalClass.PrivateAutoProperty = 123;
Console.WriteLine(internalClass.PrivateAutoProperty);
internalClass._readonlyField = 1234567;
Console.WriteLine(internalClass._readonlyField);
internalClass.PublicReadonlyField = 123456789;
Console.WriteLine(internalClass.PublicReadonlyField);
Console.WriteLine(InternalClass._staticReadonlyField);

var thirdClass = new ThirdClass();
thirdClass.Methods();

class ThirdClass : SecondClass
{
    public void Methods()
    {
        ProtectedVirtualMethod();
        ProtectedAbstractMethod();
    }

    protected override void ProtectedVirtualMethod()
    {
        Console.WriteLine("ThirdClass.ProtectedVirtualMethod");
        base.ProtectedVirtualMethod();
    }

    protected override void ProtectedAbstractMethod()
    {
        Console.WriteLine("ThirdClass.ProtectedAbstractMethod");
    }
}